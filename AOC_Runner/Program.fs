
open AOC_Runner
open AOC2015

let day1File = FileHelper.loadInputText "day1"

day1File
|> Day1.part1
|> fun x -> printfn $"Day 1, Part 1 = {x}"

day1File
|> Day1.part2
|> fun x -> printfn $"Day 1, Part 2 = {x}"
