require(mzkit);

imports "ThermoRaw" from "mzkit";

for(let raw in c("Z:\KF2206095_Hilic_NEG_HFX4_20220628_QC6.raw",
"D:\c_drive\WeChat Files\wxid_3v9pctqnr9pa52\FileStorage\File\2026-12\55ad8ec519ebe0d3477a8417d5f5b727_91f84f2e881fa374316fdacbd28b8392_8.raw")) {

    let file = open.raw(raw);

    # extract the experiment metadata from the raw file
    let meta = raw_metadata(file);
    let json = jsonlite::toJSON(meta, pretty = TRUE);

    writeLines(json, con = here(`${basename(raw)}_metadata.json`));

    print("[OK] the raw file metadata was saved to G:/mzkit/Rscript/demo/raw_metadata.json");
}



