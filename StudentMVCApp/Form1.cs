using StudentMVCApp.Controller;
using StudentMVCApp.Model;

namespace StudentMVCApp
{
    public partial class Form1 : Form
    {
        private readonly StudentController _controller;
        public Form1()
        {
            InitializeComponent();
            _controller = new StudentController(new StudentRepository());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var Student = new Student
            {
                Id = DateTime.Now.Millisecond,
                FullName = txtName.Text,
                Age = int.TryParse(txtAge.Text, out int age) ? age : 0
            };

            string result = _controller.AddStudent(Student);
            MessageBox.Show(result);
            txtName.Clear();
            txtAge.Clear();

        }
        private void btnViewAll_Click(object sender, EventArgs e)
        {
            lstStudents.Items.Clear();

            var students = _controller.GetAllStudents();
            foreach (var student in students)
            {
                lstStudents.Items.Add(new ListViewItem($"{student.Id} - {student.FullName}, Age: {student.Age}"));
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstStudents.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a student to edit.");
                return;
            }
            var selectedItem = lstStudents.SelectedItems[0];
            var parts = selectedItem.Text.Split(new[] { '-' }, 2);
            if (parts.Length < 2)
            {
                MessageBox.Show("Invalid student selection.");
                return;
            }
            int studentId = int.Parse(parts[0].Trim());
            var student = new Student
            {
                Id = studentId,
                FullName = txtName.Text,
                Age = int.TryParse(txtAge.Text, out int age) ? age : 0
            };
            string result = _controller.UpdateStudent(student);
            MessageBox.Show(result);
            btnViewAll_Click(sender, e);
        }
        


        private void lstStudents_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lstStudents.Items.Clear();
            string searchText = txtSearchBar.Text.ToLower();
            var students = _controller.GetAllStudents();
            foreach (var student in students)
            {
                if (student.FullName.ToLower().Contains(searchText))
                {
                    lstStudents.Items.Add($"{student.Id} - {student.FullName}, Age: {student.Age}");
                }
            }
            if (lstStudents.Items.Count == 0)
            {
                lstStudents.Items.Add("No students found.");
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            var selectedItems = lstStudents.SelectedItems;
            if (selectedItems != null)
            {
                lstStudents.Items.Remove(selectedItems[0]);
                MessageBox.Show("Student has been deleted.");
            }
            else
            {
                MessageBox.Show("Please select a student to delete.");
            }
            
        }
    }
}


