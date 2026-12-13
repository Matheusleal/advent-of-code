namespace AOC2015Tests

open Xunit
open AOC2015

module Day2Tests =

    type private TestDataPart1() =
        inherit TheoryData<string seq, int, int>()

        do
            base.Add(seq {"2x3x4"}, 52, 6)
            base.Add(seq {"3x4x2"}, 52, 6)
            base.Add(seq {"4x3x2"}, 52, 6)

            base.Add(seq {"1x1x10"}, 42, 1)
            base.Add(seq {"1x10x1"}, 42, 1)
            base.Add(seq {"10x1x1"}, 42, 1)

            base.Add(seq {"4x3x2"; "10x1x1"}, 94, 7)
            base.Add(seq {"4x3x2"; "10x1x1"; "4x3x2"; "10x1x1"}, 188, 14)

    type private TestdatePart2() =
        inherit TheoryData<string seq, int, int>()

        do
            base.Add(seq {"2x3x4"}, 10, 24)
            base.Add(seq {"1x1x10"}, 4, 10)

    [<Theory>]
    [<ClassData(typeof<TestDataPart1>)>]
    let ``D2P1 : Should have the exactly paper size`` 
        (input: string seq) 
        (expectedPaper: int)
        (expectedSlack: int) =
        
        let (paper, slack) = Day2.part1 input
    
        Assert.Equal(expectedPaper, paper)
        Assert.Equal(expectedSlack, slack)
        Assert.Equal(expectedPaper + expectedSlack, paper + slack)


    [<Theory>]
    [<ClassData(typeof<TestdatePart2>)>]
    let ``D2P2 : Should have the right ribbon size`` 
        (input: string seq) 
        (expectedRibbon: int)
        (expectedBow: int) =
        
        let (ribbon, bow) = Day2.part2 input
    
        Assert.Equal(expectedRibbon, ribbon)
        Assert.Equal(expectedBow, bow)
        Assert.Equal(expectedRibbon + expectedBow, ribbon + bow)

