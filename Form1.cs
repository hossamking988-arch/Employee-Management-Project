using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employee_Management_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private byte Counter = 3;
        private int TimeLeft = 5;
        private void tringPassword()
        {
            if (Counter > 0)
            {
                MessageBox.Show(
                    $"Invalid Username or Password, You have {Counter} attempts left",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                Counter--;
            }
            else
            {
                MessageBox.Show(
                    "You have exceeded the maximum number of attempts. Try Again Later.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


                txtUser.Enabled = false;
                txtPassword.Enabled = false;
                button1.Enabled = false;

                TimeLeft = 5;   
                timer1.Start();
            }
        
        }
        

        private void txtUser_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
           if(string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorProvider1.SetError(button1, "Please enter Username and Password");
            }
            else
            {
                if (txtUser.Text == "Hussam" && txtPassword.Text == "12345")
                {
                    this.Hide();
                    Form f2 = new MainForm();
                    f2.Show();
                }
                else
                {
                    txtUser.Clear();
                    txtPassword.Clear();
                    tringPassword();
                    errorProvider1.SetError(button1, "Invalid Username or Password");
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            TimeLeft--;

            if (TimeLeft <= 0)
            {
                timer1.Stop();
                Counter = 3;

                txtUser.Enabled = true;
                txtPassword.Enabled = true;
                button1.Enabled = true;
            }
        }
    }
}
