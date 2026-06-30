using System;
using System.Drawing;
using System.Windows.Forms;
using МиСПИС_КП;

namespace FurnitureApp
{
    public class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Разработчик: Черных Н.М, бОИС-241";
            this.Size = new Size(450, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            Button btnOrders = new Button { Text = "Заказы", Location = new Point(120, 50), Width = 140, Height = 40 };
            Button btnWarehouse = new Button { Text = "Склад", Location = new Point(120, 110), Width = 140, Height = 40 };
            Button btnExit = new Button { Text = "Выход", Location = new Point(120, 180), Width = 140, Height = 40 };

            btnOrders.Click += (s, e) => { this.Hide(); new OrdersForm().ShowDialog(); this.Show(); };
            btnWarehouse.Click += (s, e) => { this.Hide(); new WarehouseForm().ShowDialog(); this.Show(); };
            btnExit.Click += (s, e) => Application.Exit();

            this.Controls.AddRange(new Control[] { btnOrders, btnWarehouse, btnExit });
        }
    }
}