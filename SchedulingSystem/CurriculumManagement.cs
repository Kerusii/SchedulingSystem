using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchedulingSystem
{
    public partial class CurriculumManagement : Form
    {
        public CurriculumManagement()
        {
            InitializeComponent();
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            FacultyLoading faculty = new FacultyLoading();
            faculty.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            Instructor instructor = new Instructor();
            instructor.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );
            if (result == DialogResult.OK)
            {
                MessageBox.Show("You have been logged out successfully!", "Logout",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                Login login = new Login();
                login.Show();
            }
            else
            {
                MessageBox.Show("Logout cancelled.", "Cancelled", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
        }
        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            ViewCurriculum viewCur = new ViewCurriculum();
            viewCur.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            CourseOff courseOff = new CourseOff();
            courseOff.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            CourseSched coursesched = new CourseSched();
            coursesched.Show();
            this.Hide();
        }
    }
}
