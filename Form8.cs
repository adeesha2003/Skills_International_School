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
    public partial class frmRegistration : Form
    {
        public frmRegistration()
        {
            InitializeComponent();
        }

        public DataSet dSet = new DataSet();
        public SqlCommand cmd = new SqlCommand();
        public SqlDataAdapter sqlDa = new SqlDataAdapter();
        public SqlConnection connection = new SqlConnection(@"Data Source=LAPTOP-6UA2JJI4\SQLEXPRESS;Initial Catalog=Student;Integrated Security=True");

        private void ClearTheForm()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            rbFemale.Checked = false;
            rbMale.Checked = false;
            txtNIC.Clear();
            txtParentName.Clear();
            txtContact.Clear();
            txtAddress.Clear();
            txtEmail.Clear();
            txtMobile.Clear();
            txtHome.Clear();
            dtpDOB.Value = DateTime.Now;
            txtFirstName.Focus();
        }

        private void loadRegNo()
        {
            try
            {
                cmbRegNo.Items.Clear();
                string query = "SELECT RegNo FROM Registration ORDER BY RegNo";
                connection.Open();
                sqlDa = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                sqlDa.Fill(dt);
                connection.Close();
                cmbRegNo.Items.Add("-Select-");
                foreach (DataRow dr in dt.Rows)
                {
                    cmbRegNo.Items.Add(dr["RegNo"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }


        private void lblParentName_Click(object sender, EventArgs e)
        {

        }

        private void lblLastName_Click(object sender, EventArgs e)
        {

        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {
            cmbRegNo.Visible = false;
            lblRegNo.Visible = false;
            loadRegNo();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearTheForm();

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text == String.Empty || txtLastName.Text == String.Empty || dtpDOB.Value == DateTime.Today ||
                txtAddress.Text == String.Empty || txtEmail.Text == String.Empty || txtEmail.Text == String.Empty ||
                txtMobile.Text == String.Empty || txtHome.Text == String.Empty || txtNIC.Text == String.Empty ||
                txtParentName.Text == String.Empty || txtContact.Text == String.Empty)
            {
                MessageBox.Show("Fields are Empty !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    string gender;
                    if (rbMale.Checked)
                    {
                        gender = "Male";
                    }
                    else
                    {
                        gender = "Female";
                    }
                    string query = "INSERT INTO Registration VALUES('" + txtFirstName.Text + "','" + txtLastName.Text + "','" + dtpDOB.Value + "','" + gender + "','" + txtParentName.Text + "','" + txtNIC.Text + "','" + Convert.ToInt32(txtContact.Text) + "','" + txtAddress.Text + "','" + txtEmail.Text + "','" + Convert.ToInt32(txtMobile.Text) + "','" + Convert.ToInt32(txtHome.Text) + "')";
                    connection.Open();
                    cmd = new SqlCommand(query, connection);
                    cmd.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show("You Registered Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmStudent frmStudent = new frmStudent();
                    frmStudent.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connection.Close();
                }
            }

        }

        private void cmbRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRegNo.SelectedIndex == 0)
            {
                ClearTheForm();
                cmbRegNo.SelectedIndex = 0;
                cmbRegNo.Focus();
            }
            else
            {
                try
                {
                    string query = "SELECT * FROM Registration WHERE RegNo = '" + cmbRegNo.Text + "'";
                    string gender;
                    connection.Open();
                    cmd = new SqlCommand(query, connection);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtFirstName.Text = reader.GetValue(1).ToString();
                        txtLastName.Text = reader.GetValue(2).ToString();
                        dtpDOB.Value = Convert.ToDateTime(reader.GetValue(3));
                        gender = reader.GetValue(4).ToString();
                        if (gender == "Male")
                        {
                            rbMale.Checked = true;
                        }
                        else
                        {
                            rbFemale.Checked = true;
                        }
                        txtParentName.Text = reader.GetValue(5).ToString();
                        txtNIC.Text = reader.GetValue(6).ToString();
                        txtContact.Text = reader.GetValue(7).ToString();
                        txtAddress.Text = reader.GetValue(8).ToString();
                        txtEmail.Text = reader.GetValue(9).ToString();
                        txtMobile.Text = reader.GetValue(10).ToString();
                        txtHome.Text = reader.GetValue(11).ToString();
                        
                        connection.Close();
                    }
                    else
                    {
                        //
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connection.Close();
                }
            }



        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRegNo.SelectedIndex == 0)
                {
                    MessageBox.Show("Select a Registration Before Updating.", "Warning", MessageBoxButtons.OK,
                   MessageBoxIcon.Warning);
                }
                else
                {
                    string gender;
                    if (rbMale.Checked)
                    {
                        gender = "Male";
                    }
                    else
                    {
                        gender = "Female";
                    }
                    string query = "UPDATE Registration SET FirstName = '" + txtFirstName.Text + "', LastName = '" + txtLastName.Text + "', DateOfBirth = '" + dtpDOB.Value + "' , Gender = '" + gender + "', ParentName = '" + txtParentName.Text + "',  NIC = '" + txtNIC.Text + "', ContactNo = '" + Convert.ToInt32(txtContact.Text) + "' , Address = '" + txtAddress.Text + "', Email = '" + txtEmail.Text + "',  MobilePhone ='" + Convert.ToInt32(txtMobile.Text) + "', HomePhone = '" + Convert.ToInt32(txtHome.Text) + "' WHERE RegNo = '" + cmbRegNo.Text + "' ";
                    connection.Open();
                    cmd = new SqlCommand(query, connection);
                    cmd.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show("Data Updated !", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTheForm();
                    cmbRegNo.SelectedIndex = 0;
                    cmbRegNo.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text == String.Empty || txtLastName.Text == String.Empty || dtpDOB.Value == DateTime.Today ||
                txtAddress.Text == String.Empty || txtEmail.Text == String.Empty || txtEmail.Text == String.Empty ||
                txtMobile.Text == String.Empty || txtHome.Text == String.Empty || txtNIC.Text == String.Empty ||
                txtParentName.Text == String.Empty || txtContact.Text == String.Empty)
            {
                MessageBox.Show("Fields are Empty !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    string gender;
                    if (rbMale.Checked)
                    {
                        gender = "Male";
                    }
                    else
                    {
                        gender = "Female";
                    }
                    string query = "INSERT INTO Registration VALUES('" + txtFirstName.Text + "','" + txtLastName.Text + "','" + dtpDOB.Value + "','" + gender + "','" + txtParentName.Text + "','" + txtNIC.Text + "','" + Convert.ToInt32(txtContact.Text) + "','" + txtAddress.Text + "','" + txtEmail.Text + "','" + Convert.ToInt32(txtMobile.Text) + "','" + Convert.ToInt32(txtHome.Text) + "')";
                    connection.Open();
                    cmd = new SqlCommand(query, connection);
                    cmd.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show("Data Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Clear the form
                    ClearTheForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lblRegNo.Visible = true;
            cmbRegNo.Visible = true;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            btnClose.Visible = true;
            btnClear.Visible = false;
            btnSave.Visible = false;
            btnSearch.Visible = false;
            //Load Customer IDs to the Combo Box
            loadRegNo();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRegNo.SelectedIndex == 0)
                {
                    MessageBox.Show("Select a Registration Before Deleting.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    string query = "DELETE FROM Registration WHERE RegNo = '" + cmbRegNo.Text + "'";
                    connection.Open();
                    cmd = new SqlCommand(query, connection);
                    cmd.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show("Student Deleted Successfully !", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTheForm();
                    cmbRegNo.SelectedIndex = 0;
                    cmbRegNo.Focus();
                    loadRegNo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }

        }

        private void linkLabelLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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

        private void linkLabelExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult res;

            res = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            lblRegNo.Visible = false;
            cmbRegNo.Visible = false;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnClose.Visible = false;
            btnClear.Visible = true;
            btnSave.Visible = true;
            btnSearch.Visible = true;
        }
    }
}
