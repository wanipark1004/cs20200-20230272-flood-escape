namespace CLIFloodEscape

module MapData =

    let exitPos = { Row = 7; Col = 7 }

    let easyMap = array2D [
        [ 1; 1; 1; 1; 1; 1; 1; 1 ]
        [ 1; 1; 1; 1; 1; 1; 1; 1 ]
        [ 1; 1; 2; 2; 2; 1; 1; 1 ]
        [ 1; 1; 2; 2; 3; 2; 2; 1 ]
        [ 1; 1; 1; 2; 3; 3; 3; 2 ]
        [ 1; 1; 1; 2; 3; 3; 3; 3 ]
        [ 1; 1; 1; 2; 3; 3; 4; 4 ]
        [ 1; 1; 1; 1; 2; 3; 3; 4 ]
    ]

    let mediumMap = array2D [
        [ 1; 1; 3; 4; 4; 4; 1; 8 ]
        [ 3; 1; 2; 6; 5; 3; 3; 6 ]
        [ 2; 1; 4; 3; 4; 4; 6; 8 ]
        [ 2; 4; 4; 7; 7; 3; 3; 4 ]
        [ 2; 3; 5; 8; 7; 7; 4; 3 ]
        [ 4; 5; 4; 9; 7; 2; 8; 8 ]
        [ 4; 7; 7; 9; 7; 7; 7; 1 ]
        [ 5; 6; 8; 8; 1; 8; 8; 8 ]
    ]

    let hardMap = array2D [
        [ 1; 3; 4; 5; 7; 6; 7; 4 ]
        [ 1; 3; 5; 7; 6; 5; 8; 8 ]
        [ 1; 2; 4; 5; 6; 8; 3; 7 ]
        [ 1; 4; 3; 2; 8; 7; 8; 9 ]
        [ 4; 3; 1; 4; 7; 7; 9; 8 ]
        [ 4; 7; 8; 6; 6; 1; 8; 7 ]
        [ 5; 6; 8; 6; 3; 7; 8; 1 ]
        [ 4; 5; 7; 6; 7; 7; 8; 9 ]
    ]

    let getMap difficulty =
        match difficulty with
        | Easy -> easyMap
        | Medium -> mediumMap
        | Hard -> hardMap

    let getKeyPos difficulty =
        match difficulty with
        | Hard -> Some { Row = 5; Col = 4 }
        | _ -> None