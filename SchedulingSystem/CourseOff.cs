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
    public partial class CourseOff : Form
    {
        public CourseOff()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            CurriculumManagement curriculum = new CurriculumManagement();
            curriculum.Show();
            this.Hide();
        }
    }
}
