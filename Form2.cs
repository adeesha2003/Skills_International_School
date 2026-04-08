using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Skills_International_School
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        public SqlDataAdapter SqlDa = new SqlDataAdapter();
        public SqlCommand cmd = new SqlCommand();
        public SqlConnection connection = new SqlConnection(@"Data Source=LAPTOP-6UA2JJI4\SQLEXPRESS;Initial Catalog=Student;Integrated Security=True");

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult res;

            res = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();

        }

        private void btnStudentLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            try
            {
                connection.Open();
                string query = "SELECT * FROM Users WHERE Username = '"+username+"' AND Password = '"+password+"'" ;
                    SqlDa = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    SqlDa.Fill(dt);
                    connection.Close();
                int RowCount = dt.Rows.Count;

                if (RowCount == 1){

                    string UserType = dt.Rows[0]["Usertype"].ToString();

                    if (UserType == "Admin")
                    {
                        DialogResult res;

                        res = MessageBox.Show("Admin?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (res == DialogResult.No)
                        {
                            frmHome frmHome = new frmHome();
                            frmHome.Show();
                            this.Hide();
                        }

                        if (res == DialogResult.Yes)
                        {
                            frmAdmin frmAdmin = new frmAdmin();
                            frmAdmin.Show();
                            this.Hide();
                        }
                    }
                    else if (UserType == "Lecturer")
                    {
                        DialogResult res;

                        res = MessageBox.Show("Lecturer?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (res == DialogResult.No)
                        {
                            frmHome frmHome = new frmHome();
                            frmHome.Show();
                            this.Hide();
                        }

                        if (res == DialogResult.Yes)
                        {
                            frmLacturer frmLacturer = new frmLacturer();
                            frmLacturer.Show();
                            this.Hide();
                        }
                    }
                    else
                    {
                        frmRegistration frmRegistration = new frmRegistration();
                        frmRegistration.Show();
                         this.Hide();
                    }

                } 
                else{
                    MessageBox.Show("Incorrect Username or Password", "Login failed", MessageBoxButtons.OK , MessageBoxIcon.Error);
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            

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

        private void txtShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxShowPassword.Checked == true)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true ;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            frmHome frmHome = new frmHome();
            frmHome.Show();
            this.Hide();
        }

    }
}
