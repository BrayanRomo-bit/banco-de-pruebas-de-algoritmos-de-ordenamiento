namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms
{
    public sealed class InsertionSort : ISortAlgorithm
    {
        public string Name => "Insercion";
        public string Complexity => "O(n^2)";

        public long Sort(int[] data, CancellationToken cancellationToken = default)
        {
            if (data == null || data.Length <= 1)
            {
                return 0;
            }

            long swaps = 0;
            int n = data.Length;
            for (int i = 1; i < n; i++)
            {
                if ((i & 1023) == 0 && cancellationToken.IsCancellationRequested)
                {
                    return swaps;
                }

                int key = data[i];
                int j = i - 1;
                while (j >= 0 && data[j] > key)
                {
                    data[j + 1] = data[j];
                    j--;
                    swaps++;
                }

                data[j + 1] = key;
            }

            return swaps;
        }
    }
}
