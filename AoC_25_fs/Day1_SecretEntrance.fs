module AoC_25_fs.Day1_SecretEntrance

open System
open System.IO
open System.Linq
open Lib
    
let rotate (direction: char) (current: byref<int>) (count: int) (zeroes: byref<int>) =
    for i in seq { 1..count } do
        if direction = 'L' then
            if current = 0 then
                current <- 99
                zeroes <- zeroes + 1
            else
                current <- current - 1
        else
            if current = 99 then
                current <- 0
                zeroes <- zeroes + 1
            else
                current <- current + 1
      
        
let run () =
    let items = read_input_txt  (String.Concat [System.Environment.CurrentDirectory; "\Input\day1_1.txt"])
    
    let mutable current = 50
    let mutable times_at_zero = 0
    
    for item in items do
        rotate item[0] &current (int item[1..]) &times_at_zero

    printfn $"%i{times_at_zero}"
    
    ()
