using System;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;

namespace GTOSapp
{
    public partial class MatchListForm : Form
    {
        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClose;

        public MatchListForm()
        {
            InitializeComponent();

            // FORM AYARLARI
            this.Text = "Match List";
            this.Width = 800;
            this.Height = 450;

            // DATAGRIDVIEW
            dataGridView1 = new DataGridView();
            dataGridView1.Location = new System.Drawing.Point(10, 10);
            dataGridView1.Size = new System.Drawing.Size(760, 330);
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // BUTONLAR
            btnAdd = new Button();
            btnAdd.Text = "Add Match";
            btnAdd.Location = new System.Drawing.Point(10, 360);
            btnAdd.Click += btnAdd_Click;

            btnEdit = new Button();
            btnEdit.Text = "Edit Match";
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

            // KONTROLLERİ EKLE
            this.Controls.Add(dataGridView1);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnEdit);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnClose);

            // LOAD EVENT
            this.Load += MatchListForm_Load;
        }

        private void MatchListForm_Load(object sender, EventArgs e)
        {
            LoadMatches();
        }

        private void LoadMatches()
        {
            using (var db = new GTOSEntities1())
            {
                dataGridView1.DataSource = db.Matches
                    .Include(m => m.Tournament) // Turnuva adını çekmek için
                    .OrderByDescending(m => m.MatchDate)
                    .Select(m => new
                    {
                        m.MatchID,
                        Tournament = m.Tournament != null ? m.Tournament.Name : "-",
                        m.MatchDate,
                        m.Venue
                    })
                    .ToList();
            }
            dataGridView1.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // MatchEditForm'un olduğunu varsayıyoruz
            using (var frm = new MatchEditForm())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadMatches();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen düzenlemek için bir maç seçin.");
                return;
            }

            int matchId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MatchID"].Value);

            using (var frm = new MatchEditForm(matchId))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadMatches();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int matchId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MatchID"].Value);

            var confirm = MessageBox.Show("Bu maçı silmek istediğinize emin misiniz?", "Maç Sil",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                using (var db = new GTOSEntities1())
                {
                    var match = db.Matches.Find(matchId);
                    if (match != null)
                    {
                        db.Matches.Remove(match);
                        db.SaveChanges();
                        LoadMatches();
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}