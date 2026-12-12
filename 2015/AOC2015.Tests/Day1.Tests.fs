module AOC2015Tests

open System
open Xunit

open AOC2015

module Day1Tests =

    [<Theory>]
    [<InlineData("(())", 0)>]
    [<InlineData("()()", 0)>]
    [<InlineData("(((", 3)>]
    [<InlineData("(()(()(", 3)>]
    [<InlineData("))(((((", 3)>]
    [<InlineData("())", -1)>]
    [<InlineData("))(", -1)>]
    [<InlineData(")))", -3)>]
    [<InlineData(")())(   ))", -3)>]
    let ``D1P1 : Should be at the right floor`` (input: string) (expected: int) =
        
        let result = Day1.part1 input
    
        Assert.Equal(expected, result)


    [<Theory>]
    [<InlineData(")", 1)>]
    [<InlineData("()())", 5)>]
    let ``D1P2 : Should find basement at the right position`` (input: string) (expected: int) =
        
        let result = Day1.part2 input
    
        Assert.Equal(expected, result)

