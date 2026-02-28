using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CreatureMagiche
{
    public partial class Form1 : Form
    {
        enum Razza
        {
            Drago,
            Elfo,
            Troll,
            Fata
        }
        struct Creatura
        {
            public string Nome;
            public Razza Razza;
            public int LivelloMagia;

            public override string ToString()
            {
                return Nome + " - " + Razza + " - Magia: " + LivelloMagia;
            }
        }

        
        List<Creatura> listaCreature = new List<Creatura>();

        public Form1()
        {
            InitializeComponent();
            InizializzaComboBox();
        }
        private void InizializzaComboBox()
        {
            cmb_Razza.DataSource = Enum.GetValues(typeof(Razza));

            for (int i = 1; i <= 10; i++)
            {
                cmb_magia.Items.Add(i);
            }
        }
        private void AggiornaListBox()
        {
            lst_Creature.Items.Clear();

            for (int i = 0; i < listaCreature.Count; i++)
            {
                lst_Creature.Items.Add(listaCreature[i]);
            }
        }
        private void btnEvoca_Click(object sender, EventArgs e)
        {
            if (txt_Nome.Text == "")
            {
                MessageBox.Show("Inserisci il nome!");
                return;
            }

            Creatura c;
            c.Nome = txt_Nome.Text;
            c.Razza = (Razza)cmb_Razza.SelectedItem;
            c.LivelloMagia = Convert.ToInt32(cmb_magia.SelectedItem); //una stringa che viene convertita in un numero intero

            listaCreature.Add(c);
            AggiornaListBox();
        }
        private void btnScaccia_Click(object sender, EventArgs e)
        {
            if (lst_Creature.SelectedIndex != -1)
            {
                listaCreature.RemoveAt(lst_Creature.SelectedIndex);
                AggiornaListBox();
            }
        }

        private void btnMediaMagia_Click(object sender, EventArgs e)
        {
            if (listaCreature.Count == 0)
            {
                MessageBox.Show("Lista vuota");
                return;
            }

            int somma = 0;

            for (int i = 0; i < listaCreature.Count; i++)
            {
                somma += listaCreature[i].LivelloMagia;
            }

            int media = somma / listaCreature.Count;
            MessageBox.Show("Media magia: " + media);
        }

        private void btnCreatureDeboli_Click(object sender, EventArgs e)
        {
            int contatore = 0;

            for (int i = 0; i < listaCreature.Count; i++)
            {
                if (listaCreature[i].LivelloMagia < 5)
                {
                    contatore++;
                }
            }

            MessageBox.Show("Creature deboli: " + contatore);
        }

        private void btnFiltraRazza_Click(object sender, EventArgs e)
        {
            Razza r = (Razza)cmb_Razza.SelectedItem;

            lst_Creature.Items.Clear();

            for (int i = 0; i < listaCreature.Count; i++)
            {
                if (listaCreature[i].Razza == r)
                {
                    lst_Creature.Items.Add(listaCreature[i]);
                }
            }
        }
        private void btnCreaturaPotente_Click(object sender, EventArgs e)
        {
            if (listaCreature.Count == 0)
                return;

            Creatura max = listaCreature[0];

            for (int i = 1; i < listaCreature.Count; i++)
            {
                if (listaCreature[i].LivelloMagia > max.LivelloMagia)
                {
                    max = listaCreature[i];
                }
            }

            MessageBox.Show("Creatura più potente:\n" + max.ToString());
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        
    }
}