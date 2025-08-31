using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Gestion_Bibliotheque
{
    public partial class ListeMembresForm : Form
    {
        private string connectionString = "User Id=biblio;Password=biblio123;Data Source=localhost:1521/XE;";

        public ListeMembresForm()
        {
            InitializeComponent();
        }

        private void ListeMembresForm_Load(object sender, EventArgs e)
        {
            dgvMembres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembres.MultiSelect = false;
            dgvMembres.CellClick += dgvMembres_CellClick;
            AjouterColonnesManuellement();
            ChargerMembres();
        }

        private void ChargerMembres()
        {
            dgvMembres.Rows.Clear();
            using (OracleConnection con = new OracleConnection(connectionString))
            {
                con.Open();
                string query = "SELECT id, nom, email FROM membres";
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    dgvMembres.Rows.Add(dr["id"], dr["nom"], dr["email"]);    //`dr` est le **curseur * *qui va parcourir les résultats
                }
            }
        }

        private void dgvMembres_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvMembres.Rows[e.RowIndex].Cells[0].Value != null)
            {
                DataGridViewRow row = dgvMembres.Rows[e.RowIndex];
                txtNomModif.Text = row.Cells[1].Value.ToString();
                txtEmailModif.Text = row.Cells[2].Value.ToString();
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvMembres.CurrentRow != null && dgvMembres.CurrentRow.Index >= 0)
            {
                string nom = txtNomModif.Text.Trim();
                string email = txtEmailModif.Text.Trim();

                if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Le nom et l'email ne peuvent pas être vides.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = Convert.ToInt32(dgvMembres.CurrentRow.Cells[0].Value);

                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE membres SET nom = :nom, email = :email WHERE id = :id";
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add("nom", nom);
                    cmd.Parameters.Add("email", email);
                    cmd.Parameters.Add("id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Membre modifié avec succès !");
                ChargerMembres();
                txtNomModif.Clear();
                txtEmailModif.Clear();
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un membre à modifier.");
            }
        }




        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvMembres.SelectedRows.Count > 0)
            {
                DialogResult confirm = MessageBox.Show("Voulez-vous vraiment supprimer ce membre ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvMembres.SelectedRows[0].Cells[0].Value);

                    using (OracleConnection con = new OracleConnection(connectionString))
                    {
                        con.Open();
                        string query = "DELETE FROM membres WHERE id = :id";
                        OracleCommand cmd = new OracleCommand(query, con);
                        cmd.Parameters.Add("id", id);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Membre supprimé !");
                    ChargerMembres();
                    txtNomModif.Clear();
                    txtEmailModif.Clear();
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un membre à supprimer.");
            }
        }
        private void AjouterColonnesManuellement()
        {
            dgvMembres.Columns.Clear();

            dgvMembres.Columns.Add("id", "ID");
            dgvMembres.Columns.Add("nom", "Nom");
            dgvMembres.Columns.Add("email", "Email");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtRecherche_TextChanged_1(object sender, EventArgs e)
        {
            string motCle = txtRecherche.Text;
            using (OracleConnection con = new OracleConnection(connectionString))
            {
                con.Open();
                string query = "SELECT id, nom, email FROM membres WHERE LOWER(nom) LIKE :nom";
                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add("nom", "%" + motCle.ToLower() + "%");
                OracleDataReader dr = cmd.ExecuteReader();
                dgvMembres.Rows.Clear();
                while (dr.Read())
                {
                    dgvMembres.Rows.Add(dr["id"], dr["nom"], dr["email"]);
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
