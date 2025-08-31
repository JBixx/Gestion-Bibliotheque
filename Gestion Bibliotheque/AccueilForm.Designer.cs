namespace Gestion_Bibliotheque
{
    partial class AccueilForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccueilForm));
            this.lblBienvenue = new System.Windows.Forms.Label();
            this.lblTotalMembres = new System.Windows.Forms.Label();
            this.lblTotalLivres = new System.Windows.Forms.Label();
            this.lblTotalEmprunts = new System.Windows.Forms.Label();
            this.btnAjouterMembre = new System.Windows.Forms.Button();
            this.btnListeMembre = new System.Windows.Forms.Button();
            this.btnAjouterLivre = new System.Windows.Forms.Button();
            this.btnListeEmprunts = new System.Windows.Forms.Button();
            this.btnEmprunter = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.chartEmprunts = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.lblTotalLivres2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.lblTotalMembres2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.lblTotalEmprunts2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.chartEmprunts)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBienvenue
            // 
            this.lblBienvenue.AutoSize = true;
            this.lblBienvenue.Font = new System.Drawing.Font("Mongolian Baiti", 18.25F);
            this.lblBienvenue.Location = new System.Drawing.Point(356, 154);
            this.lblBienvenue.Name = "lblBienvenue";
            this.lblBienvenue.Size = new System.Drawing.Size(223, 26);
            this.lblBienvenue.TabIndex = 0;
            this.lblBienvenue.Text = "Soyez les Bienvenue";
            this.lblBienvenue.Click += new System.EventHandler(this.lblBienvenue_Click);
            // 
            // lblTotalMembres
            // 
            this.lblTotalMembres.AutoSize = true;
            this.lblTotalMembres.Location = new System.Drawing.Point(39, 35);
            this.lblTotalMembres.Name = "lblTotalMembres";
            this.lblTotalMembres.Size = new System.Drawing.Size(0, 13);
            this.lblTotalMembres.TabIndex = 1;
            // 
            // lblTotalLivres
            // 
            this.lblTotalLivres.AutoSize = true;
            this.lblTotalLivres.Location = new System.Drawing.Point(23, 36);
            this.lblTotalLivres.Name = "lblTotalLivres";
            this.lblTotalLivres.Size = new System.Drawing.Size(0, 13);
            this.lblTotalLivres.TabIndex = 2;
            // 
            // lblTotalEmprunts
            // 
            this.lblTotalEmprunts.AutoSize = true;
            this.lblTotalEmprunts.Location = new System.Drawing.Point(27, 32);
            this.lblTotalEmprunts.Name = "lblTotalEmprunts";
            this.lblTotalEmprunts.Size = new System.Drawing.Size(0, 13);
            this.lblTotalEmprunts.TabIndex = 3;
            // 
            // btnAjouterMembre
            // 
            this.btnAjouterMembre.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnAjouterMembre.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.05F);
            this.btnAjouterMembre.Location = new System.Drawing.Point(0, 50);
            this.btnAjouterMembre.Name = "btnAjouterMembre";
            this.btnAjouterMembre.Size = new System.Drawing.Size(173, 49);
            this.btnAjouterMembre.TabIndex = 4;
            this.btnAjouterMembre.Text = "Ajouter un Membre";
            this.btnAjouterMembre.UseVisualStyleBackColor = false;
            this.btnAjouterMembre.Click += new System.EventHandler(this.btnAjouterMembre_Click);
            // 
            // btnListeMembre
            // 
            this.btnListeMembre.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnListeMembre.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.05F);
            this.btnListeMembre.Location = new System.Drawing.Point(1, 333);
            this.btnListeMembre.Name = "btnListeMembre";
            this.btnListeMembre.Size = new System.Drawing.Size(172, 49);
            this.btnListeMembre.TabIndex = 5;
            this.btnListeMembre.Text = "Liste des Membres";
            this.btnListeMembre.UseVisualStyleBackColor = false;
            this.btnListeMembre.Click += new System.EventHandler(this.btnVoirParCategorie_Click);
            // 
            // btnAjouterLivre
            // 
            this.btnAjouterLivre.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnAjouterLivre.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.25F);
            this.btnAjouterLivre.Location = new System.Drawing.Point(1, 240);
            this.btnAjouterLivre.Name = "btnAjouterLivre";
            this.btnAjouterLivre.Size = new System.Drawing.Size(172, 49);
            this.btnAjouterLivre.TabIndex = 6;
            this.btnAjouterLivre.Text = "Ajouter un Livre";
            this.btnAjouterLivre.UseVisualStyleBackColor = false;
            this.btnAjouterLivre.Click += new System.EventHandler(this.btnAjouterLivre_Click);
            // 
            // btnListeEmprunts
            // 
            this.btnListeEmprunts.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnListeEmprunts.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.55F);
            this.btnListeEmprunts.Location = new System.Drawing.Point(1, 437);
            this.btnListeEmprunts.Name = "btnListeEmprunts";
            this.btnListeEmprunts.Size = new System.Drawing.Size(172, 47);
            this.btnListeEmprunts.TabIndex = 7;
            this.btnListeEmprunts.Text = "Liste d\'Emprunt";
            this.btnListeEmprunts.UseVisualStyleBackColor = false;
            this.btnListeEmprunts.Click += new System.EventHandler(this.btnListeEmprunts_Click);
            // 
            // btnEmprunter
            // 
            this.btnEmprunter.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnEmprunter.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.75F);
            this.btnEmprunter.Location = new System.Drawing.Point(0, 141);
            this.btnEmprunter.Name = "btnEmprunter";
            this.btnEmprunter.Size = new System.Drawing.Size(173, 52);
            this.btnEmprunter.TabIndex = 8;
            this.btnEmprunter.Text = "Nouvelle emprunt";
            this.btnEmprunter.UseVisualStyleBackColor = false;
            this.btnEmprunter.Click += new System.EventHandler(this.btnEmprunter_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 32.75F);
            this.label1.Location = new System.Drawing.Point(81, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(212, 46);
            this.label1.TabIndex = 9;
            this.label1.Text = "Dashboard";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Albertus MT", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(59, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 25);
            this.label2.TabIndex = 10;
            this.label2.Text = "Total Livre";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // chartEmprunts
            // 
            chartArea1.Name = "ChartArea1";
            this.chartEmprunts.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartEmprunts.Legends.Add(legend1);
            this.chartEmprunts.Location = new System.Drawing.Point(229, 374);
            this.chartEmprunts.Name = "chartEmprunts";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartEmprunts.Series.Add(series1);
            this.chartEmprunts.Size = new System.Drawing.Size(639, 288);
            this.chartEmprunts.TabIndex = 13;
            this.chartEmprunts.Text = "chart1";
            this.chartEmprunts.Click += new System.EventHandler(this.chartEmprunts_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DodgerBlue;
            this.panel1.Controls.Add(this.pictureBox3);
            this.panel1.Controls.Add(this.lblTotalLivres2);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(214, 227);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(201, 100);
            this.panel1.TabIndex = 14;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(0, 3);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(61, 30);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 11;
            this.pictureBox3.TabStop = false;
            // 
            // lblTotalLivres2
            // 
            this.lblTotalLivres2.AutoSize = true;
            this.lblTotalLivres2.Font = new System.Drawing.Font("Albertus MT", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalLivres2.Location = new System.Drawing.Point(71, 48);
            this.lblTotalLivres2.Name = "lblTotalLivres2";
            this.lblTotalLivres2.Size = new System.Drawing.Size(88, 33);
            this.lblTotalLivres2.TabIndex = 0;
            this.lblTotalLivres2.Text = "label5";
            this.lblTotalLivres2.Click += new System.EventHandler(this.lblTotalLivres2_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LimeGreen;
            this.panel2.Controls.Add(this.pictureBox4);
            this.panel2.Controls.Add(this.lblTotalMembres2);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(457, 227);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(206, 100);
            this.panel2.TabIndex = 15;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(0, 3);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(61, 30);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 13;
            this.pictureBox4.TabStop = false;
            // 
            // lblTotalMembres2
            // 
            this.lblTotalMembres2.AutoSize = true;
            this.lblTotalMembres2.Font = new System.Drawing.Font("Albertus MT", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalMembres2.Location = new System.Drawing.Point(67, 49);
            this.lblTotalMembres2.Name = "lblTotalMembres2";
            this.lblTotalMembres2.Size = new System.Drawing.Size(88, 33);
            this.lblTotalMembres2.TabIndex = 12;
            this.lblTotalMembres2.Text = "label5";
            this.lblTotalMembres2.Click += new System.EventHandler(this.lblTotalMembres2_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Albertus MT", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(57, 6);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(146, 25);
            this.label5.TabIndex = 11;
            this.label5.Text = "Total Membres";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Yellow;
            this.panel3.Controls.Add(this.pictureBox5);
            this.panel3.Controls.Add(this.lblTotalEmprunts2);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Location = new System.Drawing.Point(704, 227);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(209, 100);
            this.panel3.TabIndex = 15;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(-9, 3);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(61, 30);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 14;
            this.pictureBox5.TabStop = false;
            this.pictureBox5.Click += new System.EventHandler(this.pictureBox5_Click);
            // 
            // lblTotalEmprunts2
            // 
            this.lblTotalEmprunts2.AutoSize = true;
            this.lblTotalEmprunts2.Font = new System.Drawing.Font("Albertus MT", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalEmprunts2.Location = new System.Drawing.Point(76, 55);
            this.lblTotalEmprunts2.Name = "lblTotalEmprunts2";
            this.lblTotalEmprunts2.Size = new System.Drawing.Size(88, 33);
            this.lblTotalEmprunts2.TabIndex = 13;
            this.lblTotalEmprunts2.Text = "label5";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Albertus MT", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(47, 6);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(151, 25);
            this.label6.TabIndex = 12;
            this.label6.Text = "Total Emprunts";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panel4.Controls.Add(this.pictureBox2);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Location = new System.Drawing.Point(183, 21);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(684, 91);
            this.panel4.TabIndex = 16;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(14, 22);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(61, 43);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 10;
            this.pictureBox2.TabStop = false;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.SkyBlue;
            this.panel5.Controls.Add(this.btnAjouterMembre);
            this.panel5.Controls.Add(this.btnEmprunter);
            this.panel5.Controls.Add(this.btnAjouterLivre);
            this.panel5.Controls.Add(this.btnListeMembre);
            this.panel5.Controls.Add(this.btnListeEmprunts);
            this.panel5.Location = new System.Drawing.Point(1, 134);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(173, 542);
            this.panel5.TabIndex = 17;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-8, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(182, 128);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // AccueilForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(925, 674);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblBienvenue);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.chartEmprunts);
            this.Controls.Add(this.lblTotalEmprunts);
            this.Controls.Add(this.lblTotalLivres);
            this.Controls.Add(this.lblTotalMembres);
            this.Name = "AccueilForm";
            this.Text = "AccueilForm";
            this.Load += new System.EventHandler(this.AccueilForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartEmprunts)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBienvenue;
        private System.Windows.Forms.Label lblTotalMembres;
        private System.Windows.Forms.Label lblTotalLivres;
        private System.Windows.Forms.Label lblTotalEmprunts;
        private System.Windows.Forms.Button btnAjouterMembre;
        private System.Windows.Forms.Button btnListeMembre;
        private System.Windows.Forms.Button btnAjouterLivre;
        private System.Windows.Forms.Button btnListeEmprunts;
        private System.Windows.Forms.Button btnEmprunter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEmprunts;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lblTotalLivres2;
        private System.Windows.Forms.Label lblTotalMembres2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblTotalEmprunts2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
    }
}