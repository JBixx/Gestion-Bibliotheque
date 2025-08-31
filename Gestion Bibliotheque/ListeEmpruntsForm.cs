using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Gestion_Bibliotheque
{
    public partial class ListeEmpruntsForm : Form
    {
        string connectionString = "User Id=biblio;Password=biblio123;Data Source=localhost:1521/XE;";

        public ListeEmpruntsForm()
        {
            InitializeComponent();
            ChargerEmprunts();
        }

        private void ChargerEmprunts()
        {
            using (OracleConnection con = new OracleConnection(connectionString))
            {
                con.Open();

                string query = @"
                    SELECT e.id, m.nom AS membre, l.titre AS livre,
                           e.date_emprunt, e.date_retour,
                           CASE 
                               WHEN e.statut = 'retourné' THEN 'retourné'
                               WHEN e.date_retour < SYSDATE THEN 'en retard'
                               ELSE 'emprunté'
                           END AS statut
                    FROM emprunts e
                    JOIN membres m ON e.id_membre = m.id
                    JOIN livres l ON e.id_livre = l.id
                    ORDER BY e.date_emprunt DESC";

                OracleDataAdapter da = new OracleDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEmprunts.DataSource = dt;

                
                foreach (DataGridViewRow row in dgvEmprunts.Rows)
                {
                    if (row.Cells["statut"].Value != null &&
                        row.Cells["statut"].Value.ToString().Trim().ToLower() == "en retard")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                }
            }
        }

        private void dgvEmprunts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string idEmprunt = dgvEmprunts.Rows[e.RowIndex].Cells["id"].Value.ToString();

                if (dgvEmprunts.Columns[e.ColumnIndex].Name == "Supprimer")
                {
                    var confirm = MessageBox.Show("Confirmer la suppression ?", "Suppression", MessageBoxButtons.YesNo);
                    if (confirm == DialogResult.Yes)
                    {
                        using (OracleConnection con = new OracleConnection(connectionString))
                        {
                            con.Open();
                            string deleteQuery = "DELETE FROM emprunts WHERE id = :id";
                            OracleCommand cmd = new OracleCommand(deleteQuery, con);
                            cmd.Parameters.Add("id", idEmprunt);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Emprunt supprimé !");
                            ChargerEmprunts(); // Recharge les données
                        }
                    }
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
