using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DEM
{
    public partial class ProductsForm : Form
    {
        DemFormsEntities conn = new DemFormsEntities();
        public ProductsForm()
        {
            InitializeComponent();
            if (Form1.authUser != null)
            {
                lb_user.Text = Form1.authUser.FIO;
            }
            else
            {
                lb_user.Text = "Гость";
            }
            dg_Products.DataSource = conn.Products.Select(c => new
            {
                Артикул = c.Article,
                Название = c.Name_products.Name,
                Цена = c.Cost,
                Поставщик = c.Providers.Name,
                Производитель = c.Makers.Name,
                Категория = c.Categories.Name,
                Скидка = c.Sale,
                Количество_на_складе = c.Count,
                Описание = c.Description,
                Фото = c.Image
            }).ToList();

            if (Form1.authUser != null)
            {
                gp_filter.Visible = true;
                if (Form1.authUser?.ID_Role == 1)
                {
                    bt_redact.Visible = true;
                    bt_zakaz.Visible = true;
                }
                else
                {
                    bt_redact.Visible = false;
                    bt_zakaz.Visible = true;
                }
            }
            else { bt_redact.Visible = false; bt_zakaz.Visible = false;}
        }

        private void bt_zakaz_Click(object sender, EventArgs e)
        {
            OrdersForm orders = new OrdersForm();
            this.Hide();
            orders.ShowDialog();
            this.Show();
        }

        private void bt_redact_Click(object sender, EventArgs e)
        {
            ProductsAddForm add = new ProductsAddForm();
            this.Hide();
            add.ShowDialog();
            this.Show();
        }
    }
}