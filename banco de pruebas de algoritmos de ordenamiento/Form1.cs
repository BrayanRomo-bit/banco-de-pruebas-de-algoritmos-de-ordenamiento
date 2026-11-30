using System.Drawing.Drawing2D;
using System.Drawing.Text;
using banco_de_pruebas_de_algoritmos_de_ordenamiento.Algorithms;
using banco_de_pruebas_de_algoritmos_de_ordenamiento.Models;
using banco_de_pruebas_de_algoritmos_de_ordenamiento.Services;

namespace banco_de_pruebas_de_algoritmos_de_ordenamiento
{
    public partial class Form1 : Form
    {
        private readonly BenchmarkRunner _runner = new BenchmarkRunner();
        private readonly List<BenchmarkResult> _results = new List<BenchmarkResult>();
        private CancellationTokenSource? _cancellationTokenSource;

        public Form1()
        {
            InitializeComponent();
            InitializeSelections();
        }

        private void InitializeSelections()
        {
            cmbTamano.SelectedIndex = 0;
            cmbCondicion.SelectedIndex = 0;
            cmbFiltroTamanoGrafica.SelectedIndex = 0;
            cmbFiltroCondicionGrafica.SelectedIndex = 0;
        }

        private async void btnEjecutar_Click(object? sender, EventArgs e)
        {
            if (_cancellationTokenSource != null)
            {
                return;
            }

            IReadOnlyList<int> sizes = GetSelectedSizes();
            IReadOnlyList<DataCondition> conditions = GetSelectedConditions();
            IReadOnlyList<ISortAlgorithm> algorithms = BenchmarkRunner.GetDefaultAlgorithms();

            _results.Clear();
            dgvResultados.Rows.Clear();
            SyncChartFilters(sizes[0], conditions[0]);
            pnlGrafica.Invalidate();

            SetRunningState(true);
            progressBar.Value = 0;
            progressBar.Maximum = algorithms.Count * sizes.Count * conditions.Count;

            _cancellationTokenSource = new CancellationTokenSource();

            Progress<BenchmarkProgress> progress = new Progress<BenchmarkProgress>(update =>
            {
                if (IsDisposed || Disposing)
                {
                    return;
                }

                if (update.LatestResult != null)
                {
                    AddResultRow(update.LatestResult);
                    _results.Add(update.LatestResult);
                    progressBar.Value = Math.Min(update.CompletedSteps, progressBar.Maximum);
                    pnlGrafica.Invalidate();
                }

                if (update.CompletedSteps < update.TotalSteps && !(_cancellationTokenSource?.IsCancellationRequested ?? false))
                {
                    lblEstado.Text = $"Ejecutando {update.CurrentAlgorithm} | {update.CurrentSize:N0} registros | {update.CurrentCondition}";
                }
            });

            try
            {
                await _runner.RunAsync(algorithms, sizes, conditions, progress, _cancellationTokenSource.Token);
                if (!IsDisposed && !Disposing)
                {
                    lblEstado.Text = _cancellationTokenSource.IsCancellationRequested
                        ? $"Ejecucion cancelada. {_results.Count} resultados conservados."
                        : $"Pruebas completadas: {_results.Count} ejecuciones registradas.";
                }
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblEstado.Text = $"Ejecucion cancelada. {_results.Count} resultados conservados.";
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblEstado.Text = $"Error durante la ejecucion: {ex.Message}";
                }
            }
            finally
            {
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                if (!IsDisposed && !Disposing)
                {
                    SetRunningState(false);
                }
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
            {
                _cancellationTokenSource.Cancel();
            }
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
            {
                btnCancelar.Enabled = false;
                lblEstado.Text = "Cancelando ejecucion...";
                _cancellationTokenSource.Cancel();
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            _results.Clear();
            dgvResultados.Rows.Clear();
            progressBar.Value = 0;
            lblEstado.Text = "Resultados limpiados.";
            pnlGrafica.Invalidate();
        }

        private void FiltroGrafica_SelectedIndexChanged(object? sender, EventArgs e)
        {
            pnlGrafica.Invalidate();
        }

        private void tabContenido_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabContenido.SelectedTab == tabGrafica)
            {
                EnsureValidChartFilter();
                pnlGrafica.Invalidate();
            }
        }

        private void SyncChartFilters(int size, DataCondition condition)
        {
            string sizeText = size.ToString();
            if (cmbFiltroTamanoGrafica.Items.Contains(sizeText))
            {
                cmbFiltroTamanoGrafica.SelectedItem = sizeText;
            }

            string conditionText = condition.ToString();
            if (cmbFiltroCondicionGrafica.Items.Contains(conditionText))
            {
                cmbFiltroCondicionGrafica.SelectedItem = conditionText;
            }
        }

        private void EnsureValidChartFilter()
        {
            if (_results.Count == 0)
            {
                return;
            }

            if (!int.TryParse(cmbFiltroTamanoGrafica.SelectedItem?.ToString(), out int targetSize) ||
                !Enum.TryParse(cmbFiltroCondicionGrafica.SelectedItem?.ToString(), out DataCondition targetCondition) ||
                !_results.Any(r => r.DatasetSize == targetSize && r.Condition == targetCondition))
            {
                BenchmarkResult first = _results[0];
                SyncChartFilters(first.DatasetSize, first.Condition);
            }
        }

        private void pnlGrafica_Resize(object? sender, EventArgs e)
        {
            pnlGrafica.Invalidate();
        }

        private void pnlGrafica_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);

            if (!int.TryParse(cmbFiltroTamanoGrafica.SelectedItem?.ToString(), out int targetSize))
            {
                targetSize = 10000;
            }

            if (!Enum.TryParse(cmbFiltroCondicionGrafica.SelectedItem?.ToString(), out DataCondition targetCondition))
            {
                targetCondition = DataCondition.Aleatorio;
            }

            List<BenchmarkResult> filtered = _results
                .Where(r => r.DatasetSize == targetSize && r.Condition == targetCondition)
                .ToList();

            if (filtered.Count == 0)
            {
                using SolidBrush emptyBrush = new SolidBrush(Color.FromArgb(108, 117, 125));
                using StringFormat centerFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString(
                    $"Sin datos para {targetSize:N0} registros ({targetCondition}). Ejecute las pruebas para visualizar.",
                    Font,
                    emptyBrush,
                    pnlGrafica.ClientRectangle,
                    centerFormat);
                return;
            }

            int width = pnlGrafica.ClientSize.Width;
            int height = pnlGrafica.ClientSize.Height;
            if (width < 120 || height < 80)
            {
                return;
            }

            int leftMargin = Math.Min(170, Math.Max(110, width / 5));
            int rightMargin = 95;
            int topMargin = 42;
            int bottomMargin = 24;
            int chartWidth = Math.Max(60, width - leftMargin - rightMargin);
            int chartHeight = Math.Max(60, height - topMargin - bottomMargin);

            using SolidBrush titleBrush = new SolidBrush(Color.FromArgb(33, 37, 41));
            using Font titleFont = new Font(Font.FontFamily, 10.5F, FontStyle.Bold);
            g.DrawString(
                $"Tiempo de ejecucion (ms) - {targetSize:N0} registros - {targetCondition}",
                titleFont,
                titleBrush,
                12,
                10);

            double maxMs = filtered.Max(r => r.ElapsedMilliseconds);
            if (maxMs <= 0)
            {
                maxMs = 1;
            }

            int count = filtered.Count;
            float rowHeight = (float)chartHeight / count;
            float barHeight = Math.Min(26F, Math.Max(10F, rowHeight * 0.56F));

            using Pen gridPen = new Pen(Color.FromArgb(233, 236, 239), 1F);
            using SolidBrush barBrush = new SolidBrush(Color.FromArgb(37, 99, 235));
            using SolidBrush labelBrush = new SolidBrush(Color.FromArgb(52, 58, 64));
            using SolidBrush valueBrush = new SolidBrush(Color.FromArgb(73, 80, 87));
            using StringFormat rightAlign = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center
            };
            using StringFormat leftAlign = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center
            };

            for (int tick = 0; tick <= 4; tick++)
            {
                float x = leftMargin + (chartWidth * tick / 4F);
                g.DrawLine(gridPen, x, topMargin, x, topMargin + chartHeight);
            }

            for (int i = 0; i < count; i++)
            {
                BenchmarkResult item = filtered[i];
                float rowTop = topMargin + i * rowHeight;
                float centerY = rowTop + rowHeight / 2F;
                float barY = centerY - barHeight / 2F;
                float barWidth = (float)(item.ElapsedMilliseconds / maxMs * chartWidth);
                if (barWidth < 2F && item.ElapsedMilliseconds > 0)
                {
                    barWidth = 2F;
                }

                RectangleF labelRect = new RectangleF(8, rowTop, leftMargin - 16, rowHeight);
                g.DrawString(item.AlgorithmName, Font, labelBrush, labelRect, rightAlign);

                RectangleF barRect = new RectangleF(leftMargin, barY, barWidth, barHeight);
                g.FillRectangle(barBrush, barRect);

                RectangleF valueRect = new RectangleF(leftMargin + barWidth + 8, rowTop, rightMargin - 12, rowHeight);
                g.DrawString($"{item.ElapsedMilliseconds:N2} ms", Font, valueBrush, valueRect, leftAlign);
            }
        }

        private void AddResultRow(BenchmarkResult result)
        {
            dgvResultados.Rows.Add(
                result.AlgorithmName,
                result.DatasetSize.ToString("N0"),
                result.Condition.ToString(),
                result.ElapsedMilliseconds.ToString("N3"),
                result.CpuMilliseconds.ToString("N3"),
                result.Swaps.ToString("N0"),
                result.IsSorted ? "Correcto" : "Error");
        }

        private void SetRunningState(bool isRunning)
        {
            btnEjecutar.Enabled = !isRunning;
            btnCancelar.Enabled = isRunning;
            btnLimpiar.Enabled = !isRunning;
            cmbTamano.Enabled = !isRunning;
            cmbCondicion.Enabled = !isRunning;
        }

        private IReadOnlyList<int> GetSelectedSizes()
        {
            string? selected = cmbTamano.SelectedItem?.ToString();
            return selected switch
            {
                "10000" => new[] { 10000 },
                "50000" => new[] { 50000 },
                "100000" => new[] { 100000 },
                _ => new[] { 10000, 50000, 100000 }
            };
        }

        private IReadOnlyList<DataCondition> GetSelectedConditions()
        {
            string? selected = cmbCondicion.SelectedItem?.ToString();
            return selected switch
            {
                "Aleatorio" => new[] { DataCondition.Aleatorio },
                "Ordenado" => new[] { DataCondition.Ordenado },
                "Inverso" => new[] { DataCondition.Inverso },
                _ => new[] { DataCondition.Aleatorio, DataCondition.Ordenado, DataCondition.Inverso }
            };
        }
    }
}
