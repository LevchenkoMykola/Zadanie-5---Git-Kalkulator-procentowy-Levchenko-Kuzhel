namespace WinFormsApp1
{
    internal readonly record struct CalculationResult(decimal TotalVolumeMl, decimal PureSubstanceMl);

    internal static class SolutionCalculator
    {
        public static CalculationResult Calculate(decimal capacityMl, decimal percentage, int vesselCount)
        {
            if (capacityMl <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacityMl), "Pojemność musi być większa od 0 ml.");
            }

            if (percentage is < 0 or > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(percentage), "Zawartość procentowa musi mieścić się w zakresie 0–100%.");
            }

            if (vesselCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(vesselCount), "Liczba naczyń musi być większa od 0.");
            }

            decimal totalVolumeMl = capacityMl * vesselCount;
            decimal pureSubstanceMl = totalVolumeMl * percentage / 100m;

            return new CalculationResult(totalVolumeMl, pureSubstanceMl);
        }
    }
}
