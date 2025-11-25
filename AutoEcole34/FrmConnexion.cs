using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoEcole34
{
    public partial class FrmConnexion : Form
    {
        public FrmConnexion()
        {
            InitializeComponent();
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            string serveur = textBoxServeur.Text;
            string bdd = textBoxBDD.Text;
            string login = "";
            string mdp = "";
            try
            {
                login = textBoxLogin.Text;
                mdp = textBoxMDP.Text;
              
                GestionBDD.maChaine = "Data Source = "+serveur+"; Initial Catalog = "+bdd+"; User ID = "+login+"; Password = "+mdp;
                GestionBDD.seConnecter(bdd);
                Form FrmDemarrage = new FrmDemarrage();
                this.Close();
            }
            catch
            {
                MessageBox.Show("La base de Données saisie est inconnue", "Erreur de connexion",
                    MessageBoxButtons.OK, MessageBoxIcon.Error );
            }
        }
    }
}