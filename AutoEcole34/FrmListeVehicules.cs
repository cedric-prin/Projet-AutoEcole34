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
    public partial class FrmListeVehicules : Form
    {
        public FrmListeVehicules()
        {
            InitializeComponent();
        }

        private void FrmListeVehicules_Load(object sender, EventArgs e)
        {
            // TODO: cette ligne de code charge les données dans la table 'sIO1_AutoEcole_PrinDataSet.Vehicule'. Vous pouvez la déplacer ou la supprimer selon les besoins.
            this.vehiculeTableAdapter.Fill(this.sIO1_AutoEcole_PrinDataSet.Vehicule);
            this.Left = 0;
            this.Top = 0;
        }

        private void DGListeVehicules_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                vehiculeBindingSource.EndEdit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                vehiculeBindingSource.CancelEdit();
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            try
            {
                this.vehiculeTableAdapter.Update(sIO1_AutoEcole_PrinDataSet.Vehicule);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            sIO1_AutoEcole_PrinDataSet.Vehicule.RejectChanges();
        }

        private void btnquitter_Click(object sender, EventArgs e)
        {
            this.Hide();
            DGListeVehicules.DataSource = null;
            DGListeVehicules.Rows.Clear();
            DGListeVehicules.Refresh();
        }
    }
}
