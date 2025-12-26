using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASSIGNMENT.allfrm
{
    public partial class frmsplashscreen : Form
    {
        public frmsplashscreen()
        {
            InitializeComponent();
        }
        // splash screen
        private void timer1_Tick(object sender, EventArgs e)
        {
            guna2ProgressBar1.Value += 1;

            if (guna2ProgressBar1.Value >= guna2ProgressBar1.Maximum)
            {
                timer1.Stop();
                frmlogin Login = new frmlogin();
                Login.Show();
                this.Hide();
            }
        }
    }
}
