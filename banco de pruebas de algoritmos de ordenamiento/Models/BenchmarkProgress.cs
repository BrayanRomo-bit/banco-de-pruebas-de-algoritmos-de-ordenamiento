namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Models
{
    public sealed class BenchmarkProgress
    {
        public int CompletedSteps { get; init; }
        public int TotalSteps { get; init; }
        public string CurrentAlgorithm { get; init; } = string.Empty;
        public int CurrentSize { get; init; }
        public DataCondition CurrentCondition { get; init; }
        public BenchmarkResult? LatestResult { get; init; }
    }
}
