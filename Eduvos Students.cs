//Willem Fensham-DV.2023.L9N7Y1//

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ITPCA_Project_Q2
{
    public partial class Eduvos_Students : Form
    {
        public Eduvos_Students()
        {
            InitializeComponent();
        }

        int pageNum = 1;

        private void PopulateForm()
        {
            Student student = ListOfStudents.students[pageNum - 1];
            txtName.Text = student.name;
            txtLastName .Text = student.lastName;
            txtSponsorName.Text = student.sponsorName;
            txtDOB.Text=student.dateOfBirth.ToString("MM.dd.yyyy");
            txtJoinDate.Text = student.dateJoined.ToString("MM.dd.yyyy");
            txtNationality.Text = student.nationality;
            lblPageNum.Text = $"{pageNum}/{ListOfStudents.students.Count}";
        }
         private void Eduvos_Students_Load(object sender, EventArgs e)
        {
            ListOfStudents.ReadText();
            if (ListOfStudents.students.Count > 0)
            {
                PopulateForm();
            }
        }

        private void btPageRight_Click(object sender, EventArgs e)
        {
            if (pageNum < ListOfStudents.students.Count)
            {
                pageNum++;
                PopulateForm();
            }
            else
            {
                MessageBox.Show("There aren't anymore students to display");
            }
        }

        private void btPageLeft_Click(object sender, EventArgs e)
        {
            if (pageNum > 1)
            {
                pageNum--;
                PopulateForm();
            }
        }

        private void btBack_Click(object sender, EventArgs e)
        {
            Main main = new Main();
            main.Show();
            this.Close();
        }

        private void btDelete_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show($"Are you sure you want to delete the record of this student", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (res == DialogResult.Yes)
            {
                ListOfStudents.students.RemoveAt(pageNum - 1);
                ListOfStudents.WriteText();
                pageNum = 1;
                if (ListOfStudents.students.Count > 0)
                {
                    PopulateForm();
                }
                else
                {
                    Main main = new Main();
                    main.Show();
                    this.Close();
                }
            }
        }
    }
}
