namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms
{
    public sealed class QuickSort : ISortAlgorithm
    {
        public string Name => "Rapido (Quick)";
        public string Complexity => "O(n log n)";

        public void Sort(int[] data, CancellationToken cancellationToken = default)
        {
            if (data == null || data.Length <= 1)
            {
                return;
            }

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
                    return;
                }

                int pivotIndex = PartitionMedianOfThree(data, left, right);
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
        }

        private static int PartitionMedianOfThree(int[] data, int left, int right)
        {
            int mid = left + ((right - left) >> 1);

            if (data[mid] < data[left])
            {
                Swap(data, left, mid);
            }

            if (data[right] < data[left])
            {
                Swap(data, left, right);
            }

            if (data[right] < data[mid])
            {
                Swap(data, mid, right);
            }

            Swap(data, mid, right);
            int pivot = data[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (data[j] <= pivot)
                {
                    i++;
                    Swap(data, i, j);
                }
            }

            Swap(data, i + 1, right);
            return i + 1;
        }

        private static void Swap(int[] data, int a, int b)
        {
            if (a != b)
            {
                int temp = data[a];
                data[a] = data[b];
                data[b] = temp;
            }
        }
    }
}
