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
    public partial class Main : Form
    {

        private void Main_Load(object sender, EventArgs e)
        {
            ListOfStudents.ReadText();
        }

        public Main()
        {
            InitializeComponent();          
        }

        private void btAddStudents_Click(object sender, EventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Hide();
        }

        private void btShowStudents_Click(object sender, EventArgs e)
        {
            Eduvos_Students eduvos_Students = new Eduvos_Students();
            eduvos_Students.Show();
            this.Hide();
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
