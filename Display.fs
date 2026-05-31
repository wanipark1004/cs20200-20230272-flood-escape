namespace CLIFloodEscape

open System

module Display =

    let render state (map: int[,]) =
        Console.Clear()
        
        let pElev = map.[state.PlayerPos.Row, state.PlayerPos.Col]
        let eElev = map.[MapData.exitPos.Row, MapData.exitPos.Col]
        
        match MapData.getKeyPos state.Difficulty with
        | Some kPos ->
            let kElev = map.[kPos.Row, kPos.Col]
            if state.IsKeyAcquired then
                printfn "[Current P Elevation: %d] [Current Water Level: %d] [Elevation of E: %d] [Key: Acquired!]" pElev state.WaterLevel eElev
            else
                printfn "[Current P Elevation: %d] [Current Water Level: %d] [Elevation of E: %d] [Elevation of K: %d]" pElev state.WaterLevel eElev kElev
        | None ->
            printfn "[Current P Elevation: %d] [Current Water Level: %d] [Elevation of E: %d]" pElev state.WaterLevel eElev
        
        printfn ""

        for r in 0 .. 7 do
            for c in 0 .. 7 do
                let pos = { Row = r; Col = c }
                let elev = map.[r, c]
                
                if pos = state.PlayerPos then
                    printf "P "
                elif elev <= state.WaterLevel then
                    printf "~ "
                elif pos = MapData.exitPos then
                    printf "E "
                elif Some pos = MapData.getKeyPos state.Difficulty && not state.IsKeyAcquired then
                    printf "K "
                else
                    printf "%d " elev
            printfn ""
        printfn ""