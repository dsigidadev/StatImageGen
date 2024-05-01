namespace StatImageGen.Api.Core.Domain;

public class PercentageLevelCalculator
{
    public static int Calculate(int min, int max, int amount)
        => Convert.ToInt32((double)(amount - min) / (max - min) * 100);
}