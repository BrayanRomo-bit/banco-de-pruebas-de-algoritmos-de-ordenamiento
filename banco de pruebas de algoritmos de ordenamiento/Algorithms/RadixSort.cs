namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms
{
    public sealed class RadixSort : ISortAlgorithm
    {
        public string Name => "Radix";
        public string Complexity => "O(n * k)";

        public void Sort(int[] data, CancellationToken cancellationToken = default)
        {
            int n = data.Length;
            if (n <= 1)
            {
                return;
            }

            int[] output = new int[n];
            int[] count = new int[256];

            for (int shift = 0; shift < 32; shift += 8)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Array.Clear(count, 0, 256);

                for (int i = 0; i < n; i++)
                {
                    uint key = (uint)data[i] ^ 0x80000000u;
                    int bucket = (int)((key >> shift) & 0xFFu);
                    count[bucket]++;
                }

                for (int i = 1; i < 256; i++)
                {
                    count[i] += count[i - 1];
                }

                for (int i = n - 1; i >= 0; i--)
                {
                    uint key = (uint)data[i] ^ 0x80000000u;
                    int bucket = (int)((key >> shift) & 0xFFu);
                    output[--count[bucket]] = data[i];
                }

                Array.Copy(output, data, n);
            }
        }
    }
}
