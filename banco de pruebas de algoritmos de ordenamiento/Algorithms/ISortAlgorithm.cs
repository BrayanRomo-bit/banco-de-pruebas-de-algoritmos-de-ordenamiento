namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms
{
    public interface ISortAlgorithm
    {
        string Name { get; }
        string Complexity { get; }
        void Sort(int[] data, CancellationToken cancellationToken = default);

        Task SortAsync(int[] data, CancellationToken cancellationToken = default)
        {
            return Task.Run(() => Sort(data, cancellationToken), cancellationToken);
        }
    }
}
