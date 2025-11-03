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
    public partial class FacultyLoading : Form
    {
        public FacultyLoading()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            panel1.Controls.Clear();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            CurriculumManagement curriculummanagement = new CurriculumManagement();
            curriculummanagement.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            Instructor instructor = new Instructor();
            instructor.Show();
            this.Hide();
        }
        private void button2_Click(object sender, EventArgs e)
        {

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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

