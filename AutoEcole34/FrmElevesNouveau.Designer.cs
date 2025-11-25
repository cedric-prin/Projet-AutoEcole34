namespace AutoEcole34
{
    partial class FrmElevesNouveau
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
            this.lblInscription = new System.Windows.Forms.Label();
            this.lblNom = new System.Windows.Forms.Label();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.lblAdresse = new System.Windows.Forms.Label();
            this.lblCP = new System.Windows.Forms.Label();
            this.lblForfait = new System.Windows.Forms.Label();
            this.btnInscription = new System.Windows.Forms.Button();
            this.txtBoxNom = new System.Windows.Forms.TextBox();
            this.txtBoxPrenom = new System.Windows.Forms.TextBox();
            this.txtBoxAdresse = new System.Windows.Forms.TextBox();
            this.txtBoxCP = new System.Windows.Forms.TextBox();
            this.comboBoxForfait = new System.Windows.Forms.ComboBox();
            this.lblVille = new System.Windows.Forms.Label();
            this.txtBoxVille = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblInscription
            // 
            this.lblInscription.AutoSize = true;
            this.lblInscription.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInscription.ForeColor = System.Drawing.Color.DarkRed;
            this.lblInscription.Location = new System.Drawing.Point(54, 51);
            this.lblInscription.Name = "lblInscription";
            this.lblInscription.Size = new System.Drawing.Size(279, 24);
            this.lblInscription.TabIndex = 0;
            this.lblInscription.Text = "Inscription d\'un nouvel élève";
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(55, 110);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(35, 13);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "Nom :";
            // 
            // lblPrenom
            // 
            this.lblPrenom.AutoSize = true;
            this.lblPrenom.Location = new System.Drawing.Point(55, 145);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(49, 13);
            this.lblPrenom.TabIndex = 2;
            this.lblPrenom.Text = "Prénom :";
            // 
            // lblAdresse
            // 
            this.lblAdresse.AutoSize = true;
            this.lblAdresse.Location = new System.Drawing.Point(55, 183);
            this.lblAdresse.Name = "lblAdresse";
            this.lblAdresse.Size = new System.Drawing.Size(51, 13);
            this.lblAdresse.TabIndex = 3;
            this.lblAdresse.Text = "Adresse :";
            // 
            // lblCP
            // 
            this.lblCP.AutoSize = true;
            this.lblCP.Location = new System.Drawing.Point(55, 219);
            this.lblCP.Name = "lblCP";
            this.lblCP.Size = new System.Drawing.Size(70, 13);
            this.lblCP.TabIndex = 4;
            this.lblCP.Text = "Code Postal :";
            // 
            // lblForfait
            // 
            this.lblForfait.AutoSize = true;
            this.lblForfait.Location = new System.Drawing.Point(55, 277);
            this.lblForfait.Name = "lblForfait";
            this.lblForfait.Size = new System.Drawing.Size(79, 13);
            this.lblForfait.TabIndex = 5;
            this.lblForfait.Text = "Forfait Horaire :";
            // 
            // btnInscription
            // 
            this.btnInscription.Location = new System.Drawing.Point(113, 312);
            this.btnInscription.Name = "btnInscription";
            this.btnInscription.Size = new System.Drawing.Size(163, 29);
            this.btnInscription.TabIndex = 6;
            this.btnInscription.Text = "Inscription";
            this.btnInscription.UseVisualStyleBackColor = true;
            this.btnInscription.Click += new System.EventHandler(this.btnInscription_Click);
            // 
            // txtBoxNom
            // 
            this.txtBoxNom.Location = new System.Drawing.Point(182, 107);
            this.txtBoxNom.Name = "txtBoxNom";
            this.txtBoxNom.Size = new System.Drawing.Size(126, 20);
            this.txtBoxNom.TabIndex = 7;
            // 
            // txtBoxPrenom
            // 
            this.txtBoxPrenom.Location = new System.Drawing.Point(182, 145);
            this.txtBoxPrenom.Name = "txtBoxPrenom";
            this.txtBoxPrenom.Size = new System.Drawing.Size(126, 20);
            this.txtBoxPrenom.TabIndex = 8;
            // 
            // txtBoxAdresse
            // 
            this.txtBoxAdresse.Location = new System.Drawing.Point(182, 183);
            this.txtBoxAdresse.Name = "txtBoxAdresse";
            this.txtBoxAdresse.Size = new System.Drawing.Size(126, 20);
            this.txtBoxAdresse.TabIndex = 9;
            // 
            // txtBoxCP
            // 
            this.txtBoxCP.Location = new System.Drawing.Point(182, 219);
            this.txtBoxCP.Name = "txtBoxCP";
            this.txtBoxCP.Size = new System.Drawing.Size(126, 20);
            this.txtBoxCP.TabIndex = 10;
            // 
            // comboBoxForfait
            // 
            this.comboBoxForfait.FormattingEnabled = true;
            this.comboBoxForfait.Items.AddRange(new object[] {
            "15",
            "20",
            "25",
            "30",
            "40",
            "50"});
            this.comboBoxForfait.Location = new System.Drawing.Point(182, 274);
            this.comboBoxForfait.Name = "comboBoxForfait";
            this.comboBoxForfait.Size = new System.Drawing.Size(94, 21);
            this.comboBoxForfait.TabIndex = 11;
            // 
            // lblVille
            // 
            this.lblVille.AutoSize = true;
            this.lblVille.Location = new System.Drawing.Point(55, 247);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(26, 13);
            this.lblVille.TabIndex = 12;
            this.lblVille.Text = "Ville";
            // 
            // txtBoxVille
            // 
            this.txtBoxVille.Location = new System.Drawing.Point(182, 247);
            this.txtBoxVille.Name = "txtBoxVille";
            this.txtBoxVille.Size = new System.Drawing.Size(126, 20);
            this.txtBoxVille.TabIndex = 13;
            // 
            // FrmElevesNouveau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(393, 353);
            this.Controls.Add(this.txtBoxVille);
            this.Controls.Add(this.lblVille);
            this.Controls.Add(this.comboBoxForfait);
            this.Controls.Add(this.txtBoxCP);
            this.Controls.Add(this.txtBoxAdresse);
            this.Controls.Add(this.txtBoxPrenom);
            this.Controls.Add(this.txtBoxNom);
            this.Controls.Add(this.btnInscription);
            this.Controls.Add(this.lblForfait);
            this.Controls.Add(this.lblCP);
            this.Controls.Add(this.lblAdresse);
            this.Controls.Add(this.lblPrenom);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.lblInscription);
            this.Name = "FrmElevesNouveau";
            this.Text = "Nouvel Elève";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInscription;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.Label lblAdresse;
        private System.Windows.Forms.Label lblCP;
        private System.Windows.Forms.Label lblForfait;
        private System.Windows.Forms.Button btnInscription;
        private System.Windows.Forms.TextBox txtBoxNom;
        private System.Windows.Forms.TextBox txtBoxPrenom;
        private System.Windows.Forms.TextBox txtBoxAdresse;
        private System.Windows.Forms.TextBox txtBoxCP;
        private System.Windows.Forms.ComboBox comboBoxForfait;
        private System.Windows.Forms.Label lblVille;
        private System.Windows.Forms.TextBox txtBoxVille;
    }
}