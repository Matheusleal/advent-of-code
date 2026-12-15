namespace AOC2015

module Day3 =

    let private move (x,y) direction = 
       match direction with
       | '<' -> x-1 , y  
       | '^' -> x   , y+1
       | '>' -> x+1 , y  
       | 'v' -> x   , y-1
       | _ -> failwith "Invalid direction"

    let private visit (position, visited) direction =
        let nextPosition = move position direction

        nextPosition, Set.add nextPosition visited
    
    let part1 (input: string) = 
        input.ToCharArray ()
        |> Array.fold visit ((0,0), Set.singleton (0,0))
        |> snd
        |> Set.count

    let part2 (input: string) =

        let distribute (santa, robot, santaTurn, visited) direction =
            if santaTurn 
            then
                let nextPosition = move santa direction

                nextPosition, robot, false, Set.add nextPosition visited
            else
                let nextPosition = move robot direction

                santa, nextPosition, true, Set.add nextPosition visited
        
        input.ToCharArray ()
        |> Array.fold distribute ((0,0), (0,0), true, Set.singleton (0,0))
        |> fun (_,_,_, visited) -> Set.count visited