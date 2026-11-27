namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms
{
    public sealed class HeapSort : ISortAlgorithm
    {
        public string Name => "Monticulos (Heap)";
        public string Complexity => "O(n log n)";

        public void Sort(int[] data, CancellationToken cancellationToken = default)
        {
            if (data == null || data.Length <= 1)
            {
                return;
            }

            int n = data.Length;

            for (int i = n / 2 - 1; i >= 0; i--)
            {
                if ((i & 4095) == 0 && cancellationToken.IsCancellationRequested)
                {
                    return;
                }

                Heapify(data, n, i);
            }

            for (int i = n - 1; i > 0; i--)
            {
                if ((i & 4095) == 0 && cancellationToken.IsCancellationRequested)
                {
                    return;
                }

                int temp = data[0];
                data[0] = data[i];
                data[i] = temp;

                Heapify(data, i, 0);
            }
        }

        private static void Heapify(int[] data, int heapSize, int root)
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
                root = largest;
            }
        }
    }
}
