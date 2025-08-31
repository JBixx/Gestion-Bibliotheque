namespace Gestion_Bibliotheque
{
    partial class EmprunterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmprunterForm));
            this.cbMembre = new System.Windows.Forms.ComboBox();
            this.cbLivre = new System.Windows.Forms.ComboBox();
            this.dpRetour = new System.Windows.Forms.DateTimePicker();
            this.btnEmprunter = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // cbMembre
            // 
            this.cbMembre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.cbMembre.FormattingEnabled = true;
            this.cbMembre.Location = new System.Drawing.Point(127, 154);
            this.cbMembre.Name = "cbMembre";
            this.cbMembre.Size = new System.Drawing.Size(238, 28);
            this.cbMembre.TabIndex = 0;
            this.cbMembre.SelectedIndexChanged += new System.EventHandler(this.cbMembre_SelectedIndexChanged);
            // 
            // cbLivre
            // 
            this.cbLivre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.cbLivre.FormattingEnabled = true;
            this.cbLivre.Location = new System.Drawing.Point(127, 230);
            this.cbLivre.Name = "cbLivre";
            this.cbLivre.Size = new System.Drawing.Size(238, 28);
            this.cbLivre.TabIndex = 1;
            // 
            // dpRetour
            // 
            this.dpRetour.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.dpRetour.Location = new System.Drawing.Point(127, 302);
            this.dpRetour.Name = "dpRetour";
            this.dpRetour.Size = new System.Drawing.Size(238, 24);
            this.dpRetour.TabIndex = 2;
            // 
            // btnEmprunter
            // 
            this.btnEmprunter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.btnEmprunter.Location = new System.Drawing.Point(170, 375);
            this.btnEmprunter.Name = "btnEmprunter";
            this.btnEmprunter.Size = new System.Drawing.Size(107, 37);
            this.btnEmprunter.TabIndex = 3;
            this.btnEmprunter.Text = "Enregistrer";
            this.btnEmprunter.UseVisualStyleBackColor = true;
            this.btnEmprunter.Click += new System.EventHandler(this.btnEmprunter_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.25F);
            this.label1.Location = new System.Drawing.Point(58, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(331, 44);
            this.label1.TabIndex = 4;
            this.label1.Text = "Emprunter un livre";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label2.Location = new System.Drawing.Point(36, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Membre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label3.Location = new System.Drawing.Point(36, 238);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Livre";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label4.Location = new System.Drawing.Point(21, 306);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Date Retour";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cbMembre);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.cbLivre);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dpRetour);
            this.panel1.Controls.Add(this.btnEmprunter);
            this.panel1.Location = new System.Drawing.Point(419, 65);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(413, 467);
            this.panel1.TabIndex = 8;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-15, 45);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(420, 515);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // EmprunterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(844, 594);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panel1);
            this.Name = "EmprunterForm";
            this.Text = "EmprunterForm";
            this.Load += new System.EventHandler(this.EmprunterForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbMembre;
        private System.Windows.Forms.ComboBox cbLivre;
        private System.Windows.Forms.DateTimePicker dpRetour;
        private System.Windows.Forms.Button btnEmprunter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}