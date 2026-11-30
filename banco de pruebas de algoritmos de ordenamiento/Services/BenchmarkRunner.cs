using System.Diagnostics;
using banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms;
using banco_de_pruebas_de_algoritmos_de_ordenamiento.Models;

namespace banco_de_pruebas_de_algoritmos_de_ordenamiento.Services
{
    public sealed class BenchmarkRunner
    {
        public static IReadOnlyList<ISortAlgorithm> GetDefaultAlgorithms()
        {
            return new ISortAlgorithm[]
            {
                new BubbleSort(),
                new SelectionSort(),
                new InsertionSort(),
                new ShellSort(),
                new MergeSort(),
                new QuickSort(),
                new HeapSort(),
                new RadixSort()
            };
        }

        public async Task<IReadOnlyList<BenchmarkResult>> RunAsync(
            IReadOnlyList<ISortAlgorithm> algorithms,
            IReadOnlyList<int> sizes,
            IReadOnlyList<DataCondition> conditions,
            IProgress<BenchmarkProgress>? progress = null,
            CancellationToken cancellationToken = default)
        {
            List<BenchmarkResult> results = new List<BenchmarkResult>();
            int totalSteps = algorithms.Count * sizes.Count * conditions.Count;
            int completedSteps = 0;

            WarmUp(algorithms);

            foreach (int size in sizes)
            {
                foreach (DataCondition condition in conditions)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        return results;
                    }

                    int[] baseData = await DatasetGenerator.GenerateAsync(size, condition, 42, cancellationToken);
                    if (cancellationToken.IsCancellationRequested)
                    {
                        return results;
                    }

                    foreach (ISortAlgorithm algorithm in algorithms)
                    {
                        if (cancellationToken.IsCancellationRequested)
                        {
                            return results;
                        }

                        progress?.Report(new BenchmarkProgress
                        {
                            CompletedSteps = completedSteps,
                            TotalSteps = totalSteps,
                            CurrentAlgorithm = algorithm.Name,
                            CurrentSize = size,
                            CurrentCondition = condition
                        });

                        BenchmarkResult? result = await Task.Run(() =>
                        {
                            int[] workingCopy = DatasetGenerator.Clone(baseData);
                            using Process currentProcess = Process.GetCurrentProcess();
                            TimeSpan cpuStart = currentProcess.TotalProcessorTime;
                            Stopwatch stopwatch = Stopwatch.StartNew();

                            long swaps = algorithm.Sort(workingCopy, cancellationToken);

                            stopwatch.Stop();
                            if (cancellationToken.IsCancellationRequested)
                            {
                                return null;
                            }

                            TimeSpan cpuEnd = currentProcess.TotalProcessorTime;
                            bool sorted = DatasetGenerator.IsSortedAscending(workingCopy);

                            return new BenchmarkResult
                            {
                                AlgorithmName = algorithm.Name,
                                DatasetSize = size,
                                Condition = condition,
                                ElapsedMilliseconds = stopwatch.Elapsed.TotalMilliseconds,
                                CpuMilliseconds = Math.Max(0, (cpuEnd - cpuStart).TotalMilliseconds),
                                Swaps = swaps,
                                IsSorted = sorted
                            };
                        });

                        if (result == null || cancellationToken.IsCancellationRequested)
                        {
                            return results;
                        }

                        results.Add(result);
                        completedSteps++;

                        progress?.Report(new BenchmarkProgress
                        {
                            CompletedSteps = completedSteps,
                            TotalSteps = totalSteps,
                            CurrentAlgorithm = algorithm.Name,
                            CurrentSize = size,
                            CurrentCondition = condition,
                            LatestResult = result
                        });
                    }
                }
            }

            return results;
        }

        private static void WarmUp(IReadOnlyList<ISortAlgorithm> algorithms)
        {
            int[] sample = DatasetGenerator.Generate(64, DataCondition.Aleatorio, 1);
            foreach (ISortAlgorithm algorithm in algorithms)
            {
                int[] copy = DatasetGenerator.Clone(sample);
                algorithm.Sort(copy, CancellationToken.None);
            }
        }
    }
}
