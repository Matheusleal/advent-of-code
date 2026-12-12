namespace AOC2015

module Day1 =

    let part1 (input: string) : int =
        let compute (floor: int) (step: char) =
            match step with
            | '(' -> floor + 1
            | ')' -> floor - 1
            | _ -> floor
        
        input 
        |> Seq.fold (fun floor c -> compute floor c) 0

    let part2 (input: string) : int =
        let rec compute (floor: int) (position: int) (input: string) =
            if floor = -1 
            then position 
            else
                match input[position] with
                    | '(' -> compute (floor + 1) (position + 1) input 
                    | ')' -> compute (floor - 1) (position + 1) input 
                    | _ -> position
        
        input
        |> compute 0 0
        