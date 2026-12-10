namespace SpirtStrike.Models;

public sealed record TrainingResult(DateTime PlayedAt, string Mode, double Score, string Unit)
{
    public string DisplayScore => $"{Score:0.#} {Unit}";
}