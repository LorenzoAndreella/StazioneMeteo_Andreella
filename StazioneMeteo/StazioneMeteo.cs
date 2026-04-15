using System;
using System.Collections.Generic;
using System.Text;

namespace StazioneMeteo
{
    internal class StazioneMeteo
    {
        static private int numeroStazione=0;
        private int numStat;
        private int barometro;
        private int[] termometro;
        private double pluviometro;
        private double igrometro;
        private double anemometro;

        public StazioneMeteo()
        {
            numeroStazione++;
            this.numStat = numeroStazione;
            this.barometro = 0;
            this.termometro = [0, 0, 0, 0];
            this.pluviometro = 0;
            this.igrometro = 0;
            this.anemometro = 0;
        }

        public int NumStat
        {
            get
            {
                return numStat;
            }
        }

        public int Barometro
        {
            get
            {
                return barometro;
            }
            set
            {
                barometro = value;
            }
        }

        public int Termometro { 
            get
            {
                return termometro[0];
            }
            set
            {
                for (int i = 0; i < termometro.Length - 1; i++)
                {
                    termometro[i] = termometro[i + 1];
                }
                termometro[termometro.Length - 1] = value;
            }
        }

        public void ResetTermometro()
        {
            termometro = new int[4];
        }
        public double Pluviometro
        {
            get
            {
                return pluviometro;
            }
            set
            {
                pluviometro = value;
            }
        }

        public double Igrometro
        {
            get
            {
                return igrometro;
            }
            set
            {
                igrometro = value;
            }
        }

        public double Anemometro
        {
            get
            {
                return anemometro;
            }
            set
            {
                anemometro = value;
            }
        }

        public  static int NumeroStazione
        {
            get
            {
                return numeroStazione;
            }
            
        }

        public static void ResetNumeroStazione(int id)
        {
            numeroStazione = id;
        }

        public void ControlloPluviometro()
        {
            if (pluviometro == 0)
            {
                MessageBox.Show("Non ha piovuto");
            }
        }

        public string InfoCSV()
        {
            return $"{numStat};{barometro};{this.StampaTemp()};{pluviometro};{igrometro};{anemometro}";
        }

        public string Info()
        {
            return $"Numero: {numStat}\nBarometro: {barometro} hPa\nTermometro: {this.StampaTemp()} °C\nPluviometro: {pluviometro}mm\nIgrometro: {igrometro}%\nAnemometro: {anemometro} km/h";
        }

        public string StampaTemp()
        {
            string temperature = "";

            foreach (var i in termometro)
            {
                temperature += i.ToString() + ",";
            }
            //togliere l'ultima virgola
            temperature = temperature.Substring(0, temperature.Length - 1);
            return temperature;
        }
    }
}
