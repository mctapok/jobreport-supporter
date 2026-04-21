using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LoopImpedanceGenerator
{
    public partial class MainForm : Form
    {
        private InsulationProtocolGenerator insulationGenerator;

        public MainForm()
        {
            insulationGenerator = new InsulationProtocolGenerator();
            InitializeComponent();

            // Подписываемся на событие RowPrePaint для подсветки строк
            this.dgvResults.RowPrePaint += DgvResults_RowPrePaint;
        }

        // Цветовая подсветка строк в пофазном режиме
        private void DgvResults_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            // Проверяем, что это пофазный режим и есть колонка Phase
            if (cmbDisplayMode.SelectedIndex == 1 && dgvResults.Rows[e.RowIndex].Cells["Phase"].Value != null)
            {
                string phase = dgvResults.Rows[e.RowIndex].Cells["Phase"].Value.ToString();

                switch (phase)
                {
                    case "A":
                        dgvResults.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230); // Светло-красный
                        break;
                    case "B":
                        dgvResults.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(230, 255, 230); // Светло-зеленый
                        break;
                    case "C":
                        dgvResults.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(230, 230, 255); // Светло-синий
                        break;
                }
            }
        }

        private void CmbDisplayMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDisplayMode.SelectedIndex == 0) // Матричный режим
            {
                lblSamplesCaption.Text = "Количество строк:";
                nudSamples.Maximum = 100;
                nudSamples.Value = Math.Min(nudSamples.Value, 100);
                lblSetsCaption.Visible = false;
                nudSets.Visible = false;
                SetupMatrixModeColumns();
            }
            else // Пофазный режим
            {
                lblSamplesCaption.Text = "Замеров на фазу:";
                nudSamples.Maximum = 50;
                nudSamples.Value = Math.Min(nudSamples.Value, 50);
                lblSetsCaption.Visible = true;
                nudSets.Visible = true;
                SetupPerPhaseModeColumns();
            }
        }

        private void CmbCurrentRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isCustom = cmbCurrentRange.SelectedItem.ToString() == "Свой диапазон";
            lblCustomRange.Visible = isCustom;
            txtCustomMin.Visible = isCustom;
            txtCustomMax.Visible = isCustom;
        }

        private void CmbInsulationRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isCustom = cmbInsulationRange.SelectedItem.ToString() == "Свой диапазон";
            lblInsulationCustomRange.Visible = isCustom;
            txtInsulationCustomMin.Visible = isCustom;
            txtInsulationCustomMax.Visible = isCustom;
        }

        private void CmbInsulationMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isThreePhase = cmbInsulationMode.SelectedIndex == 0;

            // В трёхфазном режиме скрываем наборы, в однофазном - показываем
            lblInsulationSetsCaption.Visible = !isThreePhase;
            nudInsulationSets.Visible = !isThreePhase;

            // Меняем подпись для количества строк
            if (isThreePhase)
            {
                lblInsulationSamplesCaption.Text = "Количество строк:";
                nudInsulationSamples.Maximum = 100;
            }
            else
            {
                lblInsulationSamplesCaption.Text = "Замеров на фазу:";
                nudInsulationSamples.Maximum = 50;
            }

            SetupInsulationColumns();
            UpdateInsulationOrderCombo();
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                (int minCurrent, int maxCurrent) = GetCurrentRange();
                int samplesValue = (int)nudSamples.Value;
                int setsValue = (int)nudSets.Value;
                double deviationPercent = (double)nudDeviation.Value / 100.0;
                bool isMatrixMode = cmbDisplayMode.SelectedIndex == 0;
                double nominalVoltage = cmbNominalVoltage.SelectedItem.ToString() == "230 В" ? 230.0 : 220.0;
                var random = new Random();

                if (isMatrixMode)
                {
                    dgvResults.Rows.Clear();
                    for (int i = 1; i <= samplesValue; i++)
                    {
                        double voltage = nominalVoltage * (0.90 + random.NextDouble() * 0.20);
                        double baseCurrent = minCurrent + random.NextDouble() * (maxCurrent - minCurrent);
                        double iA = GenerateCloseValue(baseCurrent, deviationPercent, minCurrent, maxCurrent);
                        double iB = GenerateCloseValue(baseCurrent, deviationPercent, minCurrent, maxCurrent);
                        double iC = GenerateCloseValue(baseCurrent, deviationPercent, minCurrent, maxCurrent);
                        dgvResults.Rows.Add(i, Math.Round(voltage, 0), (voltage / iA).ToString("F4"), (voltage / iB).ToString("F4"), (voltage / iC).ToString("F4"), Math.Round(iA, 0), Math.Round(iB, 0), Math.Round(iC, 0));
                    }
                    lblStatus.Text = $"✅ Сгенерировано {samplesValue} строк. Напряжение: {nominalVoltage} В ±10%";
                }
                else
                {
                    dgvResults.Rows.Clear();
                    int counter = 1;
                    for (int set = 1; set <= setsValue; set++)
                    {
                        foreach (char phase in new char[] { 'A', 'B', 'C' })
                        {
                            for (int i = 1; i <= samplesValue; i++)
                            {
                                double voltage = nominalVoltage * (0.90 + random.NextDouble() * 0.20);
                                double current = minCurrent + random.NextDouble() * (maxCurrent - minCurrent);
                                current = GenerateCloseValue(current, deviationPercent, minCurrent, maxCurrent);
                                double impedance = voltage / current;
                                dgvResults.Rows.Add(counter++, set, phase, Math.Round(voltage, 0),
                                    phase == 'A' ? impedance.ToString("F4") : "—",
                                    phase == 'B' ? impedance.ToString("F4") : "—",
                                    phase == 'C' ? impedance.ToString("F4") : "—",
                                    phase == 'A' ? Math.Round(current, 0).ToString() : "—",
                                    phase == 'B' ? Math.Round(current, 0).ToString() : "—",
                                    phase == 'C' ? Math.Round(current, 0).ToString() : "—");
                            }
                        }
                    }
                    lblStatus.Text = $"✅ Сгенерировано {samplesValue * 3 * setsValue} строк. Напряжение: {nominalVoltage} В ±10%";
                }
                lblStatus.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void BtnGenerateInsulation_Click(object sender, EventArgs e)
        {
            try
            {
                (double minResistance, double maxResistance) = GetInsulationRange();
                int rowsCount = (int)nudInsulationSamples.Value;
                int setsCount = (int)nudInsulationSets.Value;
                double deviationPercent = (double)nudInsulationDeviation.Value / 100.0;
                bool isThreePhase = cmbInsulationMode.SelectedIndex == 0;
                string order = cmbInsulationOrder.SelectedItem.ToString();

                var results = insulationGenerator.GenerateProtocol(
                    minResistance, maxResistance, rowsCount, setsCount, deviationPercent, isThreePhase, order);

                DisplayInsulationResults(results, isThreePhase);

                lblInsulationStatus.Text = $"✅ Сгенерировано {results.Count} строк. Диапазон: {minResistance}-{maxResistance} МОм. Отклонение: {nudInsulationDeviation.Value}%";
                lblInsulationStatus.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblInsulationStatus.Text = "❌ Ошибка при генерации данных";
                lblInsulationStatus.ForeColor = Color.Red;
            }
        }

        private void SetupMatrixModeColumns()
        {
            if (dgvResults == null) return;
            dgvResults.Columns.Clear();
            dgvResults.Columns.Add("Num", "№");
            dgvResults.Columns.Add("Voltage", "U (В)");
            dgvResults.Columns.Add("Z_A", "Z_A (Ом)");
            dgvResults.Columns.Add("Z_B", "Z_B (Ом)");
            dgvResults.Columns.Add("Z_C", "Z_C (Ом)");
            dgvResults.Columns.Add("I_A", "I_A (А)");
            dgvResults.Columns.Add("I_B", "I_B (А)");
            dgvResults.Columns.Add("I_C", "I_C (А)");
            dgvResults.Columns["Num"].Width = 50;
            dgvResults.Columns["Voltage"].Width = 80;
            dgvResults.Columns["Z_A"].DefaultCellStyle.Format = "F4";
            dgvResults.Columns["Z_B"].DefaultCellStyle.Format = "F4";
            dgvResults.Columns["Z_C"].DefaultCellStyle.Format = "F4";
            dgvResults.Columns["I_A"].DefaultCellStyle.Format = "F0";
            dgvResults.Columns["I_B"].DefaultCellStyle.Format = "F0";
            dgvResults.Columns["I_C"].DefaultCellStyle.Format = "F0";
        }

        private void SetupPerPhaseModeColumns()
        {
            if (dgvResults == null) return;
            dgvResults.Columns.Clear();
            dgvResults.Columns.Add("Num", "№");
            dgvResults.Columns.Add("Set", "Набор");
            dgvResults.Columns.Add("Phase", "Фаза");
            dgvResults.Columns.Add("Voltage", "U (В)");
            dgvResults.Columns.Add("Z_A", "Z_A (Ом)");
            dgvResults.Columns.Add("Z_B", "Z_B (Ом)");
            dgvResults.Columns.Add("Z_C", "Z_C (Ом)");
            dgvResults.Columns.Add("I_A", "I_A (А)");
            dgvResults.Columns.Add("I_B", "I_B (А)");
            dgvResults.Columns.Add("I_C", "I_C (А)");
            dgvResults.Columns["Num"].Width = 50;
            dgvResults.Columns["Set"].Width = 60;
            dgvResults.Columns["Phase"].Width = 60;
            dgvResults.Columns["Voltage"].Width = 80;
            dgvResults.Columns["Z_A"].DefaultCellStyle.Format = "F4";
            dgvResults.Columns["Z_B"].DefaultCellStyle.Format = "F4";
            dgvResults.Columns["Z_C"].DefaultCellStyle.Format = "F4";
            dgvResults.Columns["I_A"].DefaultCellStyle.Format = "F0";
            dgvResults.Columns["I_B"].DefaultCellStyle.Format = "F0";
            dgvResults.Columns["I_C"].DefaultCellStyle.Format = "F0";
        }

        private void SetupInsulationColumns()
        {
            if (dgvInsulationResults == null) return;
            dgvInsulationResults.Columns.Clear();

            bool isThreePhase = cmbInsulationMode?.SelectedIndex == 0;

            if (isThreePhase)
            {
                // Трёхфазный режим: 10 столбцов + № и Набор
                dgvInsulationResults.Columns.Add("Num", "№");
                dgvInsulationResults.Columns.Add("Set", "Набор");
                dgvInsulationResults.Columns.Add("AB", "A-B (МОм)");
                dgvInsulationResults.Columns.Add("BC", "B-C (МОм)");
                dgvInsulationResults.Columns.Add("CA", "C-A (МОм)");
                dgvInsulationResults.Columns.Add("AN", "A-N (МОм)");
                dgvInsulationResults.Columns.Add("BN", "B-N (МОм)");
                dgvInsulationResults.Columns.Add("CN", "C-N (МОм)");
                dgvInsulationResults.Columns.Add("APE", "A-PE (МОм)");
                dgvInsulationResults.Columns.Add("BPE", "B-PE (МОм)");
                dgvInsulationResults.Columns.Add("CPE", "C-PE (МОм)");
                dgvInsulationResults.Columns.Add("NPE", "N-PE (МОм)");
            }
            else
            {
                // Однофазный режим: колонка Фаза + 7 столбцов
                dgvInsulationResults.Columns.Add("Num", "№");
                dgvInsulationResults.Columns.Add("Set", "Набор");
                dgvInsulationResults.Columns.Add("Phase", "Фаза");
                dgvInsulationResults.Columns.Add("AN", "A-N (МОм)");
                dgvInsulationResults.Columns.Add("BN", "B-N (МОм)");
                dgvInsulationResults.Columns.Add("CN", "C-N (МОм)");
                dgvInsulationResults.Columns.Add("APE", "A-PE (МОм)");
                dgvInsulationResults.Columns.Add("BPE", "B-PE (МОм)");
                dgvInsulationResults.Columns.Add("CPE", "C-PE (МОм)");
                dgvInsulationResults.Columns.Add("NPE", "N-PE (МОм)");
            }

            dgvInsulationResults.Columns["Num"].Width = 50;
            if (dgvInsulationResults.Columns.Contains("Set"))
                dgvInsulationResults.Columns["Set"].Width = 60;
            if (dgvInsulationResults.Columns.Contains("Phase"))
                dgvInsulationResults.Columns["Phase"].Width = 60;

            foreach (DataGridViewColumn col in dgvInsulationResults.Columns)
            {
                if (col.Name != "Num" && col.Name != "Set" && col.Name != "Phase")
                    col.DefaultCellStyle.Format = "F2";
            }
        }

        private void UpdateInsulationOrderCombo()
        {
            cmbInsulationOrder.Items.Clear();
            bool isThreePhase = cmbInsulationMode?.SelectedIndex == 0;

            if (isThreePhase)
            {
                cmbInsulationOrder.Items.AddRange(new object[] {
            "A-B → B-C → C-A → A-N → B-N → C-N → A-PE → B-PE → C-PE → N-PE",
            "A-N → B-N → C-N → A-PE → B-PE → C-PE → N-PE → A-B → B-C → C-A",
            "A-PE → B-PE → C-PE → N-PE → A-N → B-N → C-N → A-B → B-C → C-A"
        });
            }
            else
            {
                // Однофазный режим: порядок фаз (как в петле)
                cmbInsulationOrder.Items.AddRange(new object[] {
            "A → B → C",
            "A → C → B",
            "B → A → C",
            "B → C → A",
            "C → A → B",
            "C → B → A"
        });
            }
            cmbInsulationOrder.SelectedIndex = 0;
        }

        private (int min, int max) GetCurrentRange()
        {
            if (cmbCurrentRange.SelectedItem.ToString() == "Свой диапазон")
                return (int.Parse(txtCustomMin.Text), int.Parse(txtCustomMax.Text));
            var parts = cmbCurrentRange.SelectedItem.ToString().Replace("А", "").Trim().Split('-');
            return (int.Parse(parts[0].Trim()), int.Parse(parts[1].Trim()));
        }

        private (double min, double max) GetInsulationRange()
        {
            if (cmbInsulationRange.SelectedItem.ToString() == "Свой диапазон")
            {
                double min = double.Parse(txtInsulationCustomMin.Text);
                double max = double.Parse(txtInsulationCustomMax.Text);
                if (max <= min) throw new Exception("Максимальное значение должно быть больше минимального");
                return (min, max);
            }

            string selected = cmbInsulationRange.SelectedItem.ToString();
            var parts = selected.Replace("МОм", "").Trim().Split('-');
            return (double.Parse(parts[0].Trim()), double.Parse(parts[1].Trim()));
        }

        private double GenerateCloseValue(double baseValue, double deviationPercent, double minLimit, double maxLimit)
        {
            var random = new Random();
            double minDev = baseValue * (1 - deviationPercent);
            double maxDev = baseValue * (1 + deviationPercent);
            double finalMin = Math.Max(minLimit, minDev);
            double finalMax = Math.Min(maxLimit, maxDev);
            return finalMin + random.NextDouble() * (finalMax - finalMin);
        }

        private void DisplayInsulationResults(List<InsulationRow> results, bool isThreePhase)
        {
            dgvInsulationResults.Rows.Clear();
            foreach (var row in results)
            {
                if (isThreePhase)
                {
                    dgvInsulationResults.Rows.Add(
                        row.Number, row.SetNumber,
                        row.AB == -1 ? "—" : row.AB.ToString("F2"),
                        row.BC == -1 ? "—" : row.BC.ToString("F2"),
                        row.CA == -1 ? "—" : row.CA.ToString("F2"),
                        row.AN == -1 ? "—" : row.AN.ToString("F2"),
                        row.BN == -1 ? "—" : row.BN.ToString("F2"),
                        row.CN == -1 ? "—" : row.CN.ToString("F2"),
                        row.APE == -1 ? "—" : row.APE.ToString("F2"),
                        row.BPE == -1 ? "—" : row.BPE.ToString("F2"),
                        row.CPE == -1 ? "—" : row.CPE.ToString("F2"),
                        row.NPE == -1 ? "—" : row.NPE.ToString("F2"));
                }
                else
                {
                    // Однофазный режим: как в петле - одна фаза в строке, остальные прочерк
                    dgvInsulationResults.Rows.Add(
                        row.Number, row.SetNumber, row.Phase,
                        row.AN == -1 ? "—" : row.AN.ToString("F2"),
                        row.BN == -1 ? "—" : row.BN.ToString("F2"),
                        row.CN == -1 ? "—" : row.CN.ToString("F2"),
                        row.APE == -1 ? "—" : row.APE.ToString("F2"),
                        row.BPE == -1 ? "—" : row.BPE.ToString("F2"),
                        row.CPE == -1 ? "—" : row.CPE.ToString("F2"),
                        row.NPE == -1 ? "—" : row.NPE.ToString("F2"));
                }
            }
        }
    }
}