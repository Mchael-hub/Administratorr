using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace UserNamespace
{
    public partial class Form1 : Form
    {
        private Administrator currentAdmin;

        public Form1()
        {
            InitializeComponent();

            currentAdmin = new Administrator("Michael", "Michael12345", "password123");
            UpdateAdminDisplay();
        }

        private void UpdateAdminDisplay()
        {
            lblAdminInfo.Text = "System ready.";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (currentAdmin.verifyLogin(txtUsername.Text, txtPassword.Text))
            {
                MessageBox.Show("Login success!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                lblAdminInfo.Text = "Admin Name: " + currentAdmin.getAdminName() + "\nUser ID: " + txtUsername.Text;
            }
            else
            {
                MessageBox.Show("Wrong ID or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateName_Click(object sender, EventArgs e)
        {
            if (txtNewName.Text != "")
            {
                currentAdmin.updateAdminName(txtNewName.Text);

                
                lblAdminInfo.Text = "Admin Name: " + currentAdmin.getAdminName() + "\nUser ID: " + txtNewName.Text;

                txtNewName.Clear();
                MessageBox.Show("Name updated.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Name cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text != "")
            {
                currentAdmin.updatePassword(txtNewPassword.Text);
                txtNewPassword.Clear();
                MessageBox.Show("Password updated.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Password cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdateId_Click(object sender, EventArgs e)
        {
            if (txtUserID.Text != "")
            {
                currentAdmin.updateUserId(txtUserID.Text);

                lblAdminInfo.Text = "Admin Name: " + currentAdmin.getAdminName() + "\nUser ID: " + txtUserID.Text;

                txtUserID.Clear();
                MessageBox.Show("User ID updated.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("ID cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}