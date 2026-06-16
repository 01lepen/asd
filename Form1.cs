using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DEM
{
    public partial class Form1 : Form
    {
        DemFormsEntities conn = new DemFormsEntities();
        public static Users authUser = null;
        public Form1()
        {
            InitializeComponent();
        }

        private void bt_login_Click(object sender, EventArgs e)
        {
            try
            {
                authUser = conn.Users.Where(c => c.Login == tb_login.Text && c.Password == tb_password.Text).FirstOrDefault();
                if (authUser != null)
                {
                    ProductsForm products = new ProductsForm();
                    this.Hide();
                    products.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                    tb_password.Text = "";
                }
            }
            catch
            {
               
            }
        }

        private void bt_guest_Click(object sender, EventArgs e)
        {
            ProductsForm products = new ProductsForm();
            this.Hide();
            products.ShowDialog();
            this.Show();
        }
    }
}
