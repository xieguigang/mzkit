Imports System.Globalization
Imports System.IO
Imports BioNovoGene.Analytical.MassSpectrometry.Assembly.ThermoRawFileReader.DataObjects
Imports ThermoFisher.CommonCore.Data.Business
Imports ThermoFisher.CommonCore.Data.Interfaces

Namespace DataObjects

    ''' <summary>
    ''' The structured metadata of a Thermo Fisher ``*.raw`` file, includes the
    ''' original storage location of the raw file, the instrument information, the
    ''' experiment parameters, the operator comments, the sample sequence and the
    ''' scan parameters.
    ''' </summary>
    Public Class ThermoRawMetadata

        ''' <summary>
        ''' The original storage location of the raw file.
        ''' </summary>
        Public Property file As RawFileLocation

        ''' <summary>
        ''' Information about the mass spectrometer which acquired the raw file.
        ''' </summary>
        Public Property instrument As InstrumentInformation

        ''' <summary>
        ''' The acquisition parameters of the whole experiment (run header).
        ''' </summary>
        Public Property experiment As ExperimentParameters

        ''' <summary>
        ''' Comments and free text which was written by the experiment operator.
        ''' </summary>
        Public Property comments As OperatorComments

        ''' <summary>
        ''' The sample sheet (上机序列) information which was used for the acquisition.
        ''' </summary>
        Public Property sequence As SampleSequence

        ''' <summary>
        ''' The instrument methods and the tune methods which were used by the experiment.
        ''' </summary>
        Public Property methods As MethodInformation

        ''' <summary>
        ''' All of the devices (MS, analog, UV, ...) that have their data stored in the raw file.
        ''' </summary>
        Public Property devices As DeviceInformation()

        ''' <summary>
        ''' The scan parameters of each scan in the raw file.
        ''' </summary>
        Public Property scans As ScanParameters()

    End Class

    ''' <summary>
    ''' The storage location of the ``*.raw`` file.
    ''' </summary>
    Public Class RawFileLocation

        ''' <summary>
        ''' The path of the raw file that was opened by the reader.
        ''' </summary>
        Public Property path As String

        ''' <summary>
        ''' The file name (without the directory part) of the raw file.
        ''' </summary>
        Public Property name As String

        ''' <summary>
        ''' The directory that contains the raw file.
        ''' </summary>
        Public Property directory As String

        ''' <summary>
        ''' The file size in bytes.
        ''' </summary>
        Public Property size As Long

        ''' <summary>
        ''' The date time when the raw file was created.
        ''' </summary>
        Public Property creationTime As String

        ''' <summary>
        ''' The date time when the raw file was modified at the last time.
        ''' </summary>
        Public Property modifiedTime As String

        ''' <summary>
        ''' The number of times that the raw file was modified.
        ''' </summary>
        Public Property numberOfModifications As Integer

        ''' <summary>
        ''' The number of times that the instrument was calibrated.
        ''' </summary>
        Public Property numberOfCalibrations As Integer

        ''' <summary>
        ''' The file type of the raw file, usually be ``Raw``.
        ''' </summary>
        Public Property fileType As String

        ''' <summary>
        ''' The version number of the raw file format.
        ''' </summary>
        Public Property version As Integer

        ''' <summary>
        ''' The description text of the raw file.
        ''' </summary>
        Public Property description As String

        ''' <summary>
        ''' The name of the computer on which the raw file was acquired.
        ''' </summary>
        Public Property computerName As String

    End Class

    ''' <summary>
    ''' Information about the mass spectrometer.
    ''' </summary>
    Public Class InstrumentInformation

        ''' <summary>
        ''' The instrument name.
        ''' </summary>
        Public Property name As String

        ''' <summary>
        ''' The instrument model, example as ``Orbitrap Fusion``.
        ''' </summary>
        Public Property model As String

        ''' <summary>
        ''' The serial number of the instrument.
        ''' </summary>
        Public Property serialNumber As String

        ''' <summary>
        ''' The version of the acquisition software.
        ''' </summary>
        Public Property softwareVersion As String

        ''' <summary>
        ''' The version of the instrument hardware.
        ''' </summary>
        Public Property hardwareVersion As String

        ''' <summary>
        ''' The instrument flags, example as ``MS`` or ``MS, MS``.
        ''' </summary>
        Public Property flags As String

        ''' <summary>
        ''' The data units of the stored intensity values.
        ''' </summary>
        Public Property units As String

        ''' <summary>
        ''' The label of the x axis.
        ''' </summary>
        Public Property axisLabelX As String

        ''' <summary>
        ''' The label of the y axis.
        ''' </summary>
        Public Property axisLabelY As String

        ''' <summary>
        ''' The labels of the acquisition channels.
        ''' </summary>
        Public Property channelLabels As String()

        ''' <summary>
        ''' Does the instrument generate accurate mass precursor values?
        ''' </summary>
        Public Property accurateMassPrecursors As Boolean

        ''' <summary>
        ''' Is the instrument information valid?
        ''' </summary>
        Public Property isValid As Boolean

    End Class

    ''' <summary>
    ''' The acquisition parameters of the whole experiment, as that was stored in the run header.
    ''' </summary>
    Public Class ExperimentParameters

        ''' <summary>
        ''' The scan number of the first scan.
        ''' </summary>
        Public Property firstScan As Integer

        ''' <summary>
        ''' The scan number of the last scan.
        ''' </summary>
        Public Property lastScan As Integer

        ''' <summary>
        ''' The total number of the scans that stored in the raw file.
        ''' </summary>
        Public Property scanCount As Integer

        ''' <summary>
        ''' The retention time (in minutes) of the first scan.
        ''' </summary>
        Public Property startTime As Double

        ''' <summary>
        ''' The retention time (in minutes) of the last scan.
        ''' </summary>
        Public Property endTime As Double

        ''' <summary>
        ''' The expected run time (in minutes) of the experiment.
        ''' </summary>
        Public Property expectedRunTime As Double

        ''' <summary>
        ''' The mass resolution of the experiment.
        ''' </summary>
        Public Property massResolution As Double

        ''' <summary>
        ''' The lowest mass value of the experiment.
        ''' </summary>
        Public Property lowestMass As Double

        ''' <summary>
        ''' The highest mass value of the experiment.
        ''' </summary>
        Public Property highestMass As Double

        ''' <summary>
        ''' The maximum intensity value of the experiment.
        ''' </summary>
        Public Property maxIntensity As Double

        ''' <summary>
        ''' The maximum integrated intensity value of the experiment.
        ''' </summary>
        Public Property maxIntegratedIntensity As Double

        ''' <summary>
        ''' The number of decimal digits used in the mass precision of the scan filters.
        ''' </summary>
        Public Property filterMassPrecision As Integer

        ''' <summary>
        ''' The tolerance unit that was used by the experiment.
        ''' </summary>
        Public Property toleranceUnit As String

        ''' <summary>
        ''' The number of the status log entries.
        ''' </summary>
        Public Property statusLogCount As Integer

        ''' <summary>
        ''' The number of the error log entries.
        ''' </summary>
        Public Property errorLogCount As Integer

        ''' <summary>
        ''' The number of the tune data sections.
        ''' </summary>
        Public Property tuneDataCount As Integer

        ''' <summary>
        ''' The number of the trailer extra fields.
        ''' </summary>
        Public Property trailerExtraCount As Integer

    End Class

    ''' <summary>
    ''' The comments which were written by the experiment operator.
    ''' </summary>
    Public Class OperatorComments

        ''' <summary>
        ''' The account id of the operator who created the raw file.
        ''' </summary>
        Public Property createdBy As String

        ''' <summary>
        ''' The logon name of the operator who created the raw file.
        ''' </summary>
        Public Property createdByLogon As String

        ''' <summary>
        ''' The account id of the operator who modified the raw file at the last time.
        ''' </summary>
        Public Property modifiedBy As String

        ''' <summary>
        ''' The logon name of the operator who modified the raw file at the last time.
        ''' </summary>
        Public Property modifiedByLogon As String

        ''' <summary>
        ''' The description text of the raw file.
        ''' </summary>
        Public Property description As String

        ''' <summary>
        ''' The first run comment.
        ''' </summary>
        Public Property comment1 As String

        ''' <summary>
        ''' The second run comment.
        ''' </summary>
        Public Property comment2 As String

        ''' <summary>
        ''' The comment which was written for the sample.
        ''' </summary>
        Public Property sampleComment As String

        ''' <summary>
        ''' The user defined text fields which were stored in the sample sequence.
        ''' </summary>
        Public Property userText As String()

        ''' <summary>
        ''' The user labels which were defined in the raw file.
        ''' </summary>
        Public Property userLabels As String()

    End Class

    ''' <summary>
    ''' The sample sheet (上机序列) information of the raw file.
    ''' </summary>
    Public Class SampleSequence

        ''' <summary>
        ''' The name of the sample.
        ''' </summary>
        Public Property sampleName As String

        ''' <summary>
        ''' The id of the sample.
        ''' </summary>
        Public Property sampleId As String

        ''' <summary>
        ''' The sample type, example as ``Sample``, ``Blank`` or ``QC``.
        ''' </summary>
        Public Property sampleType As String

        ''' <summary>
        ''' The row number of the sample in the sample sheet.
        ''' </summary>
        Public Property rowNumber As Integer

        ''' <summary>
        ''' The vial position of the sample.
        ''' </summary>
        Public Property vial As String

        ''' <summary>
        ''' The injection volume of the sample.
        ''' </summary>
        Public Property injectionVolume As Double

        ''' <summary>
        ''' The dilution factor of the sample.
        ''' </summary>
        Public Property dilutionFactor As Double

        ''' <summary>
        ''' The calibration level of the sample.
        ''' </summary>
        Public Property calibrationLevel As String

        ''' <summary>
        ''' The calibration file that was used by the sample.
        ''' </summary>
        Public Property calibrationFile As String

        ''' <summary>
        ''' The amount of the internal standard.
        ''' </summary>
        Public Property internalStandardAmount As Double

        ''' <summary>
        ''' The volume of the sample.
        ''' </summary>
        Public Property sampleVolume As Double

        ''' <summary>
        ''' The weight of the sample.
        ''' </summary>
        Public Property sampleWeight As Double

        ''' <summary>
        ''' The barcode of the sample.
        ''' </summary>
        Public Property barcode As String

        ''' <summary>
        ''' The status of the sample barcode.
        ''' </summary>
        Public Property barcodeStatus As String

        ''' <summary>
        ''' The instrument method file that was assigned to the sample.
        ''' </summary>
        Public Property instrumentMethodFile As String

        ''' <summary>
        ''' The processing method file that was assigned to the sample.
        ''' </summary>
        Public Property processingMethodFile As String

        ''' <summary>
        ''' The raw file name that was assigned to the sample.
        ''' </summary>
        Public Property rawFileName As String

        ''' <summary>
        ''' The data path of the sample sequence.
        ''' </summary>
        Public Property path As String

        ''' <summary>
        ''' The user defined text fields of the sample.
        ''' </summary>
        Public Property userText As String()

        ''' <summary>
        ''' The compound names that were defined in the sample sequence.
        ''' </summary>
        Public Property compounds As String()

        ''' <summary>
        ''' The auto sampler information of the sample.
        ''' </summary>
        Public Property autoSampler As AutoSampler

    End Class

    ''' <summary>
    ''' The auto sampler information of the sample.
    ''' </summary>
    Public Class AutoSampler

        ''' <summary>
        ''' The name of the tray which holds the sample vial.
        ''' </summary>
        Public Property trayName As String

        ''' <summary>
        ''' The shape of the tray, example as ``Square`` or ``Round``.
        ''' </summary>
        Public Property trayShape As String

        ''' <summary>
        ''' The index of the tray.
        ''' </summary>
        Public Property trayIndex As Integer

        ''' <summary>
        ''' The index of the vial in the tray.
        ''' </summary>
        Public Property vialIndex As Integer

        ''' <summary>
        ''' The total number of the vials in the tray.
        ''' </summary>
        Public Property vialsPerTray As Integer

        ''' <summary>
        ''' The number of the vials on the x axis of the tray.
        ''' </summary>
        Public Property vialsPerTrayX As Integer

        ''' <summary>
        ''' The number of the vials on the y axis of the tray.
        ''' </summary>
        Public Property vialsPerTrayY As Integer

    End Class

    ''' <summary>
    ''' The instrument methods and the tune methods of the experiment.
    ''' </summary>
    Public Class MethodInformation

        ''' <summary>
        ''' The decoded instrument methods, one method object for each instrument method
        ''' that was stored in the raw file.
        ''' </summary>
        Public Property instrumentMethods As InstrumentMethod()

        ''' <summary>
        ''' The original method text of each instrument method.
        ''' </summary>
        Public Property rawInstrumentMethods As String()

        ''' <summary>
        ''' The instrument names that were defined in the instrument method.
        ''' </summary>
        Public Property instrumentNames As String()

        ''' <summary>
        ''' The friendly names of the instruments that were defined in the instrument method.
        ''' </summary>
        Public Property friendlyNames As String()

        ''' <summary>
        ''' The tune methods of the instrument.
        ''' </summary>
        Public Property tuneMethods As TuneMethodParameters()

    End Class

    ''' <summary>
    ''' The parameters of a tune method, the dictionary key is the tune
    ''' parameter name and the dictionary value is the tune parameter value.
    ''' </summary>
    Public Class TuneMethodParameters

        ''' <summary>
        ''' The tune parameter name/value pairs.
        ''' </summary>
        Public Property parameters As Dictionary(Of String, String)

    End Class

    ''' <summary>
    ''' Information about a device that has its data stored in the raw file.
    ''' </summary>
    Public Class DeviceInformation

        ''' <summary>
        ''' The type of the device, example as ``MS``, ``Analog`` or ``UV``.
        ''' </summary>
        Public Property deviceType As String

        ''' <summary>
        ''' The device number of the given device type, it is 1 based.
        ''' </summary>
        Public Property deviceNumber As Integer

        ''' <summary>
        ''' The human readable description of the device.
        ''' </summary>
        Public Property description As String

        ''' <summary>
        ''' The instrument name of the device.
        ''' </summary>
        Public Property instrumentName As String

        ''' <summary>
        ''' The instrument model of the device.
        ''' </summary>
        Public Property model As String

        ''' <summary>
        ''' The serial number of the device.
        ''' </summary>
        Public Property serialNumber As String

        ''' <summary>
        ''' The software version of the device.
        ''' </summary>
        Public Property softwareVersion As String

        ''' <summary>
        ''' The data units of the values that were stored for this device.
        ''' </summary>
        Public Property units As String

        ''' <summary>
        ''' The label of the x axis.
        ''' </summary>
        Public Property axisLabelX As String

        ''' <summary>
        ''' The label of the y axis.
        ''' </summary>
        Public Property axisLabelY As String

    End Class

    ''' <summary>
    ''' The parameters of a single scan.
    ''' </summary>
    Public Class ScanParameters

        ''' <summary>
        ''' The scan number.
        ''' </summary>
        Public Property scanNumber As Integer

        ''' <summary>
        ''' The retention time (in minutes) of the scan.
        ''' </summary>
        Public Property retentionTime As Double

        ''' <summary>
        ''' The MS level of the scan, 1 means MS, 2 means MS/MS, 3 means MS^3 and so on.
        ''' </summary>
        Public Property msLevel As Integer

        ''' <summary>
        ''' The event number of the scan, 1 for the parent ion scan, 2 for the first fragment scan and so on.
        ''' </summary>
        Public Property eventNumber As Integer

        ''' <summary>
        ''' The ionization polarity of the scan.
        ''' </summary>
        Public Property polarity As String

        ''' <summary>
        ''' The scan type that was parsed from the scan filter text, example as
        ''' ``MS``, ``Zoom-MS``, ``CID-MSn`` or ``HCD-HMSn``.
        ''' </summary>
        Public Property scanType As String

        ''' <summary>
        ''' The original scan filter text of the scan.
        ''' </summary>
        Public Property filterText As String

        ''' <summary>
        ''' The lowest m/z value of the scan.
        ''' </summary>
        Public Property lowestMass As Double

        ''' <summary>
        ''' The highest m/z value of the scan.
        ''' </summary>
        Public Property highestMass As Double

        ''' <summary>
        ''' The total ion current of the scan.
        ''' </summary>
        Public Property totalIonCurrent As Double

        ''' <summary>
        ''' The m/z value of the base peak.
        ''' </summary>
        Public Property basePeakMZ As Double

        ''' <summary>
        ''' The intensity value of the base peak.
        ''' </summary>
        Public Property basePeakIntensity As Double

        ''' <summary>
        ''' The number of the peaks in the scan.
        ''' </summary>
        Public Property numberOfPeaks As Integer

        ''' <summary>
        ''' Is this scan a centroid scan? profile scan if this property is false.
        ''' </summary>
        Public Property centroidScan As Boolean

        ''' <summary>
        ''' Is this scan acquired on a high resolution mass analyzer?
        ''' </summary>
        Public Property ftms As Boolean

        ''' <summary>
        ''' The ion injection time (in milliseconds) of the scan.
        ''' </summary>
        Public Property ionInjectionTime As Double

        ''' <summary>
        ''' The activation method of the scan, example as ``CID``, ``HCD`` or ``ETD``.
        ''' </summary>
        Public Property activationType As String

        ''' <summary>
        ''' The collision mode of the scan.
        ''' </summary>
        Public Property collisionMode As String

        ''' <summary>
        ''' The precursor ion m/z value of the MS/MS scan.
        ''' </summary>
        Public Property parentIonMZ As Double

        ''' <summary>
        ''' The scan events of the scan, the dictionary key is the event name and
        ''' the dictionary value is the event value.
        ''' </summary>
        Public Property scanEvents As Dictionary(Of String, String)

    End Class

End Namespace

''' <summary>
''' Module for extracting the experiment metadata that was stored in a thermo fisher ``*.raw`` file.
''' </summary>
Public Module RawMetadata

    ''' <summary>
    ''' Extract the experiment metadata from the given thermo fisher raw file, includes the
    ''' original storage location of the raw file, the instrument information, the experiment
    ''' parameters, the operator comments, the sample sequence and the scan parameters.
    ''' </summary>
    ''' <param name="raw">the raw file reader that was created by ``open.raw``</param>
    ''' <param name="includeScans">should the parameters of each scan be included?</param>
    ''' <param name="scanStart">the first scan number of the scan parameters, keep this value as -1 for using the first scan of the raw file</param>
    ''' <param name="scanEnd">the last scan number of the scan parameters, keep this value as -1 for using the last scan of the raw file</param>
    ''' <returns></returns>
    Public Function Extract(raw As MSFileReader,
                            Optional includeScans As Boolean = True,
                            Optional scanStart As Integer = -1,
                            Optional scanEnd As Integer = -1) As ThermoRawMetadata

        If raw Is Nothing Then
            Throw New ArgumentNullException(NameOf(raw))
        End If

        Dim reader As XcaliburRawFileIO = raw.ThermoReader
        Dim data As IRawDataPlus = reader.RawData

        If data Is Nothing Then
            Throw New InvalidOperationException("the given raw file reader is not initialized!")
        End If

        Return New ThermoRawMetadata With {
            .file = getFileLocation(data, reader.RawFilePath),
            .instrument = getInstrument(data),
            .experiment = getExperiment(data),
            .comments = getComments(data),
            .sequence = getSequence(data),
            .methods = getMethods(data, reader),
            .devices = getDevices(reader),
            .scans = getScans(raw, includeScans, scanStart, scanEnd)
        }
    End Function

    Private Function tryGet(Of T)(getter As Func(Of T)) As T
        Try
            Return getter()
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Private Function formatTime(time As Date) As String
        If time = Date.MinValue Then
            Return ""
        Else
            Return time.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
        End If
    End Function

    Private Function getFileLocation(data As IRawDataPlus, rawfile As String) As RawFileLocation
        Dim header As IFileHeader = tryGet(Function() data.FileHeader)
        Dim location As New RawFileLocation With {
            .path = rawfile,
            .name = IO.Path.GetFileName(rawfile),
            .directory = IO.Path.GetDirectoryName(rawfile),
            .computerName = tryGet(Function() data.ComputerName)
        }

        Try
            If IO.File.Exists(rawfile) Then
                location.size = New IO.FileInfo(rawfile).Length
            End If
        Catch ex As Exception
            Call App.LogException(ex)
        End Try

        If header Is Nothing Then
            Return location
        End If

        With location
            .creationTime = formatTime(header.CreationDate)
            .modifiedTime = formatTime(header.ModifiedDate)
            .numberOfModifications = header.NumberOfTimesModified
            .numberOfCalibrations = header.NumberOfTimesCalibrated
            .fileType = header.FileType.ToString
            .version = header.Revision
            .description = header.FileDescription
        End With

        Return location
    End Function

    Private Function getInstrument(data As IRawDataPlus) As InstrumentInformation
        Dim inst As InstrumentData = tryGet(Function() data.GetInstrumentData())

        If inst Is Nothing Then
            Return New InstrumentInformation
        End If

        Return New InstrumentInformation With {
            .name = inst.Name,
            .model = inst.Model,
            .serialNumber = inst.SerialNumber,
            .softwareVersion = inst.SoftwareVersion,
            .hardwareVersion = inst.HardwareVersion,
            .flags = inst.Flags,
            .units = inst.Units.ToString,
            .axisLabelX = inst.AxisLabelX,
            .axisLabelY = inst.AxisLabelY,
            .channelLabels = inst.ChannelLabels,
            .accurateMassPrecursors = inst.HasAccurateMassPrecursors,
            .isValid = inst.IsValid
        }
    End Function

    Private Function getExperiment(data As IRawDataPlus) As ExperimentParameters
        Dim run As IRunHeader = tryGet(Function() data.RunHeaderEx)

        If run Is Nothing Then
            Return New ExperimentParameters
        End If

        Return New ExperimentParameters With {
            .firstScan = run.FirstSpectrum,
            .lastScan = run.LastSpectrum,
            .scanCount = run.SpectraCount,
            .startTime = run.StartTime,
            .endTime = run.EndTime,
            .expectedRunTime = run.ExpectedRunTime,
            .massResolution = run.MassResolution,
            .lowestMass = run.LowMass,
            .highestMass = run.HighMass,
            .maxIntensity = run.MaxIntensity,
            .maxIntegratedIntensity = run.MaxIntegratedIntensity,
            .filterMassPrecision = run.FilterMassPrecision,
            .toleranceUnit = run.ToleranceUnit.ToString,
            .statusLogCount = run.StatusLogCount,
            .errorLogCount = run.ErrorLogCount,
            .tuneDataCount = run.TuneDataCount,
            .trailerExtraCount = run.TrailerExtraCount
        }
    End Function

    Private Function getComments(data As IRawDataPlus) As OperatorComments
        Dim header As IFileHeader = tryGet(Function() data.FileHeader)
        Dim run As IRunHeader = tryGet(Function() data.RunHeaderEx)
        Dim sample As ISampleInformation = tryGet(Function() data.SampleInformation)
        Dim comments As New OperatorComments With {
            .userLabels = tryGet(Function() data.UserLabel)
        }

        If Not header Is Nothing Then
            comments.createdBy = header.WhoCreatedId
            comments.createdByLogon = header.WhoCreatedLogon
            comments.modifiedBy = header.WhoModifiedId
            comments.modifiedByLogon = header.WhoModifiedLogon
            comments.description = header.FileDescription
        End If

        If Not run Is Nothing Then
            comments.comment1 = run.Comment1
            comments.comment2 = run.Comment2
        End If

        If Not sample Is Nothing Then
            comments.sampleComment = sample.Comment
            comments.userText = sample.UserText
        End If

        Return comments
    End Function

    Private Function getSequence(data As IRawDataPlus) As SampleSequence
        Dim sample As ISampleInformation = tryGet(Function() data.SampleInformation)
        Dim tray As IAutoSamplerInformation = tryGet(Function() data.AutoSamplerInformation)
        Dim sequence As New SampleSequence

        If Not sample Is Nothing Then
            With sequence
                .sampleName = sample.SampleName
                .sampleId = sample.SampleId
                .sampleType = sample.SampleType.ToString
                .rowNumber = sample.RowNumber
                .vial = sample.Vial
                .injectionVolume = sample.InjectionVolume
                .dilutionFactor = sample.DilutionFactor
                .calibrationLevel = sample.CalibrationLevel
                .calibrationFile = sample.CalibrationFile
                .internalStandardAmount = sample.IstdAmount
                .sampleVolume = sample.SampleVolume
                .sampleWeight = sample.SampleWeight
                .barcode = sample.Barcode
                .barcodeStatus = sample.BarcodeStatus.ToString
                .instrumentMethodFile = sample.InstrumentMethodFile
                .processingMethodFile = sample.ProcessingMethodFile
                .rawFileName = sample.RawFileName
                .path = sample.Path
                .userText = sample.UserText
            End With
        End If

        If Not tray Is Nothing Then
            sequence.autoSampler = New AutoSampler With {
                .trayName = tray.TrayName,
                .trayShape = tray.TrayShape.ToString,
                .trayIndex = tray.TrayIndex,
                .vialIndex = tray.VialIndex,
                .vialsPerTray = tray.VialsPerTray,
                .vialsPerTrayX = tray.VialsPerTrayX,
                .vialsPerTrayY = tray.VialsPerTrayY
            }
        End If

        sequence.compounds = tryGet(Function() data.GetCompoundNames())

        Return sequence
    End Function

    Private Function getTuneParameters(data As IRawDataPlus) As TuneMethodParameters()
        Dim tunes As New List(Of TuneMethodParameters)
        Dim count As Integer = tryGet(Function() data.GetTuneDataCount())

        If count <= 0 Then
            Return tunes.ToArray
        End If

        For index As Integer = 0 To count - 1
            Dim tuneIndex As Integer = index
            Dim entry As LogEntry = tryGet(Function() data.GetTuneData(tuneIndex))

            If entry Is Nothing OrElse entry.Length <= 0 Then
                Continue For
            End If

            Dim parameters As New Dictionary(Of String, String)

            For i As Integer = 0 To entry.Length - 1
                Dim name As String = entry.Labels(i)

                If i < entry.Values.Length Then
                    parameters(name) = entry.Values(i)
                End If
            Next

            tunes.Add(New TuneMethodParameters With {.parameters = parameters})
        Next

        Return tunes.ToArray
    End Function

    Private Function getMethods(data As IRawDataPlus, reader As XcaliburRawFileIO) As MethodInformation
        Dim methods As New MethodInformation
        Dim texts As String()

        ' the instrument methods are already loaded when the raw file was opened
        If Not reader.FileInfo Is Nothing AndAlso reader.FileInfo.InstMethods.Count > 0 Then
            texts = reader.FileInfo.InstMethods.ToArray
        Else
            Dim buffer As New List(Of String)
            Dim count As Integer = tryGet(Function() data.InstrumentMethodsCount)

            For index As Integer = 0 To count - 1
                Dim methodIndex As Integer = index
                Dim method As String = tryGet(Function() data.GetInstrumentMethod(methodIndex))

                If Not String.IsNullOrWhiteSpace(method) Then
                    buffer.Add(method)
                End If
            Next

            texts = buffer.ToArray
        End If

        methods.rawInstrumentMethods = texts
        methods.instrumentMethods = texts _
            .Select(Function(text) InstrumentMethodParser.Parse(text)) _
            .ToArray
        methods.instrumentNames = tryGet(Function() data.GetAllInstrumentNamesFromInstrumentMethod())
        methods.friendlyNames = tryGet(Function() data.GetAllInstrumentFriendlyNamesFromInstrumentMethod())
        methods.tuneMethods = getTuneParameters(data)

        Return methods
    End Function

    Private Function getDevices(reader As XcaliburRawFileIO) As DeviceInformation()
        Dim devices As New List(Of DeviceInformation)

        If reader.FileInfo Is Nothing Then
            Return devices.ToArray
        End If

        For Each device As KeyValuePair(Of Device, Integer) In reader.FileInfo.Devices
            For number As Integer = 1 To device.Value
                Dim info As New DeviceInformation With {
                    .deviceType = device.Key.ToString,
                    .deviceNumber = number
                }
                Dim deviceType As Device = device.Key
                Dim deviceNumber As Integer = number
                Dim detail As DeviceInfo = tryGet(Function() reader.GetDeviceInfo(deviceType, deviceNumber))

                If Not detail Is Nothing Then
                    With info
                        .description = detail.DeviceDescription
                        .instrumentName = detail.InstrumentName
                        .model = detail.Model
                        .serialNumber = detail.SerialNumber
                        .softwareVersion = detail.SoftwareVersion
                        .units = detail.Units.ToString
                        .axisLabelX = detail.AxisLabelX
                        .axisLabelY = detail.AxisLabelY
                    End With
                End If

                devices.Add(info)
            Next
        Next

        Return devices.ToArray
    End Function

    ''' <summary>
    ''' Get the ionization polarity of the scan. If the polarity value from the
    ''' scan info is unknown, then this function will try to parse the polarity
    ''' value from the scan filter text, example as: ``FTMS + p ESI Full ms``.
    ''' </summary>
    ''' <param name="info"></param>
    ''' <returns></returns>
    Private Function getPolarity(info As SingleScanInfo) As String
        Dim polarity As String = info.IonMode.ToString

        If Not String.Equals(polarity, "Unknown", StringComparison.OrdinalIgnoreCase) Then
            Return polarity
        End If

        Dim filter As String = If(info.FilterText, "").Trim

        For Each token As String In filter.Split({" "c, CChar(vbTab)}, StringSplitOptions.RemoveEmptyEntries)
            If token = "+" Then
                Return "Positive"
            ElseIf token = "-" Then
                Return "Negative"
            End If
        Next

        Return polarity
    End Function

    Private Function getScans(raw As MSFileReader,
                              includeScans As Boolean,
                              scanStart As Integer,
                              scanEnd As Integer) As ScanParameters()

        Dim scans As New List(Of ScanParameters)

        If Not includeScans Then
            Return scans.ToArray
        End If

        Dim last As Integer = If(scanEnd <= 0, raw.ScanMax, scanEnd)
        Dim first As Integer = If(scanStart <= 0, raw.ScanMin, scanStart)

        For scan As Integer = first To last
            Dim scanNumber As Integer = scan
            Dim info As SingleScanInfo = tryGet(Function() raw.GetScanInfo(scanNumber))

            If info Is Nothing Then
                Continue For
            End If

            Dim events As New Dictionary(Of String, String)

            For Each evt As KeyValuePair(Of String, String) In info.ScanEvents
                events(evt.Key) = evt.Value
            Next

            scans.Add(New ScanParameters With {
                .scanNumber = info.ScanNumber,
                .retentionTime = info.RetentionTime,
                .msLevel = info.MSLevel,
                .eventNumber = info.EventNumber,
                .polarity = getPolarity(info),
                .scanType = XcaliburRawFileIO.GetScanTypeNameFromThermoScanFilterText(info.FilterText),
                .filterText = info.FilterText,
                .lowestMass = info.LowMass,
                .highestMass = info.HighMass,
                .totalIonCurrent = info.TotalIonCurrent,
                .basePeakMZ = info.BasePeakMZ,
                .basePeakIntensity = info.BasePeakIntensity,
                .numberOfPeaks = info.NumPeaks,
                .centroidScan = info.IsCentroided,
                .ftms = info.IsFTMS,
                .ionInjectionTime = info.IonInjectionTime,
                .activationType = info.ActivationType.ToString,
                .collisionMode = info.CollisionMode,
                .parentIonMZ = info.ParentIonMZ,
                .scanEvents = events
            })
        Next

        Return scans.ToArray
    End Function

End Module
