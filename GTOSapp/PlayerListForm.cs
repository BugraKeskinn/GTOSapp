using System;
using System.Linq;
using System.Windows.Forms;

namespace GTOSapp
{
    public partial class PlayerListForm : Form
    {
        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClose;

        public PlayerListForm()
        {
            InitializeComponent();

            // FORM AYAR
            this.Text = "Player List";
            this.Width = 800;
            this.Height = 450;

            // DATAGRIDVIEW
            dataGridView1 = new DataGridView();
            dataGridView1.Location = new System.Drawing.Point(10, 10);
            dataGridView1.Size = new System.Drawing.Size(760, 330);
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            // BUTONLAR
            btnAdd = new Button();
            btnAdd.Text = "Add";
            btnAdd.Location = new System.Drawing.Point(10, 360);
            btnAdd.Click += btnAdd_Click;

            btnEdit = new Button();
            btnEdit.Text = "Edit";
            btnEdit.Location = new System.Drawing.Point(100, 360);
            btnEdit.Click += btnEdit_Click;

            btnDelete = new Button();
            btnDelete.Text = "Delete";
            btnDelete.Location = new System.Drawing.Point(190, 360);
            btnDelete.Click += btnDelete_Click;

            btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Location = new System.Drawing.Point(680, 360);
            btnClose.Click += btnClose_Click;

            // CONTROLS EKLE
            this.Controls.Add(dataGridView1);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnEdit);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnClose);

            // LOAD EVENT
            this.Load += PlayerListForm_Load;
        }

        private void PlayerListForm_Load(object sender, EventArgs e)
        {
            LoadPlayers();
        }

        private void LoadPlayers()
        {
            using (var db = new GTOSEntities1())
            {
                dataGridView1.DataSource = db.Players
                    .OrderBy(p => p.FullName)
                    .Select(p => new
                    {
                        p.PlayerID,
                        p.FullName,
                        p.Nickname,
                        TeamName = p.Team != null ? p.Team.TeamName : "-"
                    })
                    .ToList();
            }

            dataGridView1.ClearSelection();
        }

        //ADD
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var frm = new PlayerEditForm())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadPlayers();
                }
            }
        }


        // EDIT – geçici
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Önce bir oyuncu seç.");
                return;
            }

            int playerId = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["PlayerID"].Value
            );

            using (var frm = new PlayerEditForm(playerId))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadPlayers();
                }
            }
        }


        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Önce bir oyuncu seç.");
                return;
            }

            int playerId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            string playerName = dataGridView1.CurrentRow.Cells[1].Value?.ToString();

            var confirm = MessageBox.Show(
                $"'{playerName}' oyuncusunu silmek istiyor musun?",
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
                    var player = db.Players.FirstOrDefault(p => p.PlayerID == playerId);
                    if (player == null)
                        return;

                    db.Players.Remove(player);
                    db.SaveChanges();
                }

                LoadPlayers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme başarısız.\n\n" + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
