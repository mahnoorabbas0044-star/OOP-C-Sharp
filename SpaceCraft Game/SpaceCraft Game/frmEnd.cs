using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SpaceCraft_Game
{
    public partial class frmEnd : Form
    {
        public frmEnd(bool won, int score)
        {
            InitializeComponent();
            ClientSize = new Size(800, 600);

            string assets = Path.Combine(Application.StartupPath, "Assets");
            BackgroundImage = Image.FromFile(Path.Combine(assets, won ? "win.png" : "end.png"));
            BackgroundImageLayout = ImageLayout.Stretch;

            var lbl = new Label();
            lbl.Text = "Final Score: " + score;
            lbl.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lbl.ForeColor = Color.White;
            lbl.BackColor = Color.Transparent;
            lbl.AutoSize = false;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.SetBounds(0, 30, 800, 60);
            Controls.Add(lbl);
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            new frmGame().Show();
            Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void frmEnd_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
