namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Models
{
    public sealed class BenchmarkResult
    {
        public string AlgorithmName { get; init; } = string.Empty;
        public int DatasetSize { get; init; }
        public DataCondition Condition { get; init; }
        public double ElapsedMilliseconds { get; init; }
        public double CpuMilliseconds { get; init; }
        public long Swaps { get; init; }
        public bool IsSorted { get; init; }
    }
}
