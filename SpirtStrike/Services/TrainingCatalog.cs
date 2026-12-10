using SpirtStrike.Models;

namespace SpirtStrike.Services;

public static class TrainingCatalog
{
    public static IReadOnlyList<TrainingMode> All { get; } =
    [
        new("reaction", "Reaction test", "Measure your response speed.", "Reaction"),
        new("visual-scan", "Visual scan", "Find a different symbol in a pattern.", "Visual"),
        new("focus", "Focus", "Practice sustained visual attention.", "Focus"),
        new("accuracy", "Accuracy", "Train precise mouse targeting.", "Aim"),
        new("peripheral", "Peripheral awareness", "Notice changes outside the center.", "Awareness")
    ];
}