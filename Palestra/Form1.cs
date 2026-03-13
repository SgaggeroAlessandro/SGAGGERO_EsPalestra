using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Resources.ResXFileRef;

namespace EsAllenamentiAtleta
{
    public partial class Form1 : Form
    {
        int nDaTastiera = 0;
        public enum TipoAttività
        {
            Corsa,
            Pesi,
            Nuoto
        }

        public struct Allenamento
        {
            public int durata;
            public TipoAttività tipo;
            public string luogo;

            public Allenamento(int d, TipoAttività t, string l)
            {
                durata = d;
                tipo = t;
                luogo = l;
            }
        }

        Allenamento[] allenamenti = new Allenamento[10];
        int nAllenamenti = 0;
        string nomeFileIn = "allenamenti_input.txt";
        string nomeFileOut = "allenamenti_output.txt";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbAttività.DataSource = Enum.GetValues(typeof(TipoAttività));

            Carica();
            Aggiorna();
        }

        private void Carica()
        {
            if (File.Exists(nomeFileOut))
            {
                LeggiFileCompleto(nomeFileOut);  
            }
            else if (File.Exists(nomeFileIn))
            {
                LeggiFileInput(nomeFileIn);      
            }
        }

        private void LeggiFileCompleto(string percorso)  // Per allenamenti_output.txt
        {
            using (StreamReader sr = new StreamReader(percorso))
            {
                string riga;
                while ((riga = sr.ReadLine()) != null && nAllenamenti < 10)  
                {
                    if (!string.IsNullOrWhiteSpace(riga))
                    {
                        string[] campi = riga.Split(';');
                        if (campi.Length == 3)
                        {
                            int d;
                            int.TryParse(campi[0], out d);

                            TipoAttività t;
                            if (Enum.TryParse(campi[1], true, out t))
                            {
                                allenamenti[nAllenamenti] = new Allenamento(d, t, campi[2]);
                                nAllenamenti++;
                            }
                        }
                    }
                }
            }
        }

        private void LeggiFileInput(string percorso)  // Per allenamenti_input.txt
        {
            using (StreamReader sr = new StreamReader(percorso))
            {
                string riga;
                while ((riga = sr.ReadLine()) != null && nAllenamenti < 5)  
                {
                    if (!string.IsNullOrWhiteSpace(riga))
                    {
                        string[] campi = riga.Split(';');
                        if (campi.Length == 3)
                        {
                            int d;
                            int.TryParse(campi[0], out d);

                            TipoAttività t;
                            if (Enum.TryParse(campi[1], true, out t))
                            {
                                allenamenti[nAllenamenti] = new Allenamento(d, t, campi[2]);
                                nAllenamenti++;
                            }
                        }
                    }
                }
            }
        }
        private void Salva() //Scrive gli allenamenti dell'array nel file di output
        {
            using (StreamWriter sw = new StreamWriter(nomeFileOut))
            {
                for (int i = 0; i < nAllenamenti; i++)
                {
                    sw.WriteLine(allenamenti[i].durata + ";" + allenamenti[i].tipo + ";" + allenamenti[i].luogo);
                }
            }
        }
        
        private void Aggiorna()//Aggiorna la ListBox con i dati degli allenamenti
        {
            lBDati.Items.Clear();
            for (int i = 0; i < nAllenamenti; i++)
            {
                lBDati.Items.Add(allenamenti[i].durata + ";" + allenamenti[i].tipo + ";" + allenamenti[i].luogo);
            }
        }

        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            if (nAllenamenti >= 10)
            {
                MessageBox.Show("Limite massimo di 10 allenamenti raggiunto");
                return;
            }

            if (nDaTastiera >= 5)
            {
                MessageBox.Show("Limite massimo di 5 allenamenti da tastiera raggiunto");
                return;
            }

            int d;
            if (!int.TryParse(txtBMinuti.Text, out d))
            {
                return;
            }
            if (d == -1)
            {
                Salva();
                this.Close();
                return;
            }

            TipoAttività t = (TipoAttività)cmbAttività.SelectedItem;
            string l = txtLuogo.Text.Trim();

            if (string.IsNullOrEmpty(l))
            {
                return;
            }
            allenamenti[nAllenamenti] = new Allenamento(d, t, l);
            nAllenamenti++;
            nDaTastiera++;

            Aggiorna();
            Salva();

            txtBMinuti.Clear();
            txtLuogo.Clear();
            cmbAttività.SelectedIndex = 0;
        }

        private void txtBMinuti_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != '-')
            {
                e.KeyChar = (char)0;
            }
        }

        private void txtBLuogo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsLetter(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != ' ')
            {
                e.KeyChar = (char)0;
            }
        }

        private void btnTipo_Click(object sender, EventArgs e)
{
    if (nAllenamenti == 0)
    {
        MessageBox.Show("Nessun allenamento inserito");
        return;
    }

    int corsa = 0;
    int pesi = 0;
    int nuoto = 0;

    for (int i = 0; i < nAllenamenti; i++)
    {
        if (allenamenti[i].tipo == TipoAttività.Corsa)
        {
            corsa++;
        }
        else if (allenamenti[i].tipo == TipoAttività.Pesi)
        {
            pesi++;
        }
        else if (allenamenti[i].tipo == TipoAttività.Nuoto)
        {
            nuoto++;
        }
    }

    string s = "Corsa: " + corsa + "\n" + "Pesi: " + pesi + "\n" + "Nuoto: " + nuoto;
    

    MessageBox.Show(s);
}

private void btnDurata_Click(object sender, EventArgs e)
{
    if (nAllenamenti == 0)
    {
        MessageBox.Show("Nessun allenamento inserito");
        return;
    }

    int maxCorsa = 0;
    int maxPesi = 0;
    int maxNuoto = 0;

    for (int i = 0; i < nAllenamenti; i++)
    {
        if (allenamenti[i].tipo == TipoAttività.Corsa)
        {
            if (allenamenti[i].durata > maxCorsa)
            {
                maxCorsa = allenamenti[i].durata;
            }
        }
        else if (allenamenti[i].tipo == TipoAttività.Pesi)
        {
            if (allenamenti[i].durata > maxPesi)
            {
                maxPesi = allenamenti[i].durata;
            }
        }
        else if (allenamenti[i].tipo == TipoAttività.Nuoto)
        {
            if (allenamenti[i].durata > maxNuoto)
            {
                maxNuoto = allenamenti[i].durata;
            }
        }
    }

    string s = "Durata massima corsa: " + maxCorsa + " minuti\n" + "Durata massima pesi: " + maxPesi + " minuti\n"  + "Durata massima nuoto: " + maxNuoto + " minuti";
    

    MessageBox.Show(s);
}

private void btnAllenamento40_Click(object sender, EventArgs e)
{
    if (nAllenamenti == 0)
    {
        MessageBox.Show("Nessun allenamento inserito");
        return;
    }

    string s = "";
    bool trovato = false;

    for (int i = 0; i < nAllenamenti; i++)
    {
        if (allenamenti[i].durata >= 40)
        {
            s += allenamenti[i].luogo + "\n";
            trovato = true;
        }
    }

    if (trovato == true)
    {
        MessageBox.Show(s);
    }
    else
    {
        MessageBox.Show("Nessun allenamento di almeno 40 minuti");
    }
}

private void btnSequenza_Click(object sender, EventArgs e)
{
    if (nAllenamenti < 3)
    {
        MessageBox.Show("Servono almeno 3 allenamenti");
        return;
    }

    for (int i = 0; i < nAllenamenti - 2; i++) //Controlla ogni possibile sequenza di 3 allenamenti consecutivi
            {
        if (allenamenti[i].tipo == allenamenti[i + 1].tipo &&
            allenamenti[i + 1].tipo == allenamenti[i + 2].tipo) //Controlla se i 3 allenamenti sono dello stesso tipo
                {
            int media = (allenamenti[i].durata + allenamenti[i + 2].durata) / 2; //Calcola la media tra il primo e il terzo allenamento

                    if (allenamenti[i + 1].durata == media)
            {
                string s = "1) " + allenamenti[i].durata + " min - " + allenamenti[i].tipo + " - " + allenamenti[i].luogo + "\n"; //dati dei 3 allenamenti
                        s += "2) " + allenamenti[i + 1].durata + " min - " + allenamenti[i + 1].tipo + " - " + allenamenti[i + 1].luogo + "\n";
                s += "3) " + allenamenti[i + 2].durata + " min - " + allenamenti[i + 2].tipo + " - " + allenamenti[i + 2].luogo;

                MessageBox.Show(s);
                return;
            }
        }
    }

    MessageBox.Show("Nessuna sequenza trovata");
}
    }
}