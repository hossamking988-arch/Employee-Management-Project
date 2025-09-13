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
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            InitializeComponent();
            Desaible();

        }



        private MainForm mf = new MainForm();

        private void Reset()
        {
            txtID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            numcAge.Value = 18;
            mtxtPhNumber.Clear();
            cbGender.SelectedIndex = -1;
            txtEmail.Clear();
            txtAddress.Clear();
            mtxtFrom.Clear();
            mtxtTo.Clear();
            // dtpDate.Value = DateTime.Now;
        }

        private void Desaible()
        {
            utxtFirstName.Enabled = false;
            utxtLastName.Enabled = false;
            unumcAge.Enabled = false;
            umtextPhoneNumber.Enabled = false;
            ucbGender.Enabled = false;
            utxtEmail.Enabled = false;
            utxtAddress.Enabled = false;
            button2.Enabled = false;
            udtDate.Enabled = false;
            umtxtFrom.Enabled = false;
            umtxtTo.Enabled = false;
            button1.Enabled = false;
            button2.Enabled = false;

        }

        private void Enable()
        {
            utxtFirstName.Enabled = true;
            utxtLastName.Enabled = true;
            unumcAge.Enabled = true;
            umtextPhoneNumber.Enabled = true;
            ucbGender.Enabled = true;
            utxtEmail.Enabled = true;
            utxtAddress.Enabled = true;
            button2.Enabled = true;
            udtDate.Enabled = true;
            umtxtFrom.Enabled = true;
            umtxtTo.Enabled = true;
            button1.Enabled = true;
            button2.Enabled = true;
        }

        private void search()
        {
            
        }
        private void btnColse_Click(object sender, EventArgs e)
        {
            this.Hide();
            
           
            mf.ShowDialog();
            this.Show();
        }

        private void maskedTextBox3_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void btnDone_Click(object sender, EventArgs e)
        {
          
            
            ListViewItem item = new ListViewItem(txtID.Text.Trim());
            if (cbGender.SelectedIndex == 0)
            {
                item.ImageIndex = 0;

            }
            else
            {
                item.ImageIndex = 1;

            }

            item.SubItems.Add(txtFirstName.Text + " " + txtLastName.Text.Trim());
            item.SubItems.Add(numcAge.Text);

            item.SubItems.Add(mtxtPhNumber.Text);
            item.SubItems.Add(cbGender.Text);
            item.SubItems.Add(txtEmail.Text);

            item.SubItems.Add(txtAddress.Text);
            item.SubItems.Add(" From : " + mtxtFrom.Text + " To : " + mtxtTo.Text);
            // item.SubItems.Add(dtpDate.Text);
            listView1.Items.Add(item);

            MessageBox.Show("Employee Added Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Reset();
        }

        private void cbViewStyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbViewStyle.SelectedIndex == 0)
            {
                listView1.View = View.Details;
            }
            else if (cbViewStyle.SelectedIndex == 1)
            {
                listView1.View = View.SmallIcon;
            }
            else if (cbViewStyle.SelectedIndex == 2)
            {
                listView1.View = View.LargeIcon;
            }
            else if (cbViewStyle.SelectedIndex == 3)
            {
                listView1.View = View.Tile;
            }
            else if (cbViewStyle.SelectedIndex == 4)
            {
                listView1.View = View.List ;
            }
        }

        private void tpEmployees_Click(object sender, EventArgs e)
        {

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem selectedItem in listView1.SelectedItems)
            {
                listView1.Items.Remove(selectedItem);
            }

            MessageBox.Show("Selected Employee Deleted Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void deleteAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            MessageBox.Show("All Employees Deleted Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string idToUpdate = txtSearchToUpdate.Text.Trim();

            if (string.IsNullOrEmpty(idToUpdate))
            {
                MessageBox.Show("Please enter an ID to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool found = false;

            foreach (ListViewItem item in listView1.Items)
            {
                if (item.Text == idToUpdate) 
                {
                    while (item.SubItems.Count < 7)
                        item.SubItems.Add(string.Empty);

                    item.Text = idToUpdate;
                   
                    
                    item.SubItems[1].Text = utxtFirstName.Text.Trim() + " " + utxtLastName.Text.Trim();
                    
                    item.SubItems[2].Text = numcAge.Value.ToString();
                    item.SubItems[3].Text = umtextPhoneNumber.Text.Trim();
                    item.SubItems[4].Text = (ucbGender.SelectedIndex >= 0) ? ucbGender.Text : "";
                    item.ImageIndex = (ucbGender.SelectedIndex >= 0) ? ucbGender.SelectedIndex : 0;
                    item.SubItems[5].Text = utxtEmail.Text.Trim();
                    item.SubItems[6].Text = utxtAddress.Text.Trim();
                    
                    found = true;
                    break; 
                }
            }

            if (!found)
            {
                MessageBox.Show("ID not found in the list.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            string idToSearch = txtFindEmployee.Text.Trim();

            if (string.IsNullOrEmpty(idToSearch))
            {
                MessageBox.Show("Please enter an ID to search.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool found = false;

            foreach (ListViewItem item in listView1.Items)
            {
                if (item.Text == idToSearch)
                {
                    lblID.Text = item.Text;
                    lblName.Text = item.SubItems[1].Text;
                    lblAge.Text = item.SubItems[2].Text;
                    lblPhoneNumber.Text = item.SubItems[3].Text;
                    lblGender.Text = item.SubItems[4].Text;
                    lblEmail.Text = item.SubItems[5].Text;
                    lblAddress.Text = item.SubItems[6].Text;

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                MessageBox.Show("ID not found in the list.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void txtFirstName_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Form Reseted Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Reset();
        }

        private void btnRandom_Click(object sender, EventArgs e)
        {
            for (byte i = 1; i <= 10; i++)
            {
                ListViewItem item = new ListViewItem(i.ToString());

                if (i % 2 == 0)
                    item.ImageIndex = 0;

                else
                    item.ImageIndex = 1;

                item.SubItems.Add("Person " + i.ToString());
                item.SubItems.Add((i + 18).ToString());
                listView1.Items.Add(item);
            }
        }

        private void txtIDtoUpdate_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsearchInfo_Click(object sender, EventArgs e)
        {

            string idToSearch = txtSearchToUpdate.Text.Trim();

            if (string.IsNullOrEmpty(idToSearch))
            {
                MessageBox.Show("Please enter an ID to search.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool found = false;

            foreach (ListViewItem item in listView1.Items)
            {
                if (item.Text == idToSearch)
                {
                    lblID.Text = item.Text;
                    lblName.Text = item.SubItems[1].Text;
                    lblAge.Text = item.SubItems[2].Text;
                    lblPhoneNumber.Text = item.SubItems[3].Text;
                    lblGender.Text = item.SubItems[4].Text;
                    lblEmail.Text = item.SubItems[5].Text;
                    lblAddress.Text = item.SubItems[6].Text;

                    found = true;
                    MessageBox.Show("You can now update the information.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Enable();
                    break;
                }
            }

            if (!found)
            {
                MessageBox.Show("ID not found in the list.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
