namespace AOC2015

module Day2 =
    let private parseDimentions (raw: string): (int*int*int) =
        raw.Split 'x'
        |> function
           | [|l;w;h|] -> int l, int w, int h
           | _ -> failwith $"Invalid present dimentions: {raw}"

    let private calcArea (length: int, width: int, height: int): int =
          (2 * length * width)
        + (2 * width  * height)
        + (2 * height * length)

    let private calcPerimeter (length: int, width: int, height: int): int =
        [|length; width; height|] 
        |> Array.sort
        |> fun x -> x[0] * 2 + x[1] * 2


    let private calcSlack (length: int, width: int, height: int): int =
        let lw = length * width
        let lh = length * height
        let hw = height * width

        [|lw; lh; hw|] |> Array.min
    
    let private calcBow (length: int, width: int, height: int): int =
        length * width * height
               
    let part1 (input: string seq) : int*int = 
        
        let compute (totalPaper: int, totalSlack: int) (raw: string): int*int =
            let dimensions  = raw        |> parseDimentions
            let area        = dimensions |> calcArea
            let slack       = dimensions |> calcSlack

            totalPaper + area, totalSlack + slack

        input |> Seq.fold compute (0,0)

    let part2 (input: string seq) : int*int =
        
        let compute (totalRibbon: int, totalBow: int) (raw: string): int*int =
            let dimensions  = raw        |> parseDimentions
            let ribbon      = dimensions |> calcPerimeter
            let bow         = dimensions |> calcBow

            totalRibbon + ribbon, totalBow + bow

        input |> Seq.fold compute (0,0)
            
