
open AOC_Runner
open AOC2015

FileHelper.loadInput "day1part1"
|> Day1.part1
|> fun x -> printfn $"Day 1, Part 1 = {x}"

FileHelper.loadInput "day1part1"
|> Day1.part2
|> fun x -> printfn $"Day 1, Part 2 = {x}"
