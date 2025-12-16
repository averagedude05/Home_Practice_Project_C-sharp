using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace UI
{ 
    public partial class Form1 : Form
    {
        public AdminPanel AdminProfile{private get; set;}
        public Form1()
        {
            InitializeComponent();

        }
        private void signinBtn_Click(object sender, EventArgs e)
        {

        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string userName = "admin";
            string pass = "1234";
            if (tbUserName.Text == userName && tbPass.Text == pass)
            {
                if (AdminProfile == null)
                {
                    AdminProfile = new AdminPanel(this);
                }
                this.Hide();

                AdminProfile.Show();
                tbUserName.Text = "";
                tbPass.Text = "";
            }
        }
    }
}
