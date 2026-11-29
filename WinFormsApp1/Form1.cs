namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private bool _updatingPreset;

        public Form1()
        {
            InitializeComponent();

            numPercentage.Minimum = 0;
            numPercentage.Maximum = 100;

            cmbPresetVessel.DisplayMember = nameof(PresetOption.Name);
            cmbPresetVessel.DataSource = new[]
            {
                new PresetOption("Własna pojemność", null),
                new PresetOption("Kieliszek — 50 ml", 50m),
                new PresetOption("Szklanka — 250 ml", 250m),
                new PresetOption("Kubek — 300 ml", 300m)
            };

            cmbPresetSolution.DisplayMember = nameof(PresetOption.Name);
            cmbPresetSolution.DataSource = new[]
            {
                new PresetOption("Własna zawartość", null),
                new PresetOption("Roztwór 0,9%", 0.9m),
                new PresetOption("Roztwór 3%", 3m),
                new PresetOption("Roztwór 5%", 5m),
                new PresetOption("Roztwór 10%", 10m),
                new PresetOption("Roztwór 40%", 40m)
            };

            cmbPresetVessel.SelectedIndexChanged += CmbPresetVessel_SelectedIndexChanged;
            cmbPresetSolution.SelectedIndexChanged += CmbPresetSolution_SelectedIndexChanged;
            numCapacity.ValueChanged += InputPresetValueChanged;
            numPercentage.ValueChanged += InputPresetValueChanged;
            btnCalculate.Click += BtnCalculate_Click;
            btnReset.Click += BtnReset_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void CmbPresetVessel_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbPresetVessel.SelectedItem is PresetOption { Value: decimal capacityMl })
            {
                _updatingPreset = true;
                numCapacity.Value = capacityMl;
                _updatingPreset = false;
            }
        }

        private void CmbPresetSolution_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbPresetSolution.SelectedItem is PresetOption { Value: decimal percentage })
            {
                _updatingPreset = true;
                numPercentage.Value = percentage;
                _updatingPreset = false;
            }
        }

        private void InputPresetValueChanged(object? sender, EventArgs e)
        {
            if (_updatingPreset)
            {
                return;
            }

            if (sender == numCapacity && cmbPresetVessel.SelectedIndex != 0)
            {
                cmbPresetVessel.SelectedIndex = 0;
            }
            else if (sender == numPercentage && cmbPresetSolution.SelectedIndex != 0)
            {
                cmbPresetSolution.SelectedIndex = 0;
            }
        }

        private void BtnCalculate_Click(object? sender, EventArgs e)
        {
            try
            {
                var result = SolutionCalculator.Calculate(
                    numCapacity.Value,
                    numPercentage.Value,
                    decimal.ToInt32(numCount.Value));

                lblTotalVolumeValue.Text = $"{result.TotalVolumeMl:N2} ml";
                lblPureSubstanceValue.Text = $"{result.PureSubstanceMl:N2} ml";
                lblError.Text = string.Empty;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                lblError.Text = ex.Message;
            }
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            _updatingPreset = true;
            cmbPresetVessel.SelectedIndex = 0;
            cmbPresetSolution.SelectedIndex = 0;
            numCapacity.Value = 50;
            numPercentage.Value = 40;
            numCount.Value = 1;
            _updatingPreset = false;

            lblTotalVolumeValue.Text = "0.00 ml";
            lblPureSubstanceValue.Text = "0.00 ml";
            lblError.Text = string.Empty;
        }

        private sealed record PresetOption(string Name, decimal? Value);
    }
}
