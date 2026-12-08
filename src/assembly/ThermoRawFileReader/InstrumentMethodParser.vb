Imports System.Globalization
Imports System.Text.RegularExpressions
Imports BioNovoGene.Analytical.MassSpectrometry.Assembly.ThermoRawFileReader.DataObjects

Namespace DataObjects

    ''' <summary>
    ''' The decoded information of an instrument method (``*.meth``) that was stored
    ''' in the thermo raw file.
    ''' </summary>
    Public Class InstrumentMethod

        ''' <summary>
        ''' The title of the instrument method, example as ``Method of Q Exactive``.
        ''' </summary>
        Public Property title As String

        ''' <summary>
        ''' The hierarchy of the method sections.
        ''' </summary>
        Public Property sections As InstrumentMethodSection()

    End Class

    ''' <summary>
    ''' A section node of the instrument method. A section node could be a
    ''' top level section (example as ``OVERALL METHOD SETTINGS``, ``Experiment`` or
    ''' ``Setup``), a sub section (example as ``TUNEFILES`` or ``LOCK MASSES``) or a
    ''' parameter group (example as ``Global Settings``, ``Full MS`` or ``dd Settings``).
    ''' </summary>
    Public Class InstrumentMethodSection

        ''' <summary>
        ''' The title of the method section.
        ''' </summary>
        Public Property title As String

        ''' <summary>
        ''' The name/value parameters that were defined in this method section.
        ''' </summary>
        Public Property parameters As Dictionary(Of String, String)

        ''' <summary>
        ''' The sub sections of this method section.
        ''' </summary>
        Public Property subSections As InstrumentMethodSection()

        ''' <summary>
        ''' The table data of this method section, example as the ``LOCK MASSES``
        ''' table or the ``EXCLUSION LIST`` table. Nothing if this section is not
        ''' a table section.
        ''' </summary>
        Public Property table As InstrumentMethodTable

    End Class

    ''' <summary>
    ''' A table that was defined in the instrument method, example as the
    ''' ``LOCK MASSES``, ``INCLUSION LIST`` or ``EXCLUSION LIST`` table.
    ''' </summary>
    Public Class InstrumentMethodTable

        ''' <summary>
        ''' The number of the rows that were declared by the method text.
        ''' </summary>
        Public Property count As Integer

        ''' <summary>
        ''' The column names of the table.
        ''' </summary>
        Public Property columns As String()

        ''' <summary>
        ''' The units of the table columns, the element at the same index of the
        ''' <see cref="columns"/> property is the unit of that column. Empty string
        ''' means that the column has no unit, example as the ``Comment`` column.
        ''' </summary>
        Public Property units As String()

        ''' <summary>
        ''' The table rows, each row is a dictionary of the column name/value pairs.
        ''' </summary>
        Public Property rows As Dictionary(Of String, String)()

    End Class

End Namespace

