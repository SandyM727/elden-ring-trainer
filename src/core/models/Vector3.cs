namespace EldenRingTrainer.Core.Models;

public readonly record struct Vector3(float X, float Y, float Z)
{
    public static Vector3 Zero => new(0f, 0f, 0f);
    public override string ToString() => $"({X:F2}, {Y:F2}, {Z:F2})";
}