//Willem Fensham-DV.2023.L9N7Y1//

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ITPCA_Project_Q2
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtName.Text)|| string.IsNullOrEmpty(txtLastName.Text)|| string.IsNullOrEmpty(txtSponsorName.Text)|| string.IsNullOrEmpty(txtDOB.Text)|| string.IsNullOrEmpty(txtJoinDate.Text)|| string.IsNullOrEmpty(txtNationality.Text))
            {
                MessageBox.Show($"Please enter valid information", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                Student student = new Student();
                student.name = txtName.Text;
                student.lastName = txtLastName.Text;
                student.sponsorName = txtSponsorName.Text;
                student.dateOfBirth = DateTime.ParseExact(txtDOB.Text, "MM.dd.yyyy", null);
                student.dateJoined = DateTime.ParseExact(txtJoinDate.Text, "MM.dd.yyyy", null);
                student.nationality = txtNationality.Text;
                ListOfStudents.students.Add(student);
                ListOfStudents.WriteText();
                txtName.Clear();
                txtLastName.Clear();
                txtSponsorName.Clear();
                txtDOB.Clear();
                txtJoinDate.Clear();
                txtNationality.Clear();
                MessageBox.Show($"Student registered successfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch(FormatException ex)
            {
                MessageBox.Show($"Please use format MM.DD.YYYY", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            Main main = new Main();
            main.Show();
            this.Close();
        }
    }
}
