namespace AOC_Runner

open System
open System.IO

module FileHelper =
    let private formatPath fileName = $"{AppContext.BaseDirectory}\Inputs\{fileName}.txt"

    let loadInputText (fileName: string) = 
        File.ReadAllText (formatPath fileName)

    let loadInputTextAsList (fileName: string) = 
        File.ReadAllLines (formatPath fileName)