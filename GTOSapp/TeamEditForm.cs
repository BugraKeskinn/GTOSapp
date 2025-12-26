using System;
using System.Linq;
using System.Windows.Forms;

namespace GTOSapp
{
    public partial class TeamEditForm : Form
    {
        private int? _teamId = null;

        // ADD
        public TeamEditForm()
        {
            InitializeComponent();

            // Cancel garanti bağlı kalsın
            btnCancel.Click += btnCancel_Click;

            // Load garanti bağlı kalsın
            this.Load += TeamEditForm_Load;
        }

        // EDIT
        public TeamEditForm(int teamId)
        {
            InitializeComponent();
            _teamId = teamId;

            btnCancel.Click += btnCancel_Click;
            this.Load += TeamEditForm_Load;
        }

        private void TeamEditForm_Load(object sender, EventArgs e)
        {
            if (_teamId == null) return;

            using (var db = new GTOSEntities1())
            {
                var team = db.Teams.First(t => t.TeamID == _teamId.Value);
                txtName.Text = team.TeamName;
                txtCountry.Text = team.Country;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string country = txtCountry.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Team name boş olamaz.");
                return;
            }

            using (var db = new GTOSEntities1())
            {
                if (_teamId == null)
                {
                    // ADD
                    var team = new Team
                    {
                        TeamName = name,
                        Country = string.IsNullOrWhiteSpace(country) ? null : country
                    };
                    db.Teams.Add(team);
                }
                else
                {
                    // EDIT (UPDATE)
                    var team = db.Teams.First(t => t.TeamID == _teamId.Value);
                    team.TeamName = name;
                    team.Country = string.IsNullOrWhiteSpace(country) ? null : country;
                }

                db.SaveChanges();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
