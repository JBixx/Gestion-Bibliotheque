namespace Gestion_Bibliotheque
{
    partial class AjouterLivreForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AjouterLivreForm));
            this.textTitre = new System.Windows.Forms.TextBox();
            this.textAuteur = new System.Windows.Forms.TextBox();
            this.textCategorie = new System.Windows.Forms.TextBox();
            this.numQuantite = new System.Windows.Forms.NumericUpDown();
            this.btnAjouterLivre = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantite)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // textTitre
            // 
            this.textTitre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.textTitre.Location = new System.Drawing.Point(114, 127);
            this.textTitre.Name = "textTitre";
            this.textTitre.Size = new System.Drawing.Size(230, 26);
            this.textTitre.TabIndex = 0;
            // 
            // textAuteur
            // 
            this.textAuteur.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.textAuteur.Location = new System.Drawing.Point(114, 191);
            this.textAuteur.Name = "textAuteur";
            this.textAuteur.Size = new System.Drawing.Size(230, 26);
            this.textAuteur.TabIndex = 1;
            // 
            // textCategorie
            // 
            this.textCategorie.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.textCategorie.Location = new System.Drawing.Point(114, 256);
            this.textCategorie.Name = "textCategorie";
            this.textCategorie.Size = new System.Drawing.Size(230, 26);
            this.textCategorie.TabIndex = 2;
            // 
            // numQuantite
            // 
            this.numQuantite.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.numQuantite.Location = new System.Drawing.Point(114, 315);
            this.numQuantite.Name = "numQuantite";
            this.numQuantite.Size = new System.Drawing.Size(230, 26);
            this.numQuantite.TabIndex = 3;
            // 
            // btnAjouterLivre
            // 
            this.btnAjouterLivre.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.25F);
            this.btnAjouterLivre.Location = new System.Drawing.Point(177, 385);
            this.btnAjouterLivre.Name = "btnAjouterLivre";
            this.btnAjouterLivre.Size = new System.Drawing.Size(104, 46);
            this.btnAjouterLivre.TabIndex = 4;
            this.btnAjouterLivre.Text = "Ajouter";
            this.btnAjouterLivre.UseVisualStyleBackColor = true;
            this.btnAjouterLivre.Click += new System.EventHandler(this.btnAjouterLivre_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.25F);
            this.label1.Location = new System.Drawing.Point(82, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 44);
            this.label1.TabIndex = 5;
            this.label1.Text = "Ajouter un livre";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label2.Location = new System.Drawing.Point(38, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Titre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label3.Location = new System.Drawing.Point(38, 198);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "Auteur";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label4.Location = new System.Drawing.Point(15, 256);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Categorie";
            this.label4.Click += new System.EventHandler(this.Textbox_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label5.Location = new System.Drawing.Point(24, 321);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 20);
            this.label5.TabIndex = 9;
            this.label5.Text = "Quantité";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.textTitre);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.textAuteur);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.textCategorie);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.numQuantite);
            this.panel1.Controls.Add(this.btnAjouterLivre);
            this.panel1.Location = new System.Drawing.Point(405, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(406, 471);
            this.panel1.TabIndex = 10;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-37, -6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(451, 523);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // AjouterLivreForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(823, 511);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panel1);
            this.Name = "AjouterLivreForm";
            this.Text = "AjouterLivreForm";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantite)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox textTitre;
        private System.Windows.Forms.TextBox textAuteur;
        private System.Windows.Forms.TextBox textCategorie;
        private System.Windows.Forms.NumericUpDown numQuantite;
        private System.Windows.Forms.Button btnAjouterLivre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}