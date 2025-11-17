

// ===== Form1.cs (logic + UI created in designer section below) =====
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;


namespace Lb_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            InitGrid();
            PopulateSampleData();
        }

        private void InitGrid()
        {
            dataGridViewValues.Columns.Clear();
            dataGridViewValues.Columns.Add("Index", "№");
            dataGridViewValues.Columns.Add("Value", "F(x)");
            dataGridViewValues.Columns[0].Width = 40;
            dataGridViewValues.Columns[0].ReadOnly = true;
            dataGridViewValues.Columns[1].Width = 80;
        }

        private void PopulateSampleData()
        {
            double[] sample = { 10, 15, 13, 19, 14, 18, 17, 11 };
            dataGridViewValues.Rows.Clear();
            for (int i = 0; i < sample.Length; i++)
                dataGridViewValues.Rows.Add(i + 1, sample[i]);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            // no file loading in this sample, user can edit grid
            MessageBox.Show("Введіть дані в таблицю або натисніть 'Завантажити приклад'.", "Інфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dataGridViewValues.Rows.Clear();
        }

        private List<double> ReadValuesFromGrid()
        {
            var list = new List<double>();
            foreach (DataGridViewRow r in dataGridViewValues.Rows)
            {
                if (r.IsNewRow) continue;
                if (double.TryParse(Convert.ToString(r.Cells[1].Value), out double v)) list.Add(v);
            }
            return list;
        }

        private double[] modelCoeffs;


        private void btnCompare_Click(object sender, EventArgs e)
        {
            try
            {
                if (modelCoeffs == null)
                {
                    MessageBox.Show("Спочатку знайдіть модель!", "Помилка");
                    return;
                }

                var vals = ReadValuesFromGrid();
                if (vals.Count < 3)
                {
                    MessageBox.Show("Недостатньо даних для порівняння! Потрібно мінімум 3 значення.", "Помилка");
                    return;
                }

                // Налаштування таблиці порівняння
                dataGridViewComparison.Columns.Clear();
                dataGridViewComparison.Columns.Add("Index", "N п/п");
                dataGridViewComparison.Columns.Add("Actual", "Дійсне Fₙ₊₁");
                dataGridViewComparison.Columns.Add("Predicted", "Прогнозоване ŷ");
                dataGridViewComparison.Columns.Add("Error", "Помилка |Fₙ₊₁ - ŷ|");
                dataGridViewComparison.Columns.Add("Formula", "Формула прогнозу");
                dataGridViewComparison.Rows.Clear();

                double totalError = 0;
                int comparisonCount = 0;

                // Прогнозуємо та порівнюємо ПОЧИНАЮЧИ З 3-ГО ЕЛЕМЕНТА (індекс 2)
                for (int i = 2; i < vals.Count; i++)
                {
                    // Fₙ₋₁ = значення два кроки назад (індекс i-2)
                    // Fₙ = значення один крок назад (індекс i-1)  
                    // Fₙ₊₁ = фактичне значення (індекс i) - те, що прогнозуємо
                    double Fnm1 = vals[i - 2];   // F_{n-1} (два кроки назад)
                    double Fn = vals[i - 1];     // F_n (один крок назад)
                    double actual = vals[i];     // Фактичне значення F_{n+1}

                    // МАТЕМАТИЧНО ВІРНА ФОРМУЛА ПРОГНОЗУ:
                    // ŷ = a₀ + a₁·Fₙ + a₂·Fₙ₋₁ + a₃·Fₙ·Fₙ₋₁
                    double predicted = modelCoeffs[0] +
                                     modelCoeffs[1] * Fn +
                                     modelCoeffs[2] * Fnm1 +
                                     modelCoeffs[3] * Fn * Fnm1;

                    double error = actual - predicted;
                    double absError = Math.Abs(error);

                    // Додаємо рядок до таблиці порівняння
                    int rowIndex = dataGridViewComparison.Rows.Add();
                    dataGridViewComparison.Rows[rowIndex].Cells["Index"].Value = i + 1;  // Нумерація з 1 для користувача
                    dataGridViewComparison.Rows[rowIndex].Cells["Actual"].Value = actual.ToString("F6");
                    dataGridViewComparison.Rows[rowIndex].Cells["Predicted"].Value = predicted.ToString("F6");
                    dataGridViewComparison.Rows[rowIndex].Cells["Error"].Value = absError.ToString("F6");

                    // Показуємо формулу для зручності перевірки
                    dataGridViewComparison.Rows[rowIndex].Cells["Formula"].Value =
                        $"ŷ = {modelCoeffs[0]:F2} + {modelCoeffs[1]:F2}×{Fn:F1} + {modelCoeffs[2]:F2}×{Fnm1:F1} + {modelCoeffs[3]:F2}×{Fn:F1}×{Fnm1:F1}";

                    // Зафарбовуємо помилки
                    if (absError > 2.0)
                        dataGridViewComparison.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightPink;
                    else if (absError > 1.0)
                        dataGridViewComparison.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                    else
                        dataGridViewComparison.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightGreen;

                    totalError += absError;
                    comparisonCount++;
                }

                // Обчислюємо середню помилку
                double meanError = comparisonCount > 0 ? totalError / comparisonCount : 0;

                // Додаємо підсумковий рядок
                int summaryRow = dataGridViewComparison.Rows.Add();
                dataGridViewComparison.Rows[summaryRow].Cells["Index"].Value = "Σ";
                dataGridViewComparison.Rows[summaryRow].Cells["Actual"].Value = "Підсумок:";
                dataGridViewComparison.Rows[summaryRow].Cells["Predicted"].Value = $"Порівняно: {comparisonCount}";
                dataGridViewComparison.Rows[summaryRow].Cells["Error"].Value = $"Середня помилка: {meanError:F4}";
                dataGridViewComparison.Rows[summaryRow].Cells["Formula"].Value = $"Загальна помилка: {totalError:F4}";
                dataGridViewComparison.Rows[summaryRow].DefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
                dataGridViewComparison.Rows[summaryRow].DefaultCellStyle.BackColor = Color.LightBlue;

                MessageBox.Show($"Порівняно {comparisonCount} значень!\nПерші 2 значення використані як база для прогнозування.\nСередня помилка: {meanError:F4}", "Результати порівняння");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка порівняння: " + ex.Message, "Помилка");
            }
        }


        private void btnFindModel_Click(object sender, EventArgs e)
        {
            try
            {
                var vals = ReadValuesFromGrid();
                if (vals.Count < 3) { MessageBox.Show("Потрібно щонайменше 3 значення для навчання.", "Помилка"); return; }

                // Build design matrix for model: a0 + a1*F_n + a2*F_{n-1} + a3*F_n*F_{n-1}
                int m = vals.Count - 2; // number of equations
                int p = 4; // coeffs
                double[,] X = new double[m, p];
                double[] Y = new double[m];
                for (int i = 0; i < m; i++)
                {
                    double F0 = vals[i + 2]; // target Fn+1
                    double Fn = vals[i + 1];
                    double Fnm1 = vals[i];
                    Y[i] = F0;
                    X[i, 0] = 1.0;
                    X[i, 1] = Fn;
                    X[i, 2] = Fnm1;
                    X[i, 3] = Fn * Fnm1;
                }

                // normal equations: (X^T X) a = X^T Y
                double[,] XtX = new double[p, p];
                double[] XtY = new double[p];
                for (int i = 0; i < p; i++)
                    for (int j = 0; j < p; j++)
                    {
                        double sum = 0;
                        for (int k = 0; k < m; k++) sum += X[k, i] * X[k, j];
                        XtX[i, j] = sum;
                    }
                for (int i = 0; i < p; i++)
                {
                    double sum = 0;
                    for (int k = 0; k < m; k++) sum += X[k, i] * Y[k];
                    XtY[i] = sum;
                }

                var a = LinearSolver.Solve(XtX, XtY);
                modelCoeffs = a;

                // show coefficients
                listBoxCoeffs.Items.Clear();
                for (int i = 0; i < a.Length; i++) listBoxCoeffs.Items.Add($"a[{i}] = {a[i]:G8}");

                MessageBox.Show("Модель знайдено.", "Готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при знаходженні моделі: " + ex.Message, "Помилка");
            }
        }

        private void btnForecast_Click(object sender, EventArgs e)
        {
            try
            {
                var vals = ReadValuesFromGrid();
                if (modelCoeffs == null) { MessageBox.Show("Спочатку знайдіть модель.", "Помилка"); return; }
                int forecastCount = (int)numericUpDownForecast.Value;
                var all = new List<double>(vals);
                var predicted = new List<double>();
                for (int step = 0; step < forecastCount; step++)
                {
                    int n = all.Count;
                    double Fn = all[n - 1];
                    double Fnm1 = all[n - 2];
                    double y = modelCoeffs[0] + modelCoeffs[1] * Fn + modelCoeffs[2] * Fnm1 + modelCoeffs[3] * Fn * Fnm1;
                    predicted.Add(y);
                    all.Add(y);
                }

                // display predicted in grid (append rows with predicted values marked)
                int baseCount = dataGridViewValues.Rows.Count;
                for (int i = 0; i < predicted.Count; i++)
                {
                    dataGridViewValues.Rows.Add(dataGridViewValues.Rows.Count + 1, predicted[i]);
                    dataGridViewValues.Rows[dataGridViewValues.Rows.Count - 1].DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
                }

                // calculate RMSE on training set (leave-one-out style optional). We'll compute RMSE for the points used in equations
                var valsDouble = vals.ToArray();
                int m = valsDouble.Length - 2;
                double sse = 0;
                for (int i = 0; i < m; i++)
                {
                    double Fn = valsDouble[i + 1];
                    double Fnm1 = valsDouble[i];
                    double yhat = modelCoeffs[0] + modelCoeffs[1] * Fn + modelCoeffs[2] * Fnm1 + modelCoeffs[3] * Fn * Fnm1;
                    double yt = valsDouble[i + 2];
                    sse += (yt - yhat) * (yt - yhat);
                }
                double rmse = Math.Sqrt(sse / m);
                labelRMSE.Text = $"RMSE (на навч.ділянках) = {rmse:G6}";

                // store predicted for plotting
                lastPredicted = predicted;
                MessageBox.Show("Прогноз виконано.", "Готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка прогнозу: " + ex.Message, "Помилка");
            }
        }

        private List<double> lastPredicted = null;

        private void btnPlot_Click(object sender, EventArgs e)
        {
            var vals = ReadValuesFromGrid();
            chart.Series.Clear();
            var sReal = new Series("Дійсні") { ChartType = SeriesChartType.Line, BorderWidth = 2 };
            var sPred = new Series("Прогноз") { ChartType = SeriesChartType.Line, BorderWidth = 2, BorderDashStyle = ChartDashStyle.Dash };

            for (int i = 0; i < vals.Count; i++) sReal.Points.AddXY(i + 1, vals[i]);

            if (lastPredicted != null)
            {
                int start = vals.Count - lastPredicted.Count;
                // we appended predicted values to grid; but for plotting, show predicted values aligned with indices
                var all = new List<double>(ReadValuesFromGrid());
                for (int i = 0; i < all.Count; i++)
                {
                    // if index corresponds to predicted points (colored blue) - show in forecast series
                    var row = (i < dataGridViewValues.Rows.Count) ? dataGridViewValues.Rows[i] : null;
                    double y = all[i];
                    if (i >= vals.Count) sPred.Points.AddXY(i + 1, y); else sPred.Points.AddXY(i + 1, double.NaN);
                }
            }

            chart.Series.Add(sReal);
            if (lastPredicted != null) chart.Series.Add(sPred);
            chart.ChartAreas[0].RecalculateAxesScale();
        }


        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV files|*.csv", FileName = "forecast.csv" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            using (var sw = new StreamWriter(sfd.FileName))
            {
                sw.WriteLine("Index;Value;Predicted");
                int r = dataGridViewValues.Rows.Count;
                for (int i = 0; i < r; i++)
                {
                    var row = dataGridViewValues.Rows[i];
                    if (row.IsNewRow) continue;
                    string val = Convert.ToString(row.Cells[1].Value);
                    sw.WriteLine($"{i + 1};{val};");
                }
            }
            MessageBox.Show("Експорт завершено.", "Готово");
        }

        private void btnLoadExample_Click(object sender, EventArgs e)
        {
            PopulateSampleData();
        }

        private void dataGridViewComparison_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

// ===== Form1.Designer.cs =====
// Designer code for Form1. It's basic UI similar to your screenshot: buttons, datagridview, listbox for coeffs, chart, numeric control.
