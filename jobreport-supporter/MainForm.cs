using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LoopImpedanceGenerator
{
    public partial class MainForm : Form
    {
        private InsulationProtocolGenerator insulationGenerator;
        private bool isLicenseValid = false;

        public MainForm()
        {
            insulationGenerator = new InsulationProtocolGenerator();
            InitializeComponent();

            // Подписываемся на событие RowPrePaint для подсветки строк
            this.dgvResults.RowPrePaint += DgvResults_RowPrePaint;
            this.dgvInsulationResults.RowPrePaint += DgvInsulationResults_RowPrePaint;
            if (dgvResults.Columns.Count == 0)
                SetupMatrixModeColumns();
            if (dgvInsulationResults.Columns.Count == 0)
                SetupInsulationColumns();
            UpdateInsulationOrderCombo();

            // Проверяем сохранённую лицензию
            CheckStoredLicense();

            // Начальная блокировка управления
            //SetControlsEnabled(false);
        }
        private void CheckStoredLicense()
        {
            if (LicenseManager.IsLicenseValid())
            {
                isLicenseValid = true;
                SetControlsEnabled(true);
                int? remaining = LicenseManager.GetRemainingDays();
                lblLicenseStatus.Text = remaining.HasValue ? $"Активно, осталось {remaining.Value} дн." : "Активно";
                lblLicenseStatus.ForeColor = Color.Green;
            }
            else
            {
                isLicenseValid = false;
                SetControlsEnabled(false);
                lblLicenseStatus.Text = "Не активировано";
                lblLicenseStatus.ForeColor = Color.Red;
                txtLicenseKey.Text = "";
            }
        }

        private void SetControlsEnabled(bool enabled)
        {
            btnGenerate.Enabled = enabled;
            btnLoadLoopFile.Enabled = enabled;
            btnSaveLoopFile.Enabled = enabled;
            btnGenerateInsulation.Enabled = enabled;
            btnLoadInsulationFile.Enabled = enabled;
            btnSaveInsulationFile.Enabled = enabled;
            // При желании можно также блокировать настройки (ComboBox, NumericUpDown)
        }

        private void BtnApplyLicense_Click(object sender, EventArgs e)
        {
            string key = txtLicenseKey.Text.Trim();
            if (LicenseManager.ActivateLicense(key))
            {
                isLicenseValid = true;
                SetControlsEnabled(true);
                int? remaining = LicenseManager.GetRemainingDays();
                lblLicenseStatus.Text = remaining.HasValue ? $"Активно, осталось {remaining.Value} дн." : "Активно";
                lblLicenseStatus.ForeColor = Color.Green;
                MessageBox.Show("Лицензия активирована!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                isLicenseValid = false;
                SetControlsEnabled(false);
                lblLicenseStatus.Text = "Неверный ключ или ключ просрочен";
                lblLicenseStatus.ForeColor = Color.Red;
                MessageBox.Show("Неверный лицензионный ключ.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                        dgvResults.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 204); // Светло-желтый
                        break;
                    case "B":
                        dgvResults.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(230, 255, 230); // Светло-зеленый
                        break;
                    case "C":
                        dgvResults.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230); // Светло-красный
                        break;
                }
            }
        }
        private void DgvInsulationResults_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            // Только для однофазного режима (индекс 1) и когда есть колонка "Phase"
            if (cmbInsulationMode.SelectedIndex == 1 && dgvInsulationResults.Rows[e.RowIndex].Cells["Phase"].Value != null)
            {
                string phase = dgvInsulationResults.Rows[e.RowIndex].Cells["Phase"].Value.ToString();

                switch (phase)
                {
                    case "A":
                        dgvInsulationResults.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 204); // Светло-желтый
                        break;
                    case "B":
                        dgvInsulationResults.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(230, 255, 230); // светло-зелёный
                        break;
                    case "C":
                        dgvInsulationResults.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230); // Светло-красный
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

                dgvResults.Rows.Clear();

                if (isMatrixMode)
                {
                    // Матричный режим: одна строка – все три фазы
                    for (int i = 1; i <= samplesValue; i++)
                    {
                        double voltage = nominalVoltage * (0.94 + random.NextDouble() * 0.12);
                        double baseCurrent = minCurrent + random.NextDouble() * (maxCurrent - minCurrent);
                        double iA = GenerateCloseValue(baseCurrent, deviationPercent, minCurrent, maxCurrent);
                        double iB = GenerateCloseValue(baseCurrent, deviationPercent, minCurrent, maxCurrent);
                        double iC = GenerateCloseValue(baseCurrent, deviationPercent, minCurrent, maxCurrent);

                        // Порядок колонок: Num, Cable, Set, Phase, Voltage, Z_A, Z_B, Z_C, I_A, I_B, I_C
                        dgvResults.Rows.Add(
                            i,                      // №
                            "—",                    // Кабель (ручной ввод)
                            1,                      // Набор (фиксированный)
                            "—",                    // Фаза (прочерк)
                            Math.Round(voltage, 0), // U (В)
                            (voltage / iA).ToString("F2"),
                            (voltage / iB).ToString("F2"),
                            (voltage / iC).ToString("F2"),
                            Math.Round(iA, 0),
                            Math.Round(iB, 0),
                            Math.Round(iC, 0)
                        );
                    }
                    lblStatus.Text = $"✅ Сгенерировано {samplesValue} строк. Напряжение: {nominalVoltage} В ±6%";
                }
                else
                {
                    // Пофазный режим: одна строка – одна фаза
                    int counter = 1;
                    for (int set = 1; set <= setsValue; set++)
                    {
                        char[] phases = GetPhaseOrderFromString(cmbPhaseOrder.SelectedItem.ToString());
                        foreach (char phase in phases)
                        {
                            for (int i = 1; i <= samplesValue; i++)
                            {
                                double voltage = nominalVoltage * (0.94 + random.NextDouble() * 0.12);
                                double current = minCurrent + random.NextDouble() * (maxCurrent - minCurrent);
                                current = GenerateCloseValue(current, deviationPercent, minCurrent, maxCurrent);
                                double impedance = voltage / current;

                                // Порядок колонок: Num, Cable, Set, Phase, Voltage, Z_A, Z_B, Z_C, I_A, I_B, I_C
                                dgvResults.Rows.Add(
                                    counter++,              // №
                                    "—",                    // Кабель (ручной ввод)
                                    set,                    // Набор
                                    phase.ToString(),       // Фаза
                                    Math.Round(voltage, 0), // U (В)
                                    phase == 'A' ? impedance.ToString("F2") : "—",
                                    phase == 'B' ? impedance.ToString("F2") : "—",
                                    phase == 'C' ? impedance.ToString("F2") : "—",
                                    phase == 'A' ? Math.Round(current, 0).ToString() : "—",
                                    phase == 'B' ? Math.Round(current, 0).ToString() : "—",
                                    phase == 'C' ? Math.Round(current, 0).ToString() : "—"
                                );
                            }
                        }
                    }
                    lblStatus.Text = $"✅ Сгенерировано {samplesValue * 3 * setsValue} строк. Напряжение: {nominalVoltage} В ±6%";
                }
                lblStatus.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private char[] GetPhaseOrderFromString(string order)
        {
            switch (order)
            {
                case "A → B → C": return new char[] { 'A', 'B', 'C' };
                case "A → C → B": return new char[] { 'A', 'C', 'B' };
                case "B → A → C": return new char[] { 'B', 'A', 'C' };
                case "B → C → A": return new char[] { 'B', 'C', 'A' };
                case "C → A → B": return new char[] { 'C', 'A', 'B' };
                case "C → B → A": return new char[] { 'C', 'B', 'A' };
                default: return new char[] { 'A', 'B', 'C' };
            }
        }

        private void BtnGenerateInsulation_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            try
            {
                (double minResistance, double maxResistance) = GetInsulationRange();
                int rowsCount = (int)nudInsulationSamples.Value;
                int setsCount = (int)nudInsulationSets.Value;
                double deviationPercent = (double)nudInsulationDeviation.Value / 100.0;
                bool isThreePhase = cmbInsulationMode.SelectedIndex == 0;

                dgvInsulationResults.Rows.Clear();
                var allRows = new List<InsulationRow>();
                int globalCounter = 1;
                int setCounter = 1;

                if (isThreePhase)
                {
                    // трёхфазный режим – оставляем вызов генератора
                    string order = cmbInsulationOrder.SelectedItem.ToString();
                    var results = insulationGenerator.GenerateProtocol(
                        minResistance, maxResistance, rowsCount, setsCount, deviationPercent, true, order);
                    allRows.AddRange(results);
                }
                else
                {
                    // однофазный режим – генерируем вручную с учётом порядка фаз
                    char[] phases = GetPhaseOrderFromString(cmbInsulationOrder.SelectedItem.ToString());
                    // Для простоты: один набор (setsCount), но можно и несколько.
                    for (int set = 0; set < setsCount; set++)
                    {
                        foreach (char phase in phases)
                        {
                            for (int row = 0; row < rowsCount; row++)
                            {
                                double baseResistance = minResistance + random.NextDouble() * (maxResistance - minResistance);
                                double resistanceAN = GenerateCloseValue(baseResistance, deviationPercent, minResistance, maxResistance);
                                double resistanceAPE = GenerateCloseValue(baseResistance, deviationPercent, minResistance, maxResistance);
                                double resistanceNPE = GenerateCloseValue(baseResistance, deviationPercent, minResistance, maxResistance);

                                var insulationRow = new InsulationRow
                                {
                                    Number = globalCounter++,
                                    SetNumber = setCounter,
                                    CableName = "—", // при ручной генерации кабель не указан
                                    Phase = phase.ToString(),
                                    AN = phase == 'A' ? insulationGenerator.RoundToTens(resistanceAN) : -1,
                                    BN = phase == 'B' ? insulationGenerator.RoundToTens(resistanceAN) : -1,
                                    CN = phase == 'C' ? insulationGenerator.RoundToTens(resistanceAN) : -1,
                                    APE = phase == 'A' ? insulationGenerator.RoundToTens(resistanceAPE) : -1,
                                    BPE = phase == 'B' ? insulationGenerator.RoundToTens(resistanceAPE) : -1,
                                    CPE = phase == 'C' ? insulationGenerator.RoundToTens(resistanceAPE) : -1,
                                    NPE = insulationGenerator.RoundToTens(resistanceNPE)
                                };
                                allRows.Add(insulationRow);
                            }
                        }
                        setCounter++;
                    }
                }

                DisplayInsulationResults(allRows, isThreePhase);
                lblInsulationStatus.Text = $"✅ Сгенерировано {allRows.Count} строк. Диапазон: {minResistance}-{maxResistance} МОм. Отклонение: {nudInsulationDeviation.Value}%";
                lblInsulationStatus.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex) { /* обработка ошибки */ }
        }

        private void BtnLoadLoopFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Текстовые файлы|*.txt|Все файлы|*.*";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                string[] lines = File.ReadAllLines(ofd.FileName);
                dgvResults.Rows.Clear();

                int globalCounter = 1;    // глобальный номер строки
                int phaseIndex = 0;       // 0=A,1=B,2=C для циклического переключения
                int setCounter = 1;       // номер набора (группы)

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string cable = line.Trim();
                    int cores = ParseCores(cable);
                    bool usePerPhase = (cores == 3); // 3 жилы -> одна строка с одной фазой

                    (int minCurrent, int maxCurrent) = GetCurrentRange();
                    double deviationPercent = (double)nudDeviation.Value / 100.0;
                    double nominalVoltage = cmbNominalVoltage.SelectedItem.ToString() == "230 В" ? 230.0 : 220.0;
                    var random = new Random();

                    if (usePerPhase)
                    {
                        // Одна строка, одна фаза (циклически)
                        double voltage = nominalVoltage * (0.94 + random.NextDouble() * 0.12);
                        double baseCurrent = minCurrent + random.NextDouble() * (maxCurrent - minCurrent);
                        double current = GenerateCloseValue(baseCurrent, deviationPercent, minCurrent, maxCurrent);
                        double impedance = voltage / current;

                        char phaseChar = phaseIndex switch { 0 => 'A', 1 => 'B', 2 => 'C', _ => 'A' };
                        string phase = phaseChar.ToString();
                        phaseIndex = (phaseIndex + 1) % 3;

                        dgvResults.Rows.Add(
                            globalCounter++,           // №
                            cable,                     // Кабель
                            setCounter,                // Набор
                            phase,                     // Фаза
                            Math.Round(voltage, 0),    // U (В)
                            phase == "A" ? impedance.ToString("F2") : "—",
                            phase == "B" ? impedance.ToString("F2") : "—",
                            phase == "C" ? impedance.ToString("F2") : "—",
                            phase == "A" ? Math.Round(current, 0).ToString() : "—",
                            phase == "B" ? Math.Round(current, 0).ToString() : "—",
                            phase == "C" ? Math.Round(current, 0).ToString() : "—"
                        );
                        setCounter++;
                    }
                    else
                    {
                        // Одна строка, все три фазы
                        double voltage = nominalVoltage * (0.94 + random.NextDouble() * 0.12);
                        double baseCurrent = minCurrent + random.NextDouble() * (maxCurrent - minCurrent);
                        double iA = GenerateCloseValue(baseCurrent, deviationPercent, minCurrent, maxCurrent);
                        double iB = GenerateCloseValue(baseCurrent, deviationPercent, minCurrent, maxCurrent);
                        double iC = GenerateCloseValue(baseCurrent, deviationPercent, minCurrent, maxCurrent);

                        dgvResults.Rows.Add(
                            globalCounter++,           // №
                            cable,                     // Кабель
                            setCounter,                // Набор
                            "—",                       // Фаза (прочерк)
                            Math.Round(voltage, 0),    // U (В)
                            (voltage / iA).ToString("F2"),
                            (voltage / iB).ToString("F2"),
                            (voltage / iC).ToString("F2"),
                            Math.Round(iA, 0),
                            Math.Round(iB, 0),
                            Math.Round(iC, 0)
                        );
                        setCounter++;
                    }
                }
                lblStatus.Text = $"✅ Загружено {lines.Length} кабелей. Сгенерировано {dgvResults.Rows.Count} строк.";
            }
        }
        private void BtnSaveLoopFile_Click(object sender, EventArgs e)
        {
            FileExporter.SaveDataGridViewToCsv(dgvResults, "petya_rezultaty.csv");
        }

        private void BtnSaveInsulationFile_Click(object sender, EventArgs e)
        {
            FileExporter.SaveDataGridViewToCsv(dgvInsulationResults, "izolyaciya_rezultaty.csv");
        }

        private void BtnLoadInsulationFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Текстовые файлы|*.txt|Все файлы|*.*";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                string[] lines = File.ReadAllLines(ofd.FileName);
                dgvInsulationResults.Rows.Clear();

                List<InsulationRow> allRows = new List<InsulationRow>();
                int globalCounter = 1;
                int setCounter = 1;
                int phaseIndex = 0; // начинаем с фазы A

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string cable = line.Trim();
                    int cores = ParseCores(cable);
                    bool isThreePhase = (cores != 3); // 3 жилы → однофазный, иначе трёхфазный

                    (double minRes, double maxRes) = GetInsulationRange();
                    int rowsPerSet = 1;   // одна строка на кабель
                    int setsCount = 1;     // один набор
                    double deviationPercent = (double)nudInsulationDeviation.Value / 100.0;
                    string order = cmbInsulationOrder.SelectedItem.ToString();

                    var results = insulationGenerator.GenerateProtocolWithCable(
                        minRes, maxRes, rowsPerSet, setsCount, deviationPercent, isThreePhase, order,
                        cable, ref globalCounter, setCounter, ref phaseIndex);
                    allRows.AddRange(results);
                    setCounter += setsCount;
                }

                DisplayInsulationResults(allRows, cmbInsulationMode.SelectedIndex == 0);
                lblInsulationStatus.Text = $"✅ Загружено {lines.Length} кабелей. Сгенерировано {allRows.Count} строк.";
            }
        }

        private int ParseCores(string cableName)
        {
            // Ищем формат "3х1,5" или "5х16" и т.п.
            var match = System.Text.RegularExpressions.Regex.Match(cableName, @"(\d+)х[\d,]+");
            if (match.Success)
                return int.Parse(match.Groups[1].Value);
            return 0;
        }

        private void SetupMatrixModeColumns()
        {
            if (dgvResults == null) return;
            dgvResults.Columns.Clear();
            dgvResults.Columns.Add("Num", "№");
            dgvResults.Columns.Add("Cable", "Кабель");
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
            dgvResults.Columns["Voltage"].Width = 80;
            dgvResults.Columns["Z_A"].DefaultCellStyle.Format = "F2";
            dgvResults.Columns["Z_B"].DefaultCellStyle.Format = "F2";
            dgvResults.Columns["Z_C"].DefaultCellStyle.Format = "F2";
            dgvResults.Columns["I_A"].DefaultCellStyle.Format = "F0";
            dgvResults.Columns["I_B"].DefaultCellStyle.Format = "F0";
            dgvResults.Columns["I_C"].DefaultCellStyle.Format = "F0";
        }

        private void SetupPerPhaseModeColumns()
        {
            if (dgvResults == null) return;
            dgvResults.Columns.Clear();
            dgvResults.Columns.Add("Num", "№");
            dgvResults.Columns.Add("Cable", "Кабель");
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
            dgvResults.Columns["Z_A"].DefaultCellStyle.Format = "F2";
            dgvResults.Columns["Z_B"].DefaultCellStyle.Format = "F2";
            dgvResults.Columns["Z_C"].DefaultCellStyle.Format = "F2";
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
                dgvInsulationResults.Columns.Add("Cable", "Кабель");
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
                dgvInsulationResults.Columns.Add("Cable", "Кабель");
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
                    col.DefaultCellStyle.Format = "F0";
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
                        row.Number, row.SetNumber, row.CableName ?? "—",
                        row.AB == -1 ? "—" : row.AB.ToString("F0"),
                        row.BC == -1 ? "—" : row.BC.ToString("F0"),
                        row.CA == -1 ? "—" : row.CA.ToString("F0"),
                        row.AN == -1 ? "—" : row.AN.ToString("F0"),
                        row.BN == -1 ? "—" : row.BN.ToString("F0"),
                        row.CN == -1 ? "—" : row.CN.ToString("F0"),
                        row.APE == -1 ? "—" : row.APE.ToString("F0"),
                        row.BPE == -1 ? "—" : row.BPE.ToString("F0"),
                        row.CPE == -1 ? "—" : row.CPE.ToString("F0"),
                        row.NPE == -1 ? "—" : row.NPE.ToString("F0"));
                }
                else
                {
                    // Однофазный режим: как в петле - одна фаза в строке, остальные прочерк
                    dgvInsulationResults.Rows.Add(
                        row.Number, row.SetNumber, row.CableName ?? "—", row.Phase,
                        row.AN == -1 ? "—" : row.AN.ToString("F0"),
                        row.BN == -1 ? "—" : row.BN.ToString("F0"),
                        row.CN == -1 ? "—" : row.CN.ToString("F0"),
                        row.APE == -1 ? "—" : row.APE.ToString("F0"),
                        row.BPE == -1 ? "—" : row.BPE.ToString("F0"),
                        row.CPE == -1 ? "—" : row.CPE.ToString("F0"),
                        row.NPE == -1 ? "—" : row.NPE.ToString("F0"));
                }
            }
        }
    }
}