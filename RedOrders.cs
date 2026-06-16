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
    public partial class RedOrders : Form
    {
        DemFormsEntities conn = new DemFormsEntities();
        public RedOrders()
        {
            InitializeComponent();
            dg_RedaktOrder.DataSource = conn.Orders.ToList();
        }

        private void bt_save_Click(object sender, EventArgs e)
        {
            conn.SaveChanges();
        }
    }
}
