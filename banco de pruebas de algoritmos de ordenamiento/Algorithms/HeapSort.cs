namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms
{
    public sealed class HeapSort : ISortAlgorithm
    {
        public string Name => "Monticulos (Heap)";
        public string Complexity => "O(n log n)";

        public long Sort(int[] data, CancellationToken cancellationToken = default)
        {
            if (data == null || data.Length <= 1)
            {
                return 0;
            }

            long swaps = 0;
            int n = data.Length;

            for (int i = n / 2 - 1; i >= 0; i--)
            {
                if ((i & 4095) == 0 && cancellationToken.IsCancellationRequested)
                {
                    return swaps;
                }

                Heapify(data, n, i, ref swaps);
            }

            for (int i = n - 1; i > 0; i--)
            {
                if ((i & 4095) == 0 && cancellationToken.IsCancellationRequested)
                {
                    return swaps;
                }

                int temp = data[0];
                data[0] = data[i];
                data[i] = temp;
                swaps++;

                Heapify(data, i, 0, ref swaps);
            }

            return swaps;
        }

        private static void Heapify(int[] data, int heapSize, int root, ref long swaps)
        {
            while (true)
            {
                int largest = root;
                int left = (root << 1) + 1;
                int right = left + 1;

                if (left < heapSize && data[left] > data[largest])
                {
                    largest = left;
                }

                if (right < heapSize && data[right] > data[largest])
                {
                    largest = right;
                }

                if (largest == root)
                {
                    break;
                }

                int temp = data[root];
                data[root] = data[largest];
                data[largest] = temp;
                swaps++;
                root = largest;
            }
        }
    }
}
