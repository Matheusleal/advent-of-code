namespace AOC2015

module Day3 =

    let private join map1 map2 = 
        Map.fold (
            fun acc key value -> 
                Map.add key value acc
             ) map1 map2

    let private goTo ((x,y), (map: Map<(int*int), int>)) (direction: char) =
        
        let updateMap (x,y) (map: Map<(int*int), int>) =

             let giftsToAdd = 
                map.TryFind (x,y)
                |> function
                   | Some v -> v + 1
                   | None -> 1
         
             map.Add((x,y), giftsToAdd)
        
        let newPosition = 
           match direction with
           | '<' -> (x-1 , y  )
           | '^' -> (x   , y+1)
           | '>' -> (x+1 , y  )
           | 'v' -> (x   , y-1)
           | _ -> failwith "Invalid direction"
        
        let map = updateMap newPosition map

        newPosition,map
    
    let part1 (input: string) : int =
        
        input.ToCharArray ()
        |> Seq.fold goTo ((0,0), Map.ofList [((0,0), 1)])
        |> snd
        |> Map.count

    let part2 (input: string) =
        
        let rec createRoutes (isRobot, routeSanta, routeRobot) (direction: char array) =
            match isRobot, direction with
            | _, d when d.Length = 0 -> isRobot, routeSanta, routeRobot
            | true, _ -> createRoutes ( false, routeSanta, Array.append routeRobot [|direction[0]|] ) direction[1..]
            | false, _ -> createRoutes ( true, Array.append routeSanta [|direction[0]|], routeRobot ) direction[1..]


        input.ToCharArray ()
        |> createRoutes ( false, [||],[||] )
        |> fun (_ , santa, robot) -> 
            let santaTotal = santa |> Seq.fold goTo ((0,0), Map.ofList [((0,0), 1)]) |> snd;
            let robotTotal = robot |> Seq.fold goTo ((0,0), Map.ofList [((0,0), 1)]) |> snd;

            join santaTotal robotTotal
            |> Map.count