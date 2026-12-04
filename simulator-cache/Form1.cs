using System.Reflection.Metadata;

namespace simulator_cache
{
    public partial class Form1 : Form
    {

        private ParametriSimulare parametriSimulare = new ParametriSimulare();
        public Form1()
        {
            InitializeComponent();
            configureInitInterface();

        }

        protected void configureInitInterface()
        {
            cbInstructionCacheBlockSize.Enabled = false;
            cbInstructionCacheBlockSize.Text = cbFetchRate.Text;

            cbFetchRate.SelectedIndexChanged += onFetchRateChange;
            start_simulation.Click += onPressStartSimulation;

        }

        private void readSimulationParameters()
        {
            parametriSimulare.FetchRate = int.Parse(cbFetchRate.Text);
            parametriSimulare.IssueRateMax = int.Parse(cbIssueRate.Text);
            parametriSimulare.InstructionBufferSize = int.Parse(cbInstructionBufferSize.Text);
            parametriSimulare.LatentaHit = (int)numLatency.Value;
            parametriSimulare.NPenMiss = int.Parse(cbN_PEN.Text);
            parametriSimulare.NrSetRegistri = int.Parse(cbSetRegistri.Text);

            parametriSimulare.IcBlockSize = int.Parse(cbInstructionCacheBlockSize.Text);
            parametriSimulare.SizeIC = int.Parse(cbInstructionCacheSize.Text);
            parametriSimulare.DcBlockSize = int.Parse(cbDataCacheBlockSize.Text);
            parametriSimulare.SizeDC = int.Parse(cbDataCacheSize.Text);
        }

        private void onFetchRateChange(object? sender, EventArgs e)
        {
            cbInstructionCacheBlockSize.Text = cbFetchRate.Text;
        }

        private void onPressStartSimulation(object? sender, EventArgs e)
        {
            readSimulationParameters();

            //asta doar iti face un popup care iti zice ce parametrii ai setat, ca sa vezi daca ii citeste corect
            //e temporar tho, o sa fie inlocuit cu logica de simulare (de aici dam drumnul la simulare), nu o sa iti mai dea popup-ul ala
            MessageBox.Show("parametrii: FR = " + parametriSimulare.FetchRate + ", SizeIC = " + parametriSimulare.SizeIC);
        }

        private void exit_Click(object sender, EventArgs e)
        {
            exit_Click(sender, e);
        }
    }
}
