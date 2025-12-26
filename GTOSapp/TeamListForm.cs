using System;
using System.Linq;
using System.Windows.Forms;

namespace GTOSapp
{
    public partial class TeamListForm : Form
    {
        public TeamListForm()
        {
            InitializeComponent();
        }

        private void TeamListForm_Load(object sender, EventArgs e)
        {
            LoadTeams();
        }

        private void LoadTeams()
        {
            using (var db = new GTOSEntities1())
            {
                dataGridView1.DataSource = db.Teams
                    .OrderBy(t => t.TeamName)
                    .Select(t => new
                    {
                        t.TeamID,
                        t.TeamName,
                        t.Country
                    })
                    .ToList();
            }

            dataGridView1.ClearSelection();
        }

        // ADD butonu
        private void button1_Click(object sender, EventArgs e)
        {
            using (var f = new TeamEditForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadTeams();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Designer hatası için GEREKLİ boş event
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // boş bırak
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Önce bir takım seç.");
                return;
            }

            // Biz grid'i LoadTeams ile (TeamID, TeamName, Country) doldurduk.
            // TeamID ilk kolonda, o yüzden Cells[0] doğru.
            int teamId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            using (var f = new TeamEditForm(teamId))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadTeams(); // güncellemeden sonra liste yenile
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Önce bir takım seç.");
                return;
            }

            int teamId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            string teamName = dataGridView1.CurrentRow.Cells[1].Value?.ToString();

            var confirm = MessageBox.Show(
                $"'{teamName}' takımını silmek istiyor musun?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var db = new GTOSEntities1())
                {
                    // Result -> TeamID CASCADE yok, önce bunları temizle
                    var res = db.Results.Where(r => r.TeamID == teamId).ToList();
                    if (res.Any())
                        db.Results.RemoveRange(res);

                    // Player CASCADE var (FK Player.TeamID ON DELETE CASCADE)
                    // Bu yüzden Player'ları manuel silmeye gerek yok.

                    var team = db.Teams.First(t => t.TeamID == teamId);
                    db.Teams.Remove(team);

                    db.SaveChanges();
                }

                LoadTeams(); // grid yenile
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme başarısız. Takım başka kayıtlara bağlı olabilir.\n\n" + ex.Message);
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Önce bir takım seç.");
                return;
            }

            int teamId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            string teamName = dataGridView1.CurrentRow.Cells[1].Value?.ToString();

            var confirm = MessageBox.Show(
                $"'{teamName}' takımını silmek istiyor musun?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (var db = new GTOSEntities1())
                {
                    // Result tablosunda CASCADE yok → önce onları sil
                    var results = db.Results.Where(r => r.TeamID == teamId).ToList();
                    if (results.Any())
                        db.Results.RemoveRange(results);

                    // Player CASCADE olduğu için manuel silmeye gerek yok
                    var team = db.Teams.First(t => t.TeamID == teamId);
                    db.Teams.Remove(team);

                    db.SaveChanges();
                }

                LoadTeams(); // grid yenile
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Silme başarısız. Takım başka kayıtlara bağlı olabilir.\n\n" + ex.Message
                );
            }
        }

    }
}
