namespace GTOSapp
{
    partial class MatchEditForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpMatchDate;
        private System.Windows.Forms.TextBox txtVenue;
        private System.Windows.Forms.ComboBox cmbTournament;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpMatchDate = new System.Windows.Forms.DateTimePicker();
            this.txtVenue = new System.Windows.Forms.TextBox();
            this.cmbTournament = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1 (Match Date)
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Text = "Match Date";
            // 
            // label2 (Venue)
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 60);
            this.label2.Text = "Venue";
            // 
            // label3 (Tournament)
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 100);
            this.label3.Text = "Tournament";
            // 
            // dtpMatchDate
            // 
            this.dtpMatchDate.Location = new System.Drawing.Point(120, 20);
            this.dtpMatchDate.Size = new System.Drawing.Size(200, 22);
            // 
            // txtVenue
            // 
            this.txtVenue.Location = new System.Drawing.Point(120, 60);
            this.txtVenue.Size = new System.Drawing.Size(200, 22);
            // 
            // cmbTournament
            // 
            this.cmbTournament.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTournament.Location = new System.Drawing.Point(120, 100);
            this.cmbTournament.Size = new System.Drawing.Size(200, 24);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(120, 150);
            this.btnSave.Size = new System.Drawing.Size(80, 30);
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(240, 150);
            this.btnCancel.Size = new System.Drawing.Size(80, 30);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // MatchEditForm
            // 
            this.ClientSize = new System.Drawing.Size(360, 220);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.label1, this.label2, this.label3,
                this.dtpMatchDate, this.txtVenue, this.cmbTournament,
                this.btnSave, this.btnCancel
            });
            this.Text = "Match Detail";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}