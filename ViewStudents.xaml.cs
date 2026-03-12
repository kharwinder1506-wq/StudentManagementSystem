using System.Collections.Generic;
using System.Windows;

namespace StudentManagementSystem
{
    public partial class ViewStudents : Window
    {
        public ViewStudents()
        {
            InitializeComponent();

            DatabaseHelper db = new DatabaseHelper();
            List<Student> students = db.GetStudents();

            studentListView.ItemsSource = students;
        }

        private void UpdateStudent_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Update function coming soon");
        }

        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Delete function coming soon");
        }
    }

    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Course { get; set; } = "";
    }
}
