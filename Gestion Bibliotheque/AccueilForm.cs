using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace Gestion_Bibliotheque
{
    public partial class AccueilForm : Form
    {
        private string nomUtilisateur;
        private string connectionString = "User Id=biblio;Password=biblio123;Data Source=localhost:1521/XE;";

        public AccueilForm(string nomUtilisateur)
        {
            InitializeComponent();
            this.nomUtilisateur = nomUtilisateur;
            lblBienvenue.Text = $" Soyez les Bienvenues Monsieur {nomUtilisateur}";
        }

        private void AccueilForm_Load(object sender, EventArgs e)
        {
            ChargerStatistiques();
        }

        private void lblBienvenue_Click(object sender, EventArgs e)
        {
            // (facultatif) ouvrir un menu profil
        }

        private void ChargerStatistiques()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();

                    OracleCommand cmd1 = new OracleCommand("SELECT COUNT(*) FROM livres", con);
                    lblTotalLivres2.Text = cmd1.ExecuteScalar().ToString();

                    OracleCommand cmd2 = new OracleCommand("SELECT COUNT(*) FROM membres", con);
                    lblTotalMembres2.Text = cmd2.ExecuteScalar().ToString();

                    OracleCommand cmd3 = new OracleCommand("SELECT COUNT(*) FROM emprunts WHERE statut = 'emprunté'", con);
                    lblTotalEmprunts2.Text = cmd3.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void btnAjouterMembre_Click(object sender, EventArgs e)
        {
            new AjouterMembreForm().ShowDialog();
            ChargerStatistiques();
        }

        private void btnAjouterLivre_Click(object sender, EventArgs e)
        {
            new AjouterLivreForm().ShowDialog();
            ChargerStatistiques();
        }

        private void btnEmprunter_Click(object sender, EventArgs e)
        {
            new EmprunterForm().ShowDialog();
            ChargerStatistiques();
        }

        private void btnListeEmprunts_Click(object sender, EventArgs e)
        {
            new ListeEmpruntsForm().ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void chartEmprunts_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection("User Id=biblio;Password=biblio123;Data Source=localhost:1521/XE;"))
                {
                    con.Open();

                    string query = @"
                SELECT 
                    CASE 
                        WHEN statut = 'en retard' THEN 'En retard'
                        ELSE 'Autres'
                    END AS categorie,
                    COUNT(*) AS total
                FROM emprunts
                GROUP BY 
                    CASE 
                        WHEN statut = 'en retard' THEN 'En retard'
                        ELSE 'Autres'
                    END";

                    OracleCommand cmd = new OracleCommand(query, con);
                    OracleDataReader reader = cmd.ExecuteReader();

                    chartEmprunts.Series.Clear();
                    chartEmprunts.ChartAreas.Clear(); // important si tu avais rien
                    chartEmprunts.ChartAreas.Add("Default");

                    var series = new System.Windows.Forms.DataVisualization.Charting.Series("Emprunts");
                    series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

                    bool hasData = false;
                    while (reader.Read())
                    {
                        string categorie = reader["categorie"].ToString();
                        int total = Convert.ToInt32(reader["total"]);
                        series.Points.AddXY(categorie, total);
                        hasData = true;
                    }

                    if (hasData)
                    {
                        chartEmprunts.Series.Add(series);
                        chartEmprunts.Titles.Clear();
                        chartEmprunts.Titles.Add("Répartition des Emprunts");
                    }
                    else
                    {
                        MessageBox.Show("Aucune donnée à afficher pour le graphe des emprunts.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement du graphe : " + ex.Message);
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalMembres2_Click(object sender, EventArgs e)
        {

        }

        private void btnVoirParCategorie_Click(object sender, EventArgs e)
        {
            new ListeMembresForm().ShowDialog();
            ChargerStatistiques();
        }

        private void lblTotalLivres2_Click(object sender, EventArgs e)
        {

        }
    }

}

