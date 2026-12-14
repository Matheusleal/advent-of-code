namespace AOC2015

module Day2 =
    let private parseDimentions (raw: string): (int*int*int) =
        raw.Split 'x'
        |> function
           | [|l;w;h|] -> int l, int w, int h
           | _ -> failwith $"Invalid present dimentions: {raw}"

    let private smalledTwo (a,b,c): int*int =
        let smallest = min a (min b c)
        let middle = max (min a b) (min (max a b) c)

        smallest, middle

    let private calcArea (length: int, width: int, height: int): int =
        2 * ( length * width 
             + width * height 
             + height * length )

    let private calcPerimeter (length: int, width: int, height: int): int =
        let a, b = smalledTwo (length, width, height)
        2 * (a + b)

    let private calcSlack (length: int, width: int, height: int): int =
        min (length * width) (min (width * height) (height * length))
    
    let private calcBow (length: int, width: int, height: int): int =
        length * width * height

    let private aggregate 
        (calculate: (int*int*int -> int*int)) 
        (input: string seq): int*int =
        
        input
        |> Seq.fold (
            fun (totalFirst, totalSecond) raw ->
                let dimensions = parseDimentions raw
                let first, second = calculate dimensions
                
                totalFirst + first, totalSecond + second
            ) (0,0)
               
    let part1 (input: string seq) : int*int =        
        aggregate (
            fun dimensions ->
                calcArea dimensions,
                calcSlack dimensions                    
            ) input

    let part2 (input: string seq) : int*int =       
        aggregate (
            fun dimensions ->
                calcPerimeter dimensions,
                calcBow dimensions
            ) input 
