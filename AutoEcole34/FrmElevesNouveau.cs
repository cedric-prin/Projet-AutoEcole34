using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoEcole34
{
    public partial class FrmElevesNouveau : Form
    {
        public FrmElevesNouveau()
        {
            InitializeComponent();
        }

        private void btnInscription_Click(object sender, EventArgs e)
        {
            // récupération des variables
            string nom = txtBoxNom.Text;
            string prenom = txtBoxPrenom.Text;
            string adr = txtBoxAdresse.Text;
            string CP = txtBoxCP.Text;
            string ville = txtBoxVille.Text;
            string creditHoraire = comboBoxForfait.Text;
            // à compléter
            // instruction qui permet de récupérer la date système
            string dateJour = DateTime.Today.ToString("yyyy-MM-dd");
            // la fonction genererClePrimaire(clé primaire, table) permet de donner le numero de la prochaine clé primaire possible
            int id = GestionBDD.genererClePrimaire("id", "Eleve");
            // création de la requête sql d'insertion, il faut la compléter
            String sql = "insert into Eleve Values ("+id+",'"+nom+"','"+prenom+"','"+adr+"','"+CP+"','"+ville+"','"+dateJour+"',"+creditHoraire+")";
            MessageBox.Show(sql);
            
            // Envoie de la requête en fournissant une requête SQL et une connexion à la BDD
            SqlCommand requete = new SqlCommand(sql, GestionBDD.maConnexion);
            // Execution de la requête et récuperation du nombre de ligne créé
            int nb_lignes = requete.ExecuteNonQuery();
            MessageBox.Show("Vous avez bien ajouté : " + nb_lignes + " lignes");
        }
    }
}