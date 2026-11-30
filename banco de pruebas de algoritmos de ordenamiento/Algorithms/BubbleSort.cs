namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms
{
    public sealed class BubbleSort : ISortAlgorithm
    {
        public string Name => "Burbuja";
        public string Complexity => "O(n^2)";

        public long Sort(int[] data, CancellationToken cancellationToken = default)
        {
            if (data == null || data.Length <= 1)
            {
                return 0;
            }

            long swaps = 0;
            int n = data.Length;
            for (int i = 0; i < n - 1; i++)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return swaps;
                }

                bool swapped = false;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (data[j] > data[j + 1])
                    {
                        int temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                        swaps++;
                        swapped = true;
                    }
                }

                if (!swapped)
                {
                    break;
                }
            }

            return swaps;
        }
    }
}
