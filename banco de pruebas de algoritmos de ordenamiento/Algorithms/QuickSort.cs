namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms
{
    public sealed class QuickSort : ISortAlgorithm
    {
        public string Name => "Rapido (Quick)";
        public string Complexity => "O(n log n)";

        public long Sort(int[] data, CancellationToken cancellationToken = default)
        {
            if (data == null || data.Length <= 1)
            {
                return 0;
            }

            long swaps = 0;
            Stack<(int Left, int Right)> stack = new Stack<(int Left, int Right)>();
            stack.Push((0, data.Length - 1));

            while (stack.Count > 0)
            {
                (int left, int right) = stack.Pop();
                if (left >= right)
                {
                    continue;
                }

                if (right - left > 4096 && cancellationToken.IsCancellationRequested)
                {
                    return swaps;
                }

                int pivotIndex = PartitionMedianOfThree(data, left, right, ref swaps);
                int leftSize = pivotIndex - left;
                int rightSize = right - pivotIndex;

                if (leftSize > rightSize)
                {
                    if (left < pivotIndex - 1)
                    {
                        stack.Push((left, pivotIndex - 1));
                    }

                    if (pivotIndex + 1 < right)
                    {
                        stack.Push((pivotIndex + 1, right));
                    }
                }
                else
                {
                    if (pivotIndex + 1 < right)
                    {
                        stack.Push((pivotIndex + 1, right));
                    }

                    if (left < pivotIndex - 1)
                    {
                        stack.Push((left, pivotIndex - 1));
                    }
                }
            }

            return swaps;
        }

        private static int PartitionMedianOfThree(int[] data, int left, int right, ref long swaps)
        {
            int mid = left + ((right - left) >> 1);

            if (data[mid] < data[left])
            {
                Swap(data, left, mid, ref swaps);
            }

            if (data[right] < data[left])
            {
                Swap(data, left, right, ref swaps);
            }

            if (data[right] < data[mid])
            {
                Swap(data, mid, right, ref swaps);
            }

            Swap(data, mid, right, ref swaps);
            int pivot = data[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (data[j] <= pivot)
                {
                    i++;
                    Swap(data, i, j, ref swaps);
                }
            }

            Swap(data, i + 1, right, ref swaps);
            return i + 1;
        }

        private static void Swap(int[] data, int a, int b, ref long swaps)
        {
            if (a != b)
            {
                int temp = data[a];
                data[a] = data[b];
                data[b] = temp;
                swaps++;
            }
        }
    }
}
