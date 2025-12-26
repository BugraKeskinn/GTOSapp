using System;
using System.Linq;
using System.Windows.Forms;

namespace GTOSapp
{
    public partial class MatchEditForm : Form
    {
        private int? _matchId = null;

        // EKLEME MODU
        public MatchEditForm()
        {
            InitializeComponent();
            LoadTournaments();
        }

        // DÜZENLEME MODU
        public MatchEditForm(int matchId)
        {
            InitializeComponent();
            _matchId = matchId;
            LoadTournaments();
            LoadMatch();
        }

        private void LoadTournaments()
        {
            using (var db = new GTOSEntities1())
            {
                // Turnuvaları ComboBox'a dolduruyoruz
                cmbTournament.DataSource = db.Tournaments
                    .OrderBy(t => t.Name)
                    .ToList();

                cmbTournament.DisplayMember = "Name";
                cmbTournament.ValueMember = "TournamentID";
            }
        }

        private void LoadMatch()
        {
            using (var db = new GTOSEntities1())
            {
                var m = db.Matches.FirstOrDefault(x => x.MatchID == _matchId);
                if (m == null) return;

                // ?? operatörünü kaldırıyoruz çünkü MatchDate zaten null olamaz
                dtpMatchDate.Value = m.MatchDate;

                txtVenue.Text = m.Venue;
                cmbTournament.SelectedValue = m.TournamentID;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Basit bir doğrulama
            if (cmbTournament.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir turnuva seçin!");
                return;
            }

            using (var db = new GTOSEntities1())
            {
                Match m;

                if (_matchId == null)
                {
                    m = new Match();
                    db.Matches.Add(m);
                }
                else
                {
                    m = db.Matches.First(x => x.MatchID == _matchId);
                }

                // Entity değerlerini güncelliyoruz
                m.MatchDate = dtpMatchDate.Value;
                m.Venue = txtVenue.Text;
                m.TournamentID = (int)cmbTournament.SelectedValue;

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