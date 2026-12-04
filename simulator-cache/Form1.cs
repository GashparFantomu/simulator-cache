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

            MessageBox.Show("parametrii: FR = " + parametriSimulare.FetchRate + ", SizeIC = " + parametriSimulare.SizeIC);
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void load_file_Click(object sender, EventArgs e)
        {
            String filename = "";
            try 
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    filename = openFileDialog.FileName;
                }
                StreamReader traceReader = new StreamReader(openFileDialog.FileName);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading the file, here's the error: " + ex.Message);
            }
            finally
            {
                filename = filename.Split('\\').Last(); //inainte imi arata calea completa catre fisier si nu incapea in label
                //acu taie acel string si imi arata doar numele fisierului
                MessageBox.Show("File loaded: " + filename);
                loadedFileName.Text = filename;
            }

        }
    }
}
