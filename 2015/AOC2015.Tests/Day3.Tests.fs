namespace AOC2015Tests

open Xunit
open AOC2015

module Day3tests =
    
    [<Theory>]
    [<InlineData(">", 2)>]
    [<InlineData("^>v<", 4)>]
    [<InlineData("^v^v^v^v^v", 2)>]
    let ``D3P1: should delivery at the exactly amount of houses`` 
        (input: string) 
        (expected: int) =

        let result = Day3.part1 input

        Assert.Equal(expected, result)

    [<Theory>]
    [<InlineData("^v", 3)>]
    [<InlineData("^>v<", 3)>]
    [<InlineData("^v^v^v^v^v", 11)>]
    let ``D3P2: should delivery at the exactly amount of houses with Robo-Santa`` 
        (input: string) 
        (expected: int) =

        let result = Day3.part2 input

        Assert.Equal(expected, result)