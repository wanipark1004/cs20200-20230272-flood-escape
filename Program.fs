namespace CLIFloodEscape

open System

module Program =

    let rec gameLoop state map =
        Display.render state map
        match state.Status with
        | Won -> 
            printfn "Stage Clear!"
        | Drowned -> 
            printfn "Game Over: Drowned"
        | Trapped -> 
            printfn "Game Over: Trapped"
        | ObjectiveLost -> 
            printfn "Game Over: Objective Lost"
        | Playing ->
            printf "Enter move (w/a/s/d): "
            let input = Console.ReadLine()
            let dirOpt =
                match input with
                | "w" -> Some Up
                | "a" -> Some Left
                | "s" -> Some Down
                | "d" -> Some Right
                | _ -> None
            
            match dirOpt with
            | Some dir ->
                let nextState = GameLogic.move state map dir
                if nextState = state then
                    printfn "Invalid move! Try again. (Press any key)"
                    Console.ReadKey() |> ignore
                    gameLoop state map
                else
                    if nextState.WaterLevel > state.WaterLevel then
                        printfn "The water level rises!"
                        Console.ReadKey() |> ignore
                    gameLoop nextState map
            | None ->
                printfn "Invalid input! Try again. (Press any key)"
                Console.ReadKey() |> ignore
                gameLoop state map

    [<EntryPoint>]
    let main argv =
        printf "Select difficulty (0: Easy, 1: Medium, 2: Hard): "
        let input = Console.ReadLine()
        let diffOpt =
            match input with
            | "0" -> Some Easy
            | "1" -> Some Medium
            | "2" -> Some Hard
            | _ -> None
            
        match diffOpt with
        | Some diff ->
            let map = MapData.getMap diff
            let initialState = {
                PlayerPos = { Row = 0; Col = 0 }
                WaterLevel = 0
                ValidMoveCount = 0
                IsKeyAcquired = false
                Difficulty = diff
                Status = Playing
            }
            gameLoop initialState map
            0
        | None ->
            printfn "Invalid difficulty selected."
            1