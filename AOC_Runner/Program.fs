
open AOC_Runner
open AOC2015

let day1Input = FileHelper.loadInputText "day1"
let day2Input = FileHelper.loadInputTextAsList "day2"
let day3Input = FileHelper.loadInputText "day3"

printfn "Running https://adventofcode.com/<year>"

day1Input
|> Day1.part1
|> fun x -> printfn $"Day 1, Part 1 = {x}"

day1Input
|> Day1.part2
|> fun x -> printfn $"Day 1, Part 2 = {x}"


day2Input
|> Day2.part1
|> fun (paper, slack) -> printfn $"Day 2, Part 1 = (paper = {paper}; slack = {slack}; total = {paper + slack})"

day2Input
|> Day2.part2
|> fun (ribbon, bow) -> printfn $"Day 2, Part 1 = (ribbon = {ribbon}; bow = {bow}; total = {ribbon + bow})"

day3Input
|> Day3.part1
|> fun x -> printfn $"Day 3, Part 1 = {x}"

day3Input
|> Day3.part2
|> fun x -> printfn $"Day 3, Part 2 = {x}"