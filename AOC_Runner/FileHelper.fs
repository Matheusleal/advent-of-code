namespace AOC_Runner

open System.IO

module FileHelper =
    let loadInput (fileName: string) = File.ReadAllText $"Inputs\{fileName}.txt"