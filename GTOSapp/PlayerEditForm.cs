using System;
using System.Linq;
using System.Windows.Forms;

namespace GTOSapp
{
    public partial class PlayerEditForm : Form
    {
        private int? _playerId = null;

        // EKLEME MODU
        public PlayerEditForm()
        {
            InitializeComponent();
            LoadTeams();
        }

        // DÜZENLEME MODU
        public PlayerEditForm(int playerId)
        {
            InitializeComponent();
            _playerId = playerId;
            LoadTeams();
            LoadPlayer();
        }

        private void LoadTeams()
        {
            using (var db = new GTOSEntities1())
            {
                cmbTeam.DataSource = db.Teams
                    .OrderBy(t => t.TeamName)
                    .ToList();

                cmbTeam.DisplayMember = "TeamName";
                cmbTeam.ValueMember = "TeamID";
            }
        }

        private void LoadPlayer()
        {
            using (var db = new GTOSEntities1())
            {
                var p = db.Players.FirstOrDefault(x => x.PlayerID == _playerId);
                if (p == null) return;

                txtFullName.Text = p.FullName;
                txtNickname.Text = p.Nickname;
                cmbTeam.SelectedValue = p.TeamID;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Ad boş olamaz!");
                return;
            }

            using (var db = new GTOSEntities1())
            {
                Player p;

                if (_playerId == null)
                {
                    p = new Player();
                    db.Players.Add(p);
                }
                else
                {
                    p = db.Players.First(x => x.PlayerID == _playerId);
                }

                p.FullName = txtFullName.Text;
                p.Nickname = txtNickname.Text;
                p.TeamID = (int)cmbTeam.SelectedValue;

                db.SaveChanges();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
