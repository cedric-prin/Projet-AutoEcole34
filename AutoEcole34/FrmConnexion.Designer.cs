namespace AutoEcole34
{
    partial class FrmConnexion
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
            this.lblConnexion = new System.Windows.Forms.Label();
            this.lblServeur = new System.Windows.Forms.Label();
            this.lblBDD = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblMDP = new System.Windows.Forms.Label();
            this.checkBoxAuthentification = new System.Windows.Forms.CheckBox();
            this.btnConnexion = new System.Windows.Forms.Button();
            this.textBoxServeur = new System.Windows.Forms.TextBox();
            this.textBoxLogin = new System.Windows.Forms.TextBox();
            this.textBoxBDD = new System.Windows.Forms.TextBox();
            this.textBoxMDP = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblConnexion
            // 
            this.lblConnexion.AutoSize = true;
            this.lblConnexion.Location = new System.Drawing.Point(149, 49);
            this.lblConnexion.Name = "lblConnexion";
            this.lblConnexion.Size = new System.Drawing.Size(165, 13);
            this.lblConnexion.TabIndex = 0;
            this.lblConnexion.Text = "Connexion à la Base de Données";
            // 
            // lblServeur
            // 
            this.lblServeur.AutoSize = true;
            this.lblServeur.Location = new System.Drawing.Point(53, 110);
            this.lblServeur.Name = "lblServeur";
            this.lblServeur.Size = new System.Drawing.Size(84, 13);
            this.lblServeur.TabIndex = 1;
            this.lblServeur.Text = "Nom du Serveur";
            // 
            // lblBDD
            // 
            this.lblBDD.AutoSize = true;
            this.lblBDD.Location = new System.Drawing.Point(53, 152);
            this.lblBDD.Name = "lblBDD";
            this.lblBDD.Size = new System.Drawing.Size(81, 13);
            this.lblBDD.TabIndex = 2;
            this.lblBDD.Text = "Nom de la BDD";
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(53, 227);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(33, 13);
            this.lblLogin.TabIndex = 3;
            this.lblLogin.Text = "Login";
            // 
            // lblMDP
            // 
            this.lblMDP.AutoSize = true;
            this.lblMDP.Location = new System.Drawing.Point(53, 264);
            this.lblMDP.Name = "lblMDP";
            this.lblMDP.Size = new System.Drawing.Size(72, 13);
            this.lblMDP.TabIndex = 4;
            this.lblMDP.Text = "Mot de Passe";
            // 
            // checkBoxAuthentification
            // 
            this.checkBoxAuthentification.AutoSize = true;
            this.checkBoxAuthentification.Location = new System.Drawing.Point(56, 187);
            this.checkBoxAuthentification.Name = "checkBoxAuthentification";
            this.checkBoxAuthentification.Size = new System.Drawing.Size(146, 17);
            this.checkBoxAuthentification.TabIndex = 5;
            this.checkBoxAuthentification.Text = "Authentification Windows";
            this.checkBoxAuthentification.UseVisualStyleBackColor = true;
            // 
            // btnConnexion
            // 
            this.btnConnexion.Location = new System.Drawing.Point(133, 300);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new System.Drawing.Size(152, 23);
            this.btnConnexion.TabIndex = 6;
            this.btnConnexion.Text = "Connexion";
            this.btnConnexion.UseVisualStyleBackColor = true;
            this.btnConnexion.Click += new System.EventHandler(this.btnConnexion_Click);
            // 
            // textBoxServeur
            // 
            this.textBoxServeur.Location = new System.Drawing.Point(214, 103);
            this.textBoxServeur.Name = "textBoxServeur";
            this.textBoxServeur.Size = new System.Drawing.Size(100, 20);
            this.textBoxServeur.TabIndex = 7;
            this.textBoxServeur.Text = "S143P20";
            // 
            // textBoxLogin
            // 
            this.textBoxLogin.Location = new System.Drawing.Point(214, 224);
            this.textBoxLogin.Name = "textBoxLogin";
            this.textBoxLogin.Size = new System.Drawing.Size(100, 20);
            this.textBoxLogin.TabIndex = 8;
            this.textBoxLogin.Text = "sa";
            // 
            // textBoxBDD
            // 
            this.textBoxBDD.Location = new System.Drawing.Point(214, 145);
            this.textBoxBDD.Name = "textBoxBDD";
            this.textBoxBDD.Size = new System.Drawing.Size(100, 20);
            this.textBoxBDD.TabIndex = 9;
            this.textBoxBDD.Text = "SIO1_AutoEcole_Prin";
            // 
            // textBoxMDP
            // 
            this.textBoxMDP.Location = new System.Drawing.Point(214, 257);
            this.textBoxMDP.Name = "textBoxMDP";
            this.textBoxMDP.Size = new System.Drawing.Size(100, 20);
            this.textBoxMDP.TabIndex = 10;
            this.textBoxMDP.Text = "samb34410";
            // 
            // FrmConnexion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(568, 327);
            this.Controls.Add(this.textBoxMDP);
            this.Controls.Add(this.textBoxBDD);
            this.Controls.Add(this.textBoxLogin);
            this.Controls.Add(this.textBoxServeur);
            this.Controls.Add(this.btnConnexion);
            this.Controls.Add(this.checkBoxAuthentification);
            this.Controls.Add(this.lblMDP);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.lblBDD);
            this.Controls.Add(this.lblServeur);
            this.Controls.Add(this.lblConnexion);
            this.Name = "FrmConnexion";
            this.Text = "FrmConnexion";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblConnexion;
        private System.Windows.Forms.Label lblServeur;
        private System.Windows.Forms.Label lblBDD;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblMDP;
        private System.Windows.Forms.CheckBox checkBoxAuthentification;
        private System.Windows.Forms.Button btnConnexion;
        private System.Windows.Forms.TextBox textBoxServeur;
        private System.Windows.Forms.TextBox textBoxLogin;
        private System.Windows.Forms.TextBox textBoxBDD;
        private System.Windows.Forms.TextBox textBoxMDP;
    }
}