namespace AOC2015

module Day3 =

    let join (p:Map<'a,'b>) (q:Map<'a,'b>) = 
        Map(Seq.concat [ (Map.toSeq p) ; (Map.toSeq q) ])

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
        
        let rec createRoutes (
            isRobot: bool, 
            routeSanta: char list, 
            routeRobot: char list)
            (direction: char list) =
                if direction.Length = 0 
                then isRobot, routeSanta, routeRobot
                else
                    match isRobot with
                    | true -> createRoutes (false, routeSanta, routeRobot @ [direction.Head]) direction.Tail
                    | false -> createRoutes (true, routeSanta @ [direction.Head], routeRobot) direction.Tail


        input.ToCharArray ()
        |> Array.toList
        |> createRoutes (false, [],[])
        |> fun (_ , santa, robot) -> 
            let santaTotal = santa |> Seq.fold goTo ((0,0), Map.ofList [((0,0), 1)]) |> snd;
            let robotTotal = robot |> Seq.fold goTo ((0,0), Map.ofList [((0,0), 1)]) |> snd;

            join santaTotal robotTotal
            |> _.Count

            
            
        