using System.Drawing;
using System.Windows.Forms;

namespace LoopImpedanceGenerator
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.Text = "Генератор электротехнических измерений";
            this.Size = new Size(1400, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9); // Обычный шрифт, не жирный

            // === TabControl ===
            this.tabControl = new TabControl()
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9) // Обычный шрифт
            };

            // === Вкладка 1: Петля фаза-ноль ===
            TabPage tabLoop = new TabPage("Петля фаза-ноль");
            SetupLoopTab(tabLoop);
            this.tabControl.TabPages.Add(tabLoop);

            // === Вкладка 2: Проверка изоляции ===
            TabPage tabInsulation = new TabPage("Проверка изоляции");
            SetupInsulationTab(tabInsulation);
            this.tabControl.TabPages.Add(tabInsulation);

            this.Controls.Add(this.tabControl);

            // ---- Панель лицензирования ----
            TableLayoutPanel licensePanel = new TableLayoutPanel()
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            licensePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            licensePanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            licensePanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            licensePanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label lblLicense = new Label()
            {
                Text = "Лицензионный ключ:",
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 5, 5, 0)
            };

            this.txtLicenseKey = new TextBox()
            {
                Width = 150,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 5, 5, 0)
            };

            this.btnApplyLicense = new Button()
            {
                Text = "Применить",
                Width = 80,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 0, 5, 5)
            };

            this.btnApplyLicense.Click += BtnApplyLicense_Click;

            this.lblLicenseStatus = new Label()
            {
                Text = "Не активировано",
                ForeColor = Color.Red,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Margin = new Padding(0, 0, 5, 5)
            };

            licensePanel.Controls.Add(lblLicense, 0, 0);
            licensePanel.Controls.Add(this.txtLicenseKey, 1, 0);
            licensePanel.Controls.Add(this.btnApplyLicense, 1, 1);
            licensePanel.Controls.Add(this.lblLicenseStatus, 0, 1);

            this.Controls.Add(licensePanel);
        }

        private TabControl tabControl;
        private TextBox txtLicenseKey;
        private Button btnApplyLicense;
        private Label lblLicenseStatus;
        // Компоненты для петли фаза-ноль
        private ComboBox cmbCurrentRange;
        private NumericUpDown nudSamples;
        private NumericUpDown nudSets;
        private Button btnGenerate;
        private DataGridView dgvResults;
        private Label lblStatus;
        private TextBox txtCustomMin;
        private TextBox txtCustomMax;
        private Label lblCustomRange;
        private NumericUpDown nudDeviation;
        private ComboBox cmbPhaseOrder;
        private ComboBox cmbDisplayMode;
        private ComboBox cmbNominalVoltage;
        private Label lblDisplayMode;
        private Label lblSamplesCaption;
        private Label lblSetsCaption;
        private Label lblNominalVoltage;
        private Button btnLoadLoopFile;
        private Button btnSaveLoopFile;

        // Компоненты для проверки изоляции
        private ComboBox cmbInsulationRange;
        private TextBox txtInsulationCustomMin;
        private TextBox txtInsulationCustomMax;
        private Label lblInsulationCustomRange;
        private NumericUpDown nudInsulationSamples;
        private NumericUpDown nudInsulationSets;
        private NumericUpDown nudInsulationDeviation;
        private ComboBox cmbInsulationMode;
        private ComboBox cmbInsulationOrder;
        private Button btnGenerateInsulation;
        private DataGridView dgvInsulationResults;
        private Label lblInsulationStatus;
        private Label lblInsulationSamplesCaption;
        private Label lblInsulationSetsCaption;
        private Button btnLoadInsulationFile;
        private Button btnSaveInsulationFile;

        private void SetupLoopTab(TabPage tab)
        {
            tab.BackColor = Color.WhiteSmoke;

            // Ряд 1: Диапазон тока
            Label lblRange = new Label() { Text = "Диапазон тока (А):", Location = new Point(20, 20), Size = new Size(150, 25), Font = new Font("Segoe UI", 9) };
            this.cmbCurrentRange = new ComboBox() { Location = new Point(180, 18), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            this.cmbCurrentRange.Items.AddRange(new object[] { "1000 - 2000 А", "500 - 1500 А", "200 - 800 А", "50 - 300 А", "10 - 100 А", "Свой диапазон" });
            this.cmbCurrentRange.SelectedIndex = 0;
            this.cmbCurrentRange.SelectedIndexChanged += CmbCurrentRange_SelectedIndexChanged;

            this.lblCustomRange = new Label() { Text = "Свой диапазон (мин - макс):", Location = new Point(410, 20), Size = new Size(150, 25), Font = new Font("Segoe UI", 9), Visible = false };
            this.txtCustomMin = new TextBox() { Location = new Point(570, 18), Size = new Size(60, 25), Font = new Font("Segoe UI", 9), Visible = false, Text = "100" };
            Label lblDash = new Label() { Text = "-", Location = new Point(635, 20), Size = new Size(15, 25), Font = new Font("Segoe UI", 9), Visible = false };
            this.txtCustomMax = new TextBox() { Location = new Point(655, 18), Size = new Size(60, 25), Font = new Font("Segoe UI", 9), Visible = false, Text = "500" };

            // Ряд 2: Настройки
            this.lblSamplesCaption = new Label() { Text = "Количество строк:", Location = new Point(20, 55), Size = new Size(150, 25), Font = new Font("Segoe UI", 9) };
            this.nudSamples = new NumericUpDown() { Location = new Point(180, 53), Size = new Size(80, 25), Font = new Font("Segoe UI", 9), Minimum = 1, Maximum = 100, Value = 10 };
            this.lblSetsCaption = new Label() { Text = "Количество наборов:", Location = new Point(290, 55), Size = new Size(150, 25), Font = new Font("Segoe UI", 9), Visible = false };
            this.nudSets = new NumericUpDown() { Location = new Point(450, 53), Size = new Size(80, 25), Font = new Font("Segoe UI", 9), Minimum = 1, Maximum = 100, Value = 1, Visible = false };
            Label lblDeviation = new Label() { Text = "Отклонение между замерами (%):", Location = new Point(560, 55), Size = new Size(200, 25), Font = new Font("Segoe UI", 9) };
            this.nudDeviation = new NumericUpDown() { Location = new Point(770, 53), Size = new Size(80, 25), Font = new Font("Segoe UI", 9), Minimum = 1, Maximum = 20, Value = 10, DecimalPlaces = 0, Increment = 1 };

            // Ряд 3: Режимы
            this.lblDisplayMode = new Label() { Text = "Режим отображения:", Location = new Point(20, 90), Size = new Size(150, 25), Font = new Font("Segoe UI", 9) };
            this.cmbDisplayMode = new ComboBox() { Location = new Point(180, 88), Size = new Size(250, 25), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            this.cmbDisplayMode.Items.AddRange(new object[] { "Матрица (все 3 фазы в строке)", "Пофазно (1 фаза в строке)" });
            this.cmbDisplayMode.SelectedIndex = 0;
            this.cmbDisplayMode.SelectedIndexChanged += CmbDisplayMode_SelectedIndexChanged;

            Label lblPhaseOrder = new Label() { Text = "Порядок фаз:", Location = new Point(460, 90), Size = new Size(100, 25), Font = new Font("Segoe UI", 9) };
            this.cmbPhaseOrder = new ComboBox() { Location = new Point(570, 88), Size = new Size(120, 25), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            this.cmbPhaseOrder.Items.AddRange(new object[] { "A → B → C", "A → C → B", "B → A → C", "B → C → A", "C → A → B", "C → B → A" });
            this.cmbPhaseOrder.SelectedIndex = 0;

            this.lblNominalVoltage = new Label() { Text = "Базовое напряжение:", Location = new Point(730, 90), Size = new Size(150, 25), Font = new Font("Segoe UI", 9) };
            this.cmbNominalVoltage = new ComboBox() { Location = new Point(890, 88), Size = new Size(100, 25), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            this.cmbNominalVoltage.Items.AddRange(new object[] { "230 В", "220 В" });
            this.cmbNominalVoltage.SelectedIndex = 0;

            this.btnGenerate = new Button() { Text = "Сгенерировать", Location = new Point(1020, 86), Size = new Size(150, 30), BackColor = Color.LightSteelBlue, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            this.btnGenerate.Click += BtnGenerate_Click;

            this.btnLoadLoopFile = new Button() { Text = "Загрузить из файла", Location = new Point(1020, 50), Size = new Size(150, 30), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            this.btnLoadLoopFile.Click += BtnLoadLoopFile_Click;
            tab.Controls.Add(this.btnLoadLoopFile);

            this.btnSaveLoopFile = new Button()
            {
                Text = "Сохранить в файл",
                Location = new Point(1020, 14),
                Size = new Size(150, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnSaveLoopFile.Click += BtnSaveLoopFile_Click;
            tab.Controls.Add(btnSaveLoopFile);

            // DataGridView
            this.dgvResults = new DataGridView() { Location = new Point(20, 130), Size = new Size(1320, 530), AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false };

            // Статус
            this.lblStatus = new Label() { Text = "Готов", Location = new Point(20, 670), Size = new Size(1320, 25), ForeColor = Color.DarkGreen, Font = new Font("Segoe UI", 9) };

            tab.Controls.AddRange(new Control[] { lblRange, this.cmbCurrentRange, this.lblCustomRange, this.txtCustomMin, lblDash, this.txtCustomMax,
                this.lblSamplesCaption, this.nudSamples, this.lblSetsCaption, this.nudSets, lblDeviation, this.nudDeviation,
                this.lblDisplayMode, this.cmbDisplayMode, lblPhaseOrder, this.cmbPhaseOrder, this.lblNominalVoltage, this.cmbNominalVoltage,
                this.btnGenerate, this.dgvResults, this.lblStatus });
        }

        private void SetupInsulationTab(TabPage tab)
        {
            tab.BackColor = Color.WhiteSmoke;

            // Ряд 1: Диапазон сопротивления
            Label lblRange = new Label() { Text = "Диапазон сопротивления (МОм):", Location = new Point(20, 20), Size = new Size(200, 25), Font = new Font("Segoe UI", 9) };
            this.cmbInsulationRange = new ComboBox() { Location = new Point(230, 18), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            this.cmbInsulationRange.Items.AddRange(new object[] { "100 - 1000 МОм", "10 - 100 МОм", "1 - 50 МОм", "0.5 - 10 МОм", "Свой диапазон" });
            this.cmbInsulationRange.SelectedIndex = 0;
            this.cmbInsulationRange.SelectedIndexChanged += CmbInsulationRange_SelectedIndexChanged;

            this.lblInsulationCustomRange = new Label() { Text = "Свой диапазон (мин - макс):", Location = new Point(460, 20), Size = new Size(150, 25), Font = new Font("Segoe UI", 9), Visible = false };
            this.txtInsulationCustomMin = new TextBox() { Location = new Point(620, 18), Size = new Size(70, 25), Font = new Font("Segoe UI", 9), Visible = false, Text = "10" };
            Label lblDash = new Label() { Text = "-", Location = new Point(695, 20), Size = new Size(15, 25), Font = new Font("Segoe UI", 9), Visible = false };
            this.txtInsulationCustomMax = new TextBox() { Location = new Point(715, 18), Size = new Size(70, 25), Font = new Font("Segoe UI", 9), Visible = false, Text = "100" };

            // Ряд 2: Настройки
            this.lblInsulationSamplesCaption = new Label() { Text = "Количество строк:", Location = new Point(20, 55), Size = new Size(150, 25), Font = new Font("Segoe UI", 9) };
            this.nudInsulationSamples = new NumericUpDown() { Location = new Point(180, 53), Size = new Size(80, 25), Font = new Font("Segoe UI", 9), Minimum = 1, Maximum = 100, Value = 10 };

            // "Количество наборов" - изначально скрыто (как в петле)
            this.lblInsulationSetsCaption = new Label() { Text = "Количество наборов:", Location = new Point(290, 55), Size = new Size(150, 25), Font = new Font("Segoe UI", 9), Visible = false };
            this.nudInsulationSets = new NumericUpDown() { Location = new Point(450, 53), Size = new Size(80, 25), Font = new Font("Segoe UI", 9), Minimum = 1, Maximum = 100, Value = 1, Visible = false };

            Label lblDeviation = new Label() { Text = "Отклонение между замерами (%):", Location = new Point(560, 55), Size = new Size(200, 25), Font = new Font("Segoe UI", 9) };
            this.nudInsulationDeviation = new NumericUpDown() { Location = new Point(770, 53), Size = new Size(80, 25), Font = new Font("Segoe UI", 9), Minimum = 1, Maximum = 20, Value = 10, DecimalPlaces = 0, Increment = 1 };

            // Ряд 3: Режимы
            Label lblMode = new Label() { Text = "Режим измерений:", Location = new Point(20, 90), Size = new Size(150, 25), Font = new Font("Segoe UI", 9) };
            this.cmbInsulationMode = new ComboBox() { Location = new Point(180, 88), Size = new Size(250, 25), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            this.cmbInsulationMode.Items.AddRange(new object[] { "Трёхфазный (все 10 цепей)", "Однофазный (7 цепей)" });
            this.cmbInsulationMode.SelectedIndex = 0;
            this.cmbInsulationMode.SelectedIndexChanged += CmbInsulationMode_SelectedIndexChanged;

            Label lblOrder = new Label() { Text = "Порядок цепей:", Location = new Point(460, 90), Size = new Size(100, 25), Font = new Font("Segoe UI", 9) };
            this.cmbInsulationOrder = new ComboBox() { Location = new Point(570, 88), Size = new Size(400, 25), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };

            this.btnGenerateInsulation = new Button() { Text = "Сгенерировать", Location = new Point(1020, 86), Size = new Size(150, 30), BackColor = Color.LightGreen, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            this.btnGenerateInsulation.Click += BtnGenerateInsulation_Click;
            this.btnLoadInsulationFile = new Button() { Text = "Загрузить из файла", Location = new Point(1020, 50), Size = new Size(150, 30), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            this.btnLoadInsulationFile.Click += BtnLoadInsulationFile_Click;
            tab.Controls.Add(btnLoadInsulationFile);

            this.btnSaveInsulationFile = new Button()
            {
                Text = "Сохранить в файл",
                Location = new Point(1020, 14),
                Size = new Size(150, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnSaveInsulationFile.Click += BtnSaveInsulationFile_Click;
            tab.Controls.Add(btnSaveInsulationFile);

            // DataGridView
            this.dgvInsulationResults = new DataGridView() { Location = new Point(20, 130), Size = new Size(1320, 530), AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false };

            // Статус
            this.lblInsulationStatus = new Label() { Text = "Готов", Location = new Point(20, 670), Size = new Size(1320, 25), ForeColor = Color.DarkGreen, Font = new Font("Segoe UI", 9) };

            tab.Controls.AddRange(new Control[] { lblRange, this.cmbInsulationRange, this.lblInsulationCustomRange, this.txtInsulationCustomMin, lblDash, this.txtInsulationCustomMax,
        this.lblInsulationSamplesCaption, this.nudInsulationSamples, this.lblInsulationSetsCaption, this.nudInsulationSets, lblDeviation, this.nudInsulationDeviation,
        lblMode, this.cmbInsulationMode, lblOrder, this.cmbInsulationOrder, this.btnGenerateInsulation, this.dgvInsulationResults, this.lblInsulationStatus });
        }
    }
}