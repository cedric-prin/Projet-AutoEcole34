using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace AutoEcole34
{
    internal class GestionBDD
    {
        #region "Champs statiques"

        public static SqlConnection maConnexion = new SqlConnection();
        public static SqlCommand maCommandeRequete = new SqlCommand();
        public static SqlDataAdapter monRemplisseur = new SqlDataAdapter();
        public static DataSet monJeuDeDonnees = new DataSet();

        public static string maRequete = "";
        public static string maChaine = "";

        #endregion

        #region "connexion à la base de données"

        public static void seConnecter(string bdd)
        {
            if (maConnexion.State == ConnectionState.Closed) 
            {
                try
                {
                    maConnexion.ConnectionString = maChaine;
                    maConnexion.Open();
                    monJeuDeDonnees = new DataSet();
                    monJeuDeDonnees.Clear();
                    maCommandeRequete.CommandType = CommandType.Text;
                    maCommandeRequete.Connection = maConnexion;
                    MessageBox.Show("Connexion à la BASE : " + bdd);
                }
                catch (Exception ex) 
                {
                    MessageBox.Show("Erreur de la connexion", ex.Message);
                }
            }
        }
        #endregion

        public static void seDeconnecter(string bdd)
        {
            maConnexion.Close();
        }
        //fonction qui génère une clé primaire en prenant en paramètre l'attribut clé primaire etle nom de la table
        public static int genererClePrimaire(string nomcle, string nomtable)
        {
            int cle;
            // préparation de la requête qui va déterminer la clé
            maRequete = "SELECT MAX ("+ nomcle +") FROM " + nomtable;
            maCommandeRequete.CommandText = maRequete; // envoie de la requête
            // execution de la requête, la commande executeScalar renvoie un string
            cle = Convert.ToInt32(maCommandeRequete.ExecuteScalar()) +1;
            // on renvoie la clé possible
            return cle;
        }
    }
}