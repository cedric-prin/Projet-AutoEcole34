namespace AutoEcole34
{
    partial class FrmListeVehicules
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.DGListeVehicules = new System.Windows.Forms.DataGridView();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.sIO1_AutoEcole_PrinDataSet = new AutoEcole34.SIO1_AutoEcole_PrinDataSet();
            this.vehiculeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.vehiculeTableAdapter = new AutoEcole34.SIO1_AutoEcole_PrinDataSetTableAdapters.VehiculeTableAdapter();
            this.numImmaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.modeleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.couleurDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnquitter = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DGListeVehicules)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sIO1_AutoEcole_PrinDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehiculeBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // DGListeVehicules
            // 
            this.DGListeVehicules.AutoGenerateColumns = false;
            this.DGListeVehicules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGListeVehicules.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.numImmaDataGridViewTextBoxColumn,
            this.modeleDataGridViewTextBoxColumn,
            this.couleurDataGridViewTextBoxColumn});
            this.DGListeVehicules.DataSource = this.vehiculeBindingSource;
            this.DGListeVehicules.Location = new System.Drawing.Point(94, 56);
            this.DGListeVehicules.Name = "DGListeVehicules";
            this.DGListeVehicules.RowHeadersWidth = 20;
            this.DGListeVehicules.Size = new System.Drawing.Size(322, 125);
            this.DGListeVehicules.TabIndex = 0;
            this.DGListeVehicules.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGListeVehicules_CellContentClick);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Location = new System.Drawing.Point(112, 208);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(118, 31);
            this.btnEnregistrer.TabIndex = 1;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new System.Drawing.Point(277, 208);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(118, 31);
            this.btnAnnuler.TabIndex = 2;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // sIO1_AutoEcole_PrinDataSet
            // 
            this.sIO1_AutoEcole_PrinDataSet.DataSetName = "SIO1_AutoEcole_PrinDataSet";
            this.sIO1_AutoEcole_PrinDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // vehiculeBindingSource
            // 
            this.vehiculeBindingSource.DataMember = "Vehicule";
            this.vehiculeBindingSource.DataSource = this.sIO1_AutoEcole_PrinDataSet;
            // 
            // vehiculeTableAdapter
            // 
            this.vehiculeTableAdapter.ClearBeforeFill = true;
            // 
            // numImmaDataGridViewTextBoxColumn
            // 
            this.numImmaDataGridViewTextBoxColumn.DataPropertyName = "immatriculation";
            this.numImmaDataGridViewTextBoxColumn.HeaderText = "immatriculation";
            this.numImmaDataGridViewTextBoxColumn.Name = "numImmaDataGridViewTextBoxColumn";
            // 
            // modeleDataGridViewTextBoxColumn
            // 
            this.modeleDataGridViewTextBoxColumn.DataPropertyName = "modele";
            this.modeleDataGridViewTextBoxColumn.HeaderText = "modele";
            this.modeleDataGridViewTextBoxColumn.Name = "modeleDataGridViewTextBoxColumn";
            // 
            // couleurDataGridViewTextBoxColumn
            // 
            this.couleurDataGridViewTextBoxColumn.DataPropertyName = "couleur";
            this.couleurDataGridViewTextBoxColumn.HeaderText = "couleur";
            this.couleurDataGridViewTextBoxColumn.Name = "couleurDataGridViewTextBoxColumn";
            // 
            // btnquitter
            // 
            this.btnquitter.BackColor = System.Drawing.Color.Red;
            this.btnquitter.Location = new System.Drawing.Point(461, 249);
            this.btnquitter.Name = "btnquitter";
            this.btnquitter.Size = new System.Drawing.Size(46, 31);
            this.btnquitter.TabIndex = 3;
            this.btnquitter.Text = "Quitter";
            this.btnquitter.UseVisualStyleBackColor = false;
            this.btnquitter.Click += new System.EventHandler(this.btnquitter_Click);
            // 
            // FrmListeVehicules
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(519, 292);
            this.Controls.Add(this.btnquitter);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnEnregistrer);
            this.Controls.Add(this.DGListeVehicules);
            this.Name = "FrmListeVehicules";
            this.Text = "Liste des Vehicules";
            this.Load += new System.EventHandler(this.FrmListeVehicules_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGListeVehicules)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sIO1_AutoEcole_PrinDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehiculeBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DGListeVehicules;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnAnnuler;
        private SIO1_AutoEcole_PrinDataSet sIO1_AutoEcole_PrinDataSet;
        private System.Windows.Forms.BindingSource vehiculeBindingSource;
        private SIO1_AutoEcole_PrinDataSetTableAdapters.VehiculeTableAdapter vehiculeTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn numImmaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn modeleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn couleurDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btnquitter;
    }
}