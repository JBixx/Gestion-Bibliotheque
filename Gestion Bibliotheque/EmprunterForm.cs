using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace Gestion_Bibliotheque
{
    public partial class EmprunterForm : Form
    {
        string connectionString = "User Id=biblio;Password=biblio123;Data Source=localhost:1521/XE;";

        public EmprunterForm()
        {
            InitializeComponent();
            ChargerMembres();
            ChargerLivresDisponibles();
        }

        private void ChargerMembres()
        {
            using (OracleConnection con = new OracleConnection(connectionString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT id, nom FROM membres", con);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cbMembre.DataSource = dt;
                cbMembre.DisplayMember = "nom";
                cbMembre.ValueMe_umber = "id";
            }
        }

        private void ChargerLivresDisponibles()
        {
            using (OracleConnection con = new OracleConnection(connectionString))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT id, titre FROM livres WHERE disponible > 0", con);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cbLivre.DataSource = dt;
                cbLivre.DisplayMember = "titre";
                cbLivre.ValueMember = "id";
            }
        }

        private void btnEmprunter_Click(object sender, EventArgs e)
        {
            int idMembre = Convert.ToInt32(cbMembre.SelectedValue);
            int idLivre = Convert.ToInt32(cbLivre.SelectedValue);
            DateTime dateRetour = dpRetour.Value;

            using (OracleConnection con = new OracleConnection(connectionString))
            {
                con.Open();

                // Vérifier inscription (inutile ici car ComboBox filtre déjà)
                string query = "INSERT INTO emprunts (id_membre, id_livre, date_emprunt, date_retour, statut) VALUES (:idm, :idl, SYSDATE, :retour, 'emprunté')";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add("idm", idMembre);
                    cmd.Parameters.Add("idl", idLivre);
                    cmd.Parameters.Add("retour", dateRetour);
                    cmd.ExecuteNonQuery();
                }

                // Mettre à jour disponible
                OracleCommand cmdUpdate = new OracleCommand("UPDATE livres SET disponible = disponible - 1 WHERE id = :id", con);
                cmdUpdate.Parameters.Add("id", idLivre);
                cmdUpdate.ExecuteNonQuery();

                MessageBox.Show("Emprunt effectué !");
                this.Close();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void cbMembre_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void EmprunterForm_Load(object sender, EventArgs e)
        {

        }
    }
}
