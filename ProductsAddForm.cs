using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DEM
{
    public partial class ProductsAddForm : Form
    {
        DemFormsEntities conn = new DemFormsEntities(); 
        public ProductsAddForm()
        {
            InitializeComponent();
            dg_add.DataSource = conn.Products.Select(c => new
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
        }

        private void bt_save_Click(object sender, EventArgs e)
        {
            conn.SaveChanges();
        }
    }
}
