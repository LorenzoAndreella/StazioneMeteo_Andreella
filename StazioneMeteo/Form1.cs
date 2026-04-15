namespace StazioneMeteo
{
    public partial class Form1 : Form
    {
        List<StazioneMeteo> stazioni = new List<StazioneMeteo>();
        public Form1()
        {
            InitializeComponent();
            if (!File.Exists("StazioniMeteo.csv"))
            {
                string intestazione = "Numero Stazione;Barometro;Termometro;Pluviometro;Igrometro;Anemometro";
                File.AppendAllLines("StazioniMeteo.csv", new string[] { intestazione });
                return;
            }
            string[] righe = File.ReadAllLines("StazioniMeteo.csv");
            for (int i = 1; i < righe.Length; i++)
            {
                string[] dati = righe[i].Split(';');
                StazioneMeteo stazione = new StazioneMeteo();
                stazione.Barometro = int.Parse(dati[1]);
                string[] temperature = dati[2].Split(',');
                stazione.Termometro = int.Parse(temperature[0]);
                stazione.Termometro = int.Parse(temperature[1]);
                stazione.Termometro = int.Parse(temperature[2]);
                stazione.Termometro = int.Parse(temperature[3]);
                stazione.Pluviometro = double.Parse(dati[3]);
                stazione.Igrometro = double.Parse(dati[4]);
                stazione.Anemometro = double.Parse(dati[5]);
                stazioni.Add(stazione);
                lstStazioni.Items.Add("Stazione " + stazione.NumStat);
            }
            StazioneMeteo.ResetNumeroStazione(stazioni.Count);
        }
        private void SalvaCSV()
        {
            string intestazione = "Numero Stazione;Barometro;Termometro;Pluviometro;Igrometro;Anemometro";
            List<string> righe = new List<string> { intestazione };
            foreach (var s in stazioni)
            {
                righe.Add(s.InfoCSV());
            }
            File.WriteAllLines("StazioniMeteo.csv", righe);
        }
        private void btnInterroga_Click(object sender, EventArgs e)
        {
            if (StazioneMeteo.NumeroStazione == 0)
            {
                MessageBox.Show("Non è ancora stato salvato alcun dato");
                return;
            }

            if (lstStazioni.SelectedIndex == -1)
            {
                MessageBox.Show("Seleziona una stazione");
                return;
            }

            stazioni[lstStazioni.SelectedIndex].ControlloPluviometro();
            MessageBox.Show(stazioni[lstStazioni.SelectedIndex].Info());
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            StazioneMeteo stazioneMeteo = new StazioneMeteo();
            
            if (!ControlloInput(stazioneMeteo))
            {
                return;
            }

            stazioni.Add(stazioneMeteo);
            SalvaCSV();
            MessageBox.Show("Dati salvati correttamente");
            lstStazioni.Items.Add("Stazione " + stazioneMeteo.NumStat);
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (lstStazioni.SelectedIndex == -1)
            {
                MessageBox.Show("Seleziona una stazione");
                return;
            }
            if (!ControlloInput(stazioni[lstStazioni.SelectedIndex]))
            {
                return;
            }
            SalvaCSV();
            MessageBox.Show("Dati modificati correttamente");   
        }

        private bool ControlloInput(StazioneMeteo stazioneMeteo)
        {
            int[] temp = new int[4];
            if (string.IsNullOrWhiteSpace(txtBarometro.Text) ||
                string.IsNullOrWhiteSpace(txtTemp1.Text) ||
                string.IsNullOrWhiteSpace(txtTemp2.Text) ||
                string.IsNullOrWhiteSpace(txtTemp3.Text) ||
                string.IsNullOrWhiteSpace(txtTemp4.Text) ||
                string.IsNullOrWhiteSpace(txtPluviometro.Text) ||
                string.IsNullOrWhiteSpace(txtIgrometro.Text) ||
                string.IsNullOrWhiteSpace(txtAnemometro.Text))
            {
                MessageBox.Show("Campi vuoti!");
                return false;
            }
            //Barometro

            if (!int.TryParse(txtBarometro.Text, out int barometro) || barometro <= 0 || barometro >= 1050)
            {
                MessageBox.Show("Errore barometro");
                txtBarometro.Clear();
                return false;
            }
            //Termometro
            if (!int.TryParse(txtTemp1.Text, out temp[0]) || temp[0] <= -50 || temp[0] >= 50)
            {
                MessageBox.Show("Errore termometro 00:00");
                txtTemp1.Clear();
                return false;
            }
            if (!int.TryParse(txtTemp2.Text, out temp[1]) || temp[1] <= -50 || temp[1] >= 50)
            {
                MessageBox.Show("Errore termometro 06:00");
                txtTemp2.Clear();
                return false;
            }
            if (!int.TryParse(txtTemp3.Text, out temp[2]) || temp[2] <= -50 || temp[2] >= 50)
            {
                MessageBox.Show("Errore termometro 12:00");
                txtTemp3.Clear();
                return false;
            }
            if (!int.TryParse(txtTemp4.Text, out temp[3]) || temp[3] <= -50 || temp[3] >= 50)
            {
                MessageBox.Show("Errore termometro 18:00");
                txtTemp4.Clear();
                return false;
            }
            //Pluviometro 
            if (!int.TryParse(txtPluviometro.Text, out int pluviometro) || pluviometro < 0 ||  pluviometro >= 9999)
            {
                MessageBox.Show("Errore pluviometro");
                txtPluviometro.Clear();
                return false;
            }
            //Igrometro
            if (!double.TryParse(txtIgrometro.Text, out double igrometro) || igrometro < 0 || igrometro >= 100)
            {
                MessageBox.Show("Errore igrometro");
                txtIgrometro.Clear();
                return false;
            }
            //Anemometro
            if (!double.TryParse(txtAnemometro.Text, out double anemometro) || anemometro < 0 || anemometro >= 300)
            {
                MessageBox.Show("Errore anemometro");
                txtAnemometro.Clear();
                return false;
            }
            txtBarometro.Clear();
            txtTemp1.Clear();
            txtTemp2.Clear();
            txtTemp3.Clear();
            txtTemp4.Clear();
            txtPluviometro.Clear();
            txtIgrometro.Clear();
            txtAnemometro.Clear();

            stazioneMeteo.ResetTermometro();
            stazioneMeteo.Barometro = barometro;
            stazioneMeteo.Termometro = temp[0];
            stazioneMeteo.Termometro = temp[1];
            stazioneMeteo.Termometro = temp[2];
            stazioneMeteo.Termometro = temp[3];
            stazioneMeteo.Pluviometro = pluviometro;
            stazioneMeteo.Igrometro = igrometro;
            stazioneMeteo.Anemometro = anemometro;
            
            return true;
        }
    }
}
