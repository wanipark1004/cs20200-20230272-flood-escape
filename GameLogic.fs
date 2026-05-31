namespace CLIFloodEscape

module GameLogic =

    let getNextPosition pos dir =
        match dir with
        | Up -> { Row = pos.Row - 1; Col = pos.Col }
        | Down -> { Row = pos.Row + 1; Col = pos.Col }
        | Left -> { Row = pos.Row; Col = pos.Col - 1 }
        | Right -> { Row = pos.Row; Col = pos.Col + 1 }

    let isValidBounds pos =
        pos.Row >= 0 && pos.Row < 8 && pos.Col >= 0 && pos.Col < 8

    let isFlooded pos waterLevel (map: int[,]) =
        map.[pos.Row, pos.Col] <= waterLevel

    let isCliff currentPos targetPos (map: int[,]) =
        let currentElevation = map.[currentPos.Row, currentPos.Col]
        let targetElevation = map.[targetPos.Row, targetPos.Col]
        abs (currentElevation - targetElevation) >= 2

    let isValidMove state (map: int[,]) dir =
        let nextPos = getNextPosition state.PlayerPos dir
        if not (isValidBounds nextPos) then false
        elif isFlooded nextPos state.WaterLevel map then false
        elif isCliff state.PlayerPos nextPos map then false
        else
            match state.Difficulty with
            | Hard ->
                if nextPos = MapData.exitPos && not state.IsKeyAcquired then false
                else true
            | _ -> true

    let hasValidMoves state (map: int[,]) =
        [Up; Down; Left; Right]
        |> List.exists (fun dir ->
            let nextPos = getNextPosition state.PlayerPos dir
            isValidBounds nextPos &&
            not (isFlooded nextPos state.WaterLevel map) &&
            not (isCliff state.PlayerPos nextPos map)
        )

    let checkGameStatus state (map: int[,]) =
        let currentElevation = map.[state.PlayerPos.Row, state.PlayerPos.Col]
        if state.PlayerPos = MapData.exitPos && (state.Difficulty <> Hard || state.IsKeyAcquired) then
            Won
        elif state.WaterLevel >= currentElevation then
            Drowned
        elif isFlooded MapData.exitPos state.WaterLevel map then
            ObjectiveLost
        else
            match MapData.getKeyPos state.Difficulty with
            | Some kPos when not state.IsKeyAcquired && isFlooded kPos state.WaterLevel map ->
                ObjectiveLost
            | _ ->
                if not (hasValidMoves state map) then Trapped
                else Playing

    let move state (map: int[,]) dir =
        if not (isValidMove state map dir) then
            state
        else
            let nextPos = getNextPosition state.PlayerPos dir
            let nextMoveCount = state.ValidMoveCount + 1
            let nextWaterLevel =
                if nextMoveCount % 4 = 0 then state.WaterLevel + 1
                else state.WaterLevel

            let nextKeyAcquired =
                match MapData.getKeyPos state.Difficulty with
                | Some kPos -> state.IsKeyAcquired || (nextPos = kPos)
                | None -> state.IsKeyAcquired

            let tempState = {
                state with
                    PlayerPos = nextPos
                    ValidMoveCount = nextMoveCount
                    WaterLevel = nextWaterLevel
                    IsKeyAcquired = nextKeyAcquired
            }

            let finalStatus = checkGameStatus tempState map
            { tempState with Status = finalStatus }