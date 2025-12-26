using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GTOSapp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Text = "GTOS Yönetim Paneli";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new HomeForm().ShowDialog();
        }

        private void btnTeams_Click(object sender, EventArgs e)
        {
            new TeamListForm().ShowDialog();
        }

        private void btnPlayers_Click(object sender, EventArgs e)
        {
            new PlayerListForm().ShowDialog();

        }

        private void btnTournaments_Click(object sender, EventArgs e)
        {
            new TournamentListForm().ShowDialog();
        }

        private void btnMatches_Click(object sender, EventArgs e)
        {
            new MatchListForm().ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
