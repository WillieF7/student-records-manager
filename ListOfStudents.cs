using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ITPCA_Project_Q2
{
    public static class ListOfStudents
    {
        public static List<Student> students = new List<Student>();
        public static void WriteText()
        {
            StreamWriter writer = new StreamWriter("ListOfStudent.txt",false);
            
            for (int i = 0;i<students.Count;i++)
            {
                writer.WriteLine($"{students[i].name}+{students[i].lastName}+{students[i].sponsorName}+{students[i].dateOfBirth}+{students[i].dateJoined}+{students[i].nationality}");
            }
            writer.Close();
        }

        public static void ReadText()
        {
            try
            {
                students.Clear();
                StreamReader reader = new StreamReader("ListOfStudent.txt");
                string line = reader.ReadLine();
                while (string.IsNullOrEmpty(line)==false && string.IsNullOrWhiteSpace(line)==false)
                {
                    string[] lineSegments = line.Split('+');
                    Student student = new Student();
                    student.name = lineSegments[0];
                    student.lastName = lineSegments[1];
                    student.sponsorName = lineSegments[2];
                    student.dateOfBirth = DateTime.Parse(lineSegments[3]);
                    student.dateJoined = DateTime.Parse(lineSegments[4]);
                    student.nationality = lineSegments[5];
                    line = reader.ReadLine();
                    students.Add(student);
                }
                reader.Close();
                if(students.Count == 0)
                {
                    MessageBox.Show("There aren't any students to display");
                }
            }
            catch(FileNotFoundException ex)
            {
                MessageBox.Show("There aren't any students to display");
            }
        }
        
    }

    public class Student
    {
        public string name;
        public string lastName;
        public string sponsorName;
        public DateTime dateOfBirth;
        public DateTime dateJoined;
        public string nationality;
    }
}
