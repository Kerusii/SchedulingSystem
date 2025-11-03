namespace SchedulingSystem
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            if (username == "admin" && password == "admin123")
            {
                MessageBox.Show("Login Successfully!");

                Home home = new Home();
                home.Show();
                this.Hide();
            }

            else
            {
                MessageBox.Show("Login Failed");
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            SignUp signup  = new SignUp();
            signup.Show();
            this.Hide();
        }
    }
}
