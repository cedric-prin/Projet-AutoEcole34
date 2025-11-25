using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoEcole34
{
    public partial class FrmDemarrage : Form
    {
        public FrmDemarrage()
        {
            InitializeComponent();
        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmDemarrage_Load(object sender, EventArgs e)
        {
            string BDD = "SIO1_AutoEcole_Prin";
            string server = "S143P20";
            string login = "sa";
            string mdp = "samb34410";
            //GestionBDD.maChaine = "Server=" + serveur + ";Database=" + BDD + "; Uid=" + login + ";Pwd=;" + mdp + "";
            GestionBDD.maChaine = "Data Source=" + server + "; Initial Catalog =" + BDD + ";User ID =" + login + "; Password = " + mdp + "";
            GestionBDD.seConnecter(BDD);
        }
        

        private void connexionToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmConnexion formulaire = new FrmConnexion();
            formulaire.Show();
        }

        private void listeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frmListeVehicule = new FrmListeVehicules();
            frmListeVehicule.Show();
            frmListeVehicule.MdiParent = this;
        }

        private void nouveauToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FrmElevesNouveau = new FrmElevesNouveau();
            FrmElevesNouveau.Show();
        }

        private void gestionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FrmElevesGestion = new FrmElevesGestion();
            FrmElevesGestion.Show();
        }
    }
}