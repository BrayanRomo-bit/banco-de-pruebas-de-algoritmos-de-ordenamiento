namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms
{
    public sealed class ShellSort : ISortAlgorithm
    {
        public string Name => "Shell";
        public string Complexity => "O(n log^2 n)";

        public long Sort(int[] data, CancellationToken cancellationToken = default)
        {
            if (data == null || data.Length <= 1)
            {
                return 0;
            }

            long swaps = 0;
            int n = data.Length;
            int gap = 1;
            while (gap < n / 3)
            {
                gap = gap * 3 + 1;
            }

            while (gap >= 1)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return swaps;
                }

                for (int i = gap; i < n; i++)
                {
                    int temp = data[i];
                    int j = i;
                    while (j >= gap && data[j - gap] > temp)
                    {
                        data[j] = data[j - gap];
                        j -= gap;
                        swaps++;
                    }

                    data[j] = temp;
                }

                gap /= 3;
            }

            return swaps;
        }
    }
}
