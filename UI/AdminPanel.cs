using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class AdminPanel : Form
    {
        public AdminPanel()
        {
            InitializeComponent();
        }
         Form1 f;
        public AdminPanel(Form1 login):this()
        {
            f = login;
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
         
        }

        private void logoutBtn_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            //f.AdminProfile = this;
            f.Show();
        }
    }
}
