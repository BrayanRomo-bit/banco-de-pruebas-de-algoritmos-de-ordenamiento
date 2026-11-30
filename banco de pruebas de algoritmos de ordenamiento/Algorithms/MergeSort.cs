namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms
{
    public sealed class MergeSort : ISortAlgorithm
    {
        public string Name => "Mezcla (Merge)";
        public string Complexity => "O(n log n)";

        public long Sort(int[] data, CancellationToken cancellationToken = default)
        {
            if (data == null || data.Length <= 1)
            {
                return 0;
            }

            int[] buffer = new int[data.Length];
            SortRange(data, buffer, 0, data.Length - 1, cancellationToken);
            return 0;
        }

        private static void SortRange(int[] data, int[] buffer, int left, int right, CancellationToken cancellationToken)
        {
            if (left >= right)
            {
                return;
            }

            if (right - left > 4096 && cancellationToken.IsCancellationRequested)
            {
                return;
            }

            int mid = left + ((right - left) >> 1);
            SortRange(data, buffer, left, mid, cancellationToken);
            SortRange(data, buffer, mid + 1, right, cancellationToken);
            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            Merge(data, buffer, left, mid, right);
        }

        private static void Merge(int[] data, int[] buffer, int left, int mid, int right)
        {
            if (data[mid] <= data[mid + 1])
            {
                return;
            }

            Array.Copy(data, left, buffer, left, right - left + 1);

            int i = left;
            int j = mid + 1;
            int k = left;

            while (i <= mid && j <= right)
            {
                if (buffer[i] <= buffer[j])
                {
                    data[k++] = buffer[i++];
                }
                else
                {
                    data[k++] = buffer[j++];
                }
            }

            while (i <= mid)
            {
                data[k++] = buffer[i++];
            }
        }
    }
}
