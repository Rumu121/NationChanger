namespace NationChanger.Models;

public sealed class PlayerEntry
{
    public required int PlayerId { get; init; }
    public required string PlayerType { get; init; }
    public required string TribeType { get; set; }
    public required string ColorType { get; init; }
    public required int SourceLineIndex { get; init; }
}
