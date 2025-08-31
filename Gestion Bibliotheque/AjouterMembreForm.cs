using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace Gestion_Bibliotheque
{
    public partial class AjouterMembreForm : Form
    {
        string connectionString = "User Id=biblio;Password=biblio123;Data Source=localhost:1521/XE;";

        public AjouterMembreForm()
        {
            InitializeComponent();
        }

        private void btnEnregistrer2_Click(object sender, EventArgs e)
        {
           
        }

        private void btnEnregistrer2_Click_1(object sender, EventArgs e)
        {
            string nom = textNom.Text.Trim();
            string email = textEmail.Text.Trim();
            string telephone = textTelephone.Text.Trim();

            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Nom et Email sont obligatoires.");
                return;
            }

            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    string query = "INSERT INTO MEMBRES (nom, email, telephone) VALUES (:nom, :email, :tel)";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add("nom", nom);
                        cmd.Parameters.Add("email", email);
                        cmd.Parameters.Add("tel", telephone);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Membre ajouté avec succès !");
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur Oracle : " + ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
