namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms
{
    public sealed class SelectionSort : ISortAlgorithm
    {
        public string Name => "Seleccion";
        public string Complexity => "O(n^2)";

        public void Sort(int[] data, CancellationToken cancellationToken = default)
        {
            if (data == null || data.Length <= 1)
            {
                return;
            }

            int n = data.Length;
            for (int i = 0; i < n - 1; i++)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return;
                }

                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (data[j] < data[minIndex])
                    {
                        minIndex = j;
                    }
                }

                if (minIndex != i)
                {
                    int temp = data[i];
                    data[i] = data[minIndex];
                    data[minIndex] = temp;
                }
            }
        }
    }
}
