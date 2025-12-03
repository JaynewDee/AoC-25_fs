module AoC_25_fs.Lib

open System.IO

let read_input_txt (path: string) =
    File.ReadAllLines path