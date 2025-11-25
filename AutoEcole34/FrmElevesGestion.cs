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
    public partial class FrmElevesGestion : Form
    {
        public FrmElevesGestion()
        {
            InitializeComponent();
        }

        private void FrmElevesGestion_Load(object sender, EventArgs e)
        {
            // à faire : desactivation des zones de saisie

            // Remplissage de la comboBox des ID :
            string sql = "SELECT id, nom FROM eleve"; // écrire la requête
            SqlCommand requete = new SqlCommand(sql, GestionBDD.maConnexion);
            SqlDataReader lecture = requete.ExecuteReader();

            // verification qu'il y a des éleves dans la base
            if (lecture.HasRows)
            {
                // lecture des tuples de la tables Eleve
                while (lecture.Read())
                {
                    // insertion de la comboBox avec le id et le nom des élèves
                    cbBoxId.Items.Add(lecture.GetInt32(0) + " - " + lecture.GetString(1));
                }
            }
            else
            {
                cbBoxId.Items.Add("Il n'y a pas d'élèves dans la base");
            }
            lecture.Close();
            lecture.Dispose();
        }

        private void cbBoxId_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBoxNom.Enabled = true;
            txtBoxPrenom.Enabled = true;
            txtBoxAdresse.Enabled = true;
            txtBoxCP.Enabled = true;
            txtBoxVille.Enabled = true;
            txtBoxForfait.Enabled = true;

            string[] s = cbBoxId.Text.Split('-');
            string sql = "select * FROM Eleve WHERE id = " + s[0];
            SqlCommand requete = new SqlCommand(sql, GestionBDD.maConnexion);
            SqlDataReader lecture = requete.ExecuteReader();

            if (lecture.HasRows)
            {
                // lecture des tuples de la tables Eleve
                while (lecture.Read())
                {
                    txtBoxNom.Text = lecture["nom"].ToString();
                    txtBoxPrenom.Text = lecture["prenom"].ToString();
                    txtBoxAdresse.Text = lecture["adr"].ToString();
                    txtBoxCP.Text = lecture["CP"].ToString();
                    txtBoxVille.Text = lecture["ville"].ToString();
                    txtBoxForfait.Text = lecture["creditHoraire"].ToString();
                }
            }
            else
            {
                MessageBox.Show("Il n'y a pas d'information à propos de cette élève");
            }
            lecture.Close();
            lecture.Dispose();
        }
        private void btnModifier_Click(object sender, EventArgs e)
        {
            string selectedValue = cbBoxId.SelectedItem.ToString();
            string[] n = selectedValue.Split('-');
            string id = int.Parse(n[0]);
            string nom = txtBoxNom.Text;
            string prenom = txtBoxPrenom.Text;
            string adr = txtBoxAdresse.Text;
            string CP = txtBoxCP.Text;
            string ville = txtBoxVille.Text;
            string creditHoraire = txtBoxForfait.Text;
            ModifierEleve(id, nom, prenom, adr, CP, ville, creditHoraire);
        }

        private void btnSupprimer_Click(int id)
        {

        }

        private void btnAjouter_Click(int id, string nom, string prenom, string adr, string CP, string ville, string creditHoraire)
        {

        }
        public static void ModifierEleve(int id, string nom, string prenom, string adr, string CP, string ville, string creditHoraire)
        {
            string dateJour = DateTime.Today.ToString("yyyy-MM-dd");
            string sqlUpdate = "UPDATE Eleve SET nom = '" + nom + "', prenom = '" + prenom + "', adresse = '" + adr + "', codePosatl = '" + CP + "', ville = '" + ville + "', Forfait Horaire = '" + creditHoraire + "' WHERE id = '" + id;
            using(SqlConnection connexion = new SqlConnection(GestionBDD.maConnexion.ConnectionString)) 
            {
                connexion.Open();
                SqlCommand requete = new SqlCommand(sqlUpdate, connexion);
                requete.Parameters.AddWithValue("id", id);
                requete.Parameters.AddWithValue("nom", nom);
                requete.Parameters.AddWithValue("prenom", prenom);
                requete.Parameters.AddWithValue("adr", adr);
                requete.Parameters.AddWithValue("CP", CP);
                requete.Parameters.AddWithValue("ville", ville);

                int nb_lignes = requete.ExecuteNonQuery();
                MessageBox.Show("Vous avez bien modifié : " + nb_lignes + "Lignes");

                connexion.Close();
            }
        }
    }
}