using banco_de_pruebas_de_algoritmos_de_ordenamiento.Models;

namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Services
{
    public static class DatasetGenerator
    {
        public static int[] Generate(int size, DataCondition condition, int seed = 42)
        {
            if (size < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(size));
            }

            int[] data = new int[size];

            switch (condition)
            {
                case DataCondition.Aleatorio:
                    Random random = new Random(seed);
                    int maxValue = Math.Max(size * 10, 100000);
                    for (int i = 0; i < size; i++)
                    {
                        data[i] = random.Next(0, maxValue);
                    }
                    break;

                case DataCondition.Ordenado:
                    for (int i = 0; i < size; i++)
                    {
                        data[i] = i;
                    }
                    break;

                case DataCondition.Inverso:
                    for (int i = 0; i < size; i++)
                    {
                        data[i] = size - i;
                    }
                    break;
            }

            return data;
        }

        public static Task<int[]> GenerateAsync(
            int size,
            DataCondition condition,
            int seed = 42,
            CancellationToken cancellationToken = default)
        {
            return Task.Run(() =>
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return Array.Empty<int>();
                }

                return Generate(size, condition, seed);
            });
        }

        public static int[] Clone(int[] source)
        {
            if (source == null || source.Length == 0)
            {
                return Array.Empty<int>();
            }

            int[] copy = new int[source.Length];
            Array.Copy(source, copy, source.Length);
            return copy;
        }

        public static bool IsSortedAscending(int[] data)
        {
            if (data == null || data.Length <= 1)
            {
                return true;
            }

            for (int i = 1; i < data.Length; i++)
            {
                if (data[i] < data[i - 1])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
