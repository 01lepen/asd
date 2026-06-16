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
    public partial class OrdersForm : Form
    {
        DemFormsEntities conn = new DemFormsEntities();
        public OrdersForm()
        {
            InitializeComponent();
            var orders = conn.Orders.ToList();
            dg_orders.DataSource = orders.Select(o => new
            {
                Номер_Заказа = o.ID,
                Дата_Заказа = o.Date_order,
                Дата_Доставки = o.Date_Delivery,
                Код_Получения = o.Code,
                Статус = o.Status,
                Адрес_ПВЗ = o.Pickup_points.Adress,       
                ФИО_Заказчика = o.Users.FIO,               
                Детали_Заказа = String.Join(" , ", o.Order_Parts.Select(op =>
                    op.Products.Article + " " + op.Count + " шт."))
            }).ToList();
        }

        private void bt_redakt_Click(object sender, EventArgs e)
        {
            RedOrders red = new RedOrders();
            this.Hide();
            red.ShowDialog();
            this.Show();
        }
    }
}
