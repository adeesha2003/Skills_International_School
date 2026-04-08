using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Skills_International_School
{
    public partial class frmLoding : Form
    {
        public frmLoding()
        {
            InitializeComponent();
        }

        private void frmLoding_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
             DialogResult res;

            res = MessageBox.Show("Are you sure you want to logout?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                frmHome frmHome = new frmHome();
                frmHome.Show();
                this.Hide();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.progressBar1.Increment(3);
            if (progressBar1.Value<100)
            {
                progressBar1.Value += 1;
                label2.Text = progressBar1.Value.ToString() + "%" ;
            }
            else {
                timer1.Stop();
                this.Hide();
                frmLogin frmLogin = new frmLogin();
                frmLogin.Show();
            }
        }
    }
}
