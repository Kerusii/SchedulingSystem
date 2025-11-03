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
    public partial class ViewCurriculum : Form
    {
        public ViewCurriculum()
        {
            InitializeComponent();

        }


        private void button6_Click(object sender, EventArgs e)
        {
            CurriculumManagement curriculum = new CurriculumManagement();
            curriculum.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            Home home = new Home();
            home.Show();
            this.Hide();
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
    }
}