''' <summary>
''' Parser for decoding the text content of a thermo fisher instrument method
''' (the text that was returned by ``IRawDataPlus.GetInstrumentMethod``) into
''' a structured clr object.
''' </summary>
''' <remarks>
''' The method text is a formatted plain text document, example as:
''' 
''' <code>
'''                               Method of Q Exactive
''' 
''' OVERALL METHOD SETTINGS
''' 
''' Global Settings
''' Use lock masses                                                         best 
''' Chrom. peak width (FWHM)                                                   6 s
''' Time
''' Method duration                                                        15.00 min
''' 
'''                                    Experiment
''' 
''' FULL MS / DD-MS² (TOPN)
''' General
''' Runtime                                                              0 to 15 min
''' Full MS
''' Resolution                                                            70,000 
''' </code>
''' </remarks>
Public Module InstrumentMethodParser

    ''' <summary>
    ''' The method sections that store their data in a table.
    ''' </summary>
    Private ReadOnly tableSections As String() = {
        "LOCK MASSES",
        "INCLUSION LIST",
        "EXCLUSION LIST",
        "NEUTRAL LOSSES",
        "MASS TAGS"
    }

    ''' <summary>
    ''' The helper tree node that was used for building the method section hierarchy.
    ''' </summary>
    Private Class treeNode

        Public Property title As String
        Public Property parameters As Dictionary(Of String, String)
        Public Property table As InstrumentMethodTable
        Public ReadOnly children As New List(Of treeNode)

    End Class

    ''' <summary>
    ''' Decode the instrument method text into a structured object.
    ''' </summary>
    ''' <param name="text">the instrument method text</param>
    ''' <returns></returns>
    Public Function Parse(text As String) As InstrumentMethod
        Dim method As New InstrumentMethod

        If String.IsNullOrWhiteSpace(text) Then
            Return method
        End If

        Dim lines As String() = text _
            .Replace(vbCrLf, vbLf) _
            .Replace(CChar(vbCr), CChar(vbLf)) _
            .Split(CChar(vbLf))
        Dim roots As New List(Of treeNode)
        Dim section As treeNode = Nothing
        Dim current As treeNode = Nothing
        Dim parent As treeNode = Nothing
        Dim index As Integer = 0

        ' the method title is the first centered line, example as: "Method of Q Exactive"
        While index < lines.Length AndAlso String.IsNullOrWhiteSpace(lines(index))
            index += 1
        End While

        If index < lines.Length Then
            Dim title As String = lines(index).Trim

            If title.ToLowerInvariant().StartsWith("method of") Then
                method.title = title
                index += 1
            End If
        End If

        While index < lines.Length
            Dim line As String = lines(index)

            If String.IsNullOrWhiteSpace(line) Then
                index += 1
                Continue While
            End If

            If isCenteredHeading(line) Then
                ' a top level method section, example as: "Experiment" or "Setup"
                Dim node As New treeNode With {.title = line.Trim}

                Call roots.Add(node)
                section = node
                current = node
                parent = Nothing
                index += 1
            ElseIf isCapsHeading(line) Then
                ' a method section, example as: "OVERALL METHOD SETTINGS", "TUNEFILES"
                ' or an experiment name, example as: "FULL MS / DD-MS² (TOPN)"
                Dim node As New treeNode With {.title = line.Trim}

                If section Is Nothing Then
                    Call roots.Add(node)
                    section = node
                Else
                    Call section.children.Add(node)
                End If

                current = node
                parent = section
                index += 1

                If isTableSection(node.title) Then
                    index = parseTable(lines, index, node)
                End If
            ElseIf trySplitParameter(line, current) Then
                ' the parameter value was already stored by trySplitParameter
                index += 1
            Else
                ' a parameter group, example as: "Global Settings" or "Full MS"
                Dim node As New treeNode With {.title = line.Trim}

                If section Is Nothing Then
                    Call roots.Add(node)
                    section = node
                    current = node
                    parent = Nothing
                ElseIf current Is Nothing OrElse (current Is section AndAlso parent Is Nothing) Then
                    Call section.children.Add(node)
                    current = node
                    parent = section
                ElseIf isEmptyNode(current) Then
                    ' the previous heading has no data, so the current heading is
                    ' a sub group of it, example as: "FULL MS / DD-MS² (TOPN)" -> "General"
                    Call current.children.Add(node)
                    parent = current
                    current = node
                Else
                    ' a sibling of the current parameter group
                    If parent Is Nothing Then
                        Call roots.Add(node)
                        section = node
                    Else
                        Call parent.children.Add(node)
                    End If

                    current = node
                End If

                index += 1
            End If
        End While

        method.sections = convert(roots)

        Return method
    End Function

    Private Function convert(nodes As List(Of treeNode)) As InstrumentMethodSection()
        Return nodes _
            .Select(Function(node) convert(node)) _
            .ToArray
    End Function

    Private Function convert(node As treeNode) As InstrumentMethodSection
        Dim parameters As Dictionary(Of String, String) = node.parameters

        If parameters Is Nothing Then
            parameters = New Dictionary(Of String, String)
        End If

        Return New InstrumentMethodSection With {
            .title = node.title,
            .parameters = parameters,
            .subSections = convert(node.children),
            .table = node.table
        }
    End Function

    Private Function isEmptyNode(node As treeNode) As Boolean
        If node Is Nothing Then
            Return True
        End If
        If node.table IsNot Nothing Then
            Return False
        End If
        If node.parameters IsNot Nothing AndAlso node.parameters.Count > 0 Then
            Return False
        End If

        Return node.children.Count = 0
    End Function

    Private Function isTableSection(title As String) As Boolean
        Return Array.IndexOf(tableSections, title.Trim.ToUpperInvariant()) >= 0
    End Function

    ''' <summary>
    ''' Is the given text line a centered heading? A centered heading has at least
    ''' 8 leading white spaces and does not contains a value part.
    ''' </summary>
    ''' <param name="line"></param>
    ''' <returns></returns>
    Private Function isCenteredHeading(line As String) As Boolean
        Dim text As String = line.Trim

        If text.Length = 0 Then
            Return False
        End If
        If line.Length - line.TrimStart(" "c).Length < 8 Then
            Return False
        End If

        Return Not Regex.IsMatch(text, "\s{2,}")
    End Function

    ''' <summary>
    ''' Is the given text line a section heading which was written in upper case?
    ''' </summary>
    ''' <param name="line"></param>
    ''' <returns></returns>
    Private Function isCapsHeading(line As String) As Boolean
        If line.Length = 0 Then
            Return False
        End If
        If line(0) = " "c OrElse line(0) = CChar(vbTab) Then
            Return False
        End If

        Dim text As String = line.Trim
        Dim letters As Integer = 0

        If text.Length < 3 Then
            Return False
        End If
        If Regex.IsMatch(text, "\s{2,}") Then
            Return False
        End If

        For Each ch As Char In text
            If Char.IsLetter(ch) Then
                letters += 1

                If Char.IsLower(ch) Then
                    Return False
                End If
            End If
        Next

        Return letters >= 2
    End Function

    ''' <summary>
    ''' Try to parse a ``name value`` parameter line, and then store the parsed
    ''' parameter into the given method section.
    ''' </summary>
    ''' <param name="line"></param>
    ''' <param name="current"></param>
    ''' <returns></returns>
    Private Function trySplitParameter(line As String, current As treeNode) As Boolean
        If line.Length = 0 Then
            Return False
        End If
        If line(0) = " "c OrElse line(0) = CChar(vbTab) Then
            Return False
        End If
        If isCapsHeading(line) Then
            Return False
        End If

        Dim name As String = Nothing
        Dim value As String = Nothing
        Dim separator As Match = Regex.Match(line, "\s{2,}")

        If separator.Success Then
            name = line.Substring(0, separator.Index).Trim
            value = line.Substring(separator.Index).Trim
        Else
            ' the method text may uses only one white space as the separator,
            ' example as: "Base Tunefile C:\Tune\HESI_Metabolomics_NEG_2019.mstune"
            Dim whiteSpace As Integer = line.LastIndexOf(" "c)

            If whiteSpace > 0 Then
                Dim tail As String = line.Substring(whiteSpace).Trim

                If isValueText(tail) Then
                    name = line.Substring(0, whiteSpace).Trim
                    value = tail
                End If
            End If
        End If

        If String.IsNullOrWhiteSpace(name) Then
            Return False
        End If

        If current Is Nothing Then
            Return False
        End If

        If current.parameters Is Nothing Then
            current.parameters = New Dictionary(Of String, String)
        End If

        current.parameters(name) = value

        Return True
    End Function

    ''' <summary>
    ''' Does the given text looks like a parameter value?
    ''' </summary>
    ''' <param name="text"></param>
    ''' <returns></returns>
    Private Function isValueText(text As String) As Boolean
        If String.IsNullOrWhiteSpace(text) Then
            Return False
        End If

        For Each ch As Char In text
            If Char.IsDigit(ch) Then
                Return True
            End If
            If ch = ":"c OrElse ch = "\"c Then
                Return True
            End If
        Next

        Select Case text.Trim.ToLowerInvariant()
            Case "on", "off", "true", "false", "yes", "no", "none", "all", "best", "negative", "positive"
                Return True
            Case Else
                Return False
        End Select
    End Function

    ''' <summary>
    ''' Parse the table data of a table method section, example as the ``LOCK MASSES``
    ''' section or the ``EXCLUSION LIST`` section.
    ''' </summary>
    ''' <param name="lines"></param>
    ''' <param name="index"></param>
    ''' <param name="node"></param>
    ''' <returns>the line index after the table was parsed</returns>
    Private Function parseTable(lines As String(), index As Integer, node As treeNode) As Integer
        Dim table As New InstrumentMethodTable With {
            .columns = New String() {},
            .units = New String() {},
            .rows = New Dictionary(Of String, String)() {}
        }

        While index < lines.Length AndAlso String.IsNullOrWhiteSpace(lines(index))
            index += 1
        End While

        If index >= lines.Length Then
            node.table = table
            Return index
        End If

        If Regex.IsMatch(lines(index), "^\s*\(no entries\)\s*$", RegexOptions.IgnoreCase) Then
            node.table = table
            Return index + 1
        End If

        Dim entryCount As Match = Regex.Match(lines(index), "^\s*(?<count>\d+)\s+entr(?:y|ies)\s*$", RegexOptions.IgnoreCase)

        If entryCount.Success Then
            table.count = Integer.Parse(entryCount.Groups("count").Value, CultureInfo.InvariantCulture)
            index += 1
        End If

        While index < lines.Length AndAlso String.IsNullOrWhiteSpace(lines(index))
            index += 1
        End While

        If index >= lines.Length Then
            node.table = table
            Return index
        End If

        Dim header As String = lines(index)
        Dim columns As New List(Of String)
        Dim starts As New List(Of Integer)

        For Each token As Match In Regex.Matches(header, "\S+")
            Call columns.Add(token.Value)
            Call starts.Add(token.Index)
        Next

        If columns.Count = 0 Then
            node.table = table
            Return index
        End If

        table.columns = columns.ToArray
        index += 1

        ' the units row, example as: "[m/z]     [M]      [z]     [min] [min]"
        If index < lines.Length AndAlso lines(index).Trim().StartsWith("[") Then
            table.units = alignUnits(lines(index), starts)
            index += 1
        Else
            table.units = emptyStrings(columns.Count)
        End If

        Dim rows As New List(Of Dictionary(Of String, String))

        While index < lines.Length
            Dim line As String = lines(index)

            If String.IsNullOrWhiteSpace(line) Then
                Exit While
            End If
            ' a table row always starts with a white space or a digit, a new method
            ' section or parameter line always starts with a letter
            If Not Char.IsWhiteSpace(line(0)) AndAlso Not Char.IsDigit(line(0)) Then
                Exit While
            End If

            Call rows.Add(parseRow(line, starts, table.columns))
            index += 1
        End While

        table.rows = rows.ToArray
        node.table = table

        Return index
    End Function

    Private Function emptyStrings(count As Integer) As String()
        If count <= 0 Then
            Return New String() {}
        End If

        Dim values As String() = New String(count - 1) {}

        For i As Integer = 0 To count - 1
            values(i) = ""
        Next

        Return values
    End Function

    ''' <summary>
    ''' Align the unit labels to the table columns by the character position.
    ''' </summary>
    ''' <param name="unitLine"></param>
    ''' <param name="starts"></param>
    ''' <returns></returns>
    Private Function alignUnits(unitLine As String, starts As List(Of Integer)) As String()
        Dim units As String() = emptyStrings(starts.Count)

        For Each unit As Match In Regex.Matches(unitLine, "\[[^\]]*\]")
            Dim best As Integer = -1
            Dim distance As Integer = Integer.MaxValue

            For i As Integer = 0 To starts.Count - 1
                Dim d As Integer = System.Math.Abs(starts(i) - unit.Index)

                If d < distance Then
                    distance = d
                    best = i
                End If
            Next

            If best >= 0 Then
                units(best) = unit.Value
            End If
        Next

        Return units
    End Function

    ''' <summary>
    ''' Split a table row by the column positions that was defined by the table header.
    ''' </summary>
    ''' <param name="line"></param>
    ''' <param name="starts"></param>
    ''' <param name="columns"></param>
    ''' <returns></returns>
    Private Function parseRow(line As String, starts As List(Of Integer), columns As String()) As Dictionary(Of String, String)
        Dim row As New Dictionary(Of String, String)

        For i As Integer = 0 To columns.Length - 1
            Dim from As Integer = If(i = 0, 0, starts(i))
            Dim [to] As Integer = If(i = columns.Length - 1, line.Length, starts(i + 1))
            Dim value As String = ""

            If from < line.Length Then
                [to] = System.Math.Min([to], line.Length)
                value = line.Substring(from, [to] - from).Trim
            End If

            row(columns(i)) = value
        Next

        Return row
    End Function

End Module
