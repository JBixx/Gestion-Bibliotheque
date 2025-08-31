using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Gestion_Bibliotheque
{
    public partial class AjouterLivreForm : Form
    {
        string connectionString = "User Id=biblio;Password=biblio123;Data Source=localhost:1521/XE;";
        public AjouterLivreForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Textbox_Click(object sender, EventArgs e)
        {

        }

        private void btnAjouterLivre_Click(object sender, EventArgs e)
        {
            {
                string titre = textTitre.Text.Trim();
                string auteur = textAuteur.Text.Trim();
                string categorie = textCategorie.Text.Trim();                 //.Trim() enlève les espaces inutiles au début et à la fin
                int quantite = (int)numQuantite.Value;

                if (string.IsNullOrEmpty(titre))                              // Verifie si le titre est vide ou nul
                {
                    MessageBox.Show("Le titre du livre est requis.");
                    return;
                }

                try
                {
                    using (OracleConnection con = new OracleConnection(connectionString))  //using = ouvre la connexion et la ferme automatiquement à la fin du bloc 
                    {
                        con.Open();
                        string query = "INSERT INTO lIVRES (titre, auteur, categorie, quantite, disponible) VALUES (:titre, :auteur, :categorie, :quantite, :dispo)";
                        using (OracleCommand cmd = new OracleCommand(query, con))
                        {
                            cmd.Parameters.Add("titre", titre);                 // cmd OracleCommand	Représente la commande SQL que tu veux exécuter
                            cmd.Parameters.Add("auteur", auteur);
                            cmd.Parameters.Add("categorie", categorie);
                            cmd.Parameters.Add("quantite", quantite);
                            cmd.Parameters.Add("dispo", quantite);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Livre ajouté !");
                            this.Close();                                   // this represente la fenetre active
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur Oracle : " + ex.Message);
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
