namespace CLIFloodEscape

type Position = { Row: int; Col: int }

type Difficulty = Easy | Medium | Hard

type MoveDirection = Up | Down | Left | Right

type GameStatus =
    | Playing
    | Won
    | Drowned
    | Trapped
    | ObjectiveLost

type GameState = {
    PlayerPos: Position
    WaterLevel: int
    ValidMoveCount: int
    IsKeyAcquired: bool
    Difficulty: Difficulty
    Status: GameStatus
}