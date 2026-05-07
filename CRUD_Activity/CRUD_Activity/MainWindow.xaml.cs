using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CRUD_Activity
{
    public partial class MainWindow : Window
    {
        public List<Student> Students { get; }
        public class Student
        {
            public string Name { get; set; }
            public string StudentID { get; set; }
            public string YearLevel { get; set; }
            public string Section { get; set; }
        }
        
        public MainWindow()
        {
            InitializeComponent();
            Students = new List<Student>();
            DataContext = this;
        }

        // Event Handlers
        private void txtName_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }

        private void txtID_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }

        private void txtLevel_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtSection_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtName.Text != "" &&
                    txtID.Text != "" &&
                    txtLevel.Text != "" &&
                    txtSection.Text != "")
                {
                    Students.Add(new Student
                    {
                        Name = txtName.Text,
                        StudentID = txtID.Text,
                        YearLevel = txtLevel.Text,
                        Section = txtSection.Text
                    });

                    StudentsDataGrid.Items.Refresh();

                    txtName.Text = "";
                    txtID.Text = "";
                    txtLevel.Text = "";
                    txtSection.Text = "";
                }
                else
                {
                    MessageBox.Show("Please fill in all fields.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void updateButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void removeButton_Click(object sender, RoutedEventArgs e)
        {
            Student selectedStudent = StudentsDataGrid.SelectedItem as Student;
            if (selectedStudent != null)
            {
                Students.Remove(selectedStudent);
                StudentsDataGrid.Items.Refresh();
                MessageBox.Show("Student successfully removed!");
            }
            else
            {
                MessageBox.Show("Please select a student to remove.");
            }

        }

        private void clearButton_Click(object sender, RoutedEventArgs e)
        {
            txtName.Clear();
            txtID.Clear();
            txtLevel.Clear();
            txtSection.Clear();

        }

    }
}
