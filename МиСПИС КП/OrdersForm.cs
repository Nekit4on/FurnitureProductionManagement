using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using МиСПИС_КП;

namespace FurnitureApp
{
    public class OrdersForm : Form
    {
        private DataGridView dgvOrders;
        private ComboBox cmbFilter;
        private Button btnAdd, btnStatus, btnDelete, btnRefresh;
        private DataService ds = new DataService();
        private ComboBox cmbNewStatus; // для смены статуса

        public OrdersForm()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void InitializeComponent()
        {
            this.Text = "Управление заказами";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            // Фильтр
            Label lblFilter = new Label { Text = "Фильтр по статусу:", Location = new Point(10, 10), AutoSize = true };
            cmbFilter = new ComboBox { Location = new Point(130, 7), Width = 150 };
            cmbFilter.Items.AddRange(new string[] { "Все", "Принят", "В производстве", "Готов", "Доставлен" });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += (s, e) => LoadOrders();

            // Таблица
            dgvOrders = new DataGridView { Location = new Point(10, 40), Width = 760, Height = 370 };
            dgvOrders.ReadOnly = true;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Кнопки
            btnAdd = new Button { Text = "Добавить заказ", Location = new Point(10, 420), Width = 120 };
            btnAdd.Click += BtnAdd_Click;

            cmbNewStatus = new ComboBox { Location = new Point(140, 420), Width = 120 };
            cmbNewStatus.Items.AddRange(new string[] { "Принят", "В производстве", "Готов", "Доставлен" });
            cmbNewStatus.SelectedIndex = 0;

            btnStatus = new Button { Text = "Изменить статус", Location = new Point(270, 420), Width = 120 };
            btnStatus.Click += BtnStatus_Click;

            btnDelete = new Button { Text = "Удалить заказ", Location = new Point(400, 420), Width = 120 };
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = new Button { Text = "Обновить", Location = new Point(530, 420), Width = 100 };
            btnRefresh.Click += (s, e) => LoadOrders();

            this.Controls.AddRange(new Control[] { lblFilter, cmbFilter, dgvOrders,
                btnAdd, cmbNewStatus, btnStatus, btnDelete, btnRefresh });
        }

        private void LoadOrders()
        {
            string filter = cmbFilter.SelectedItem.ToString() == "Все" ? null : cmbFilter.SelectedItem.ToString();
            DataTable dt = ds.LoadOrders(filter);
            dgvOrders.DataSource = dt;
            // Скрыть колонку order_id? можно оставить, но лучше скрыть для пользователя
            if (dgvOrders.Columns["order_id"] != null)
                dgvOrders.Columns["order_id"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            OrderEditForm editForm = new OrderEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
                LoadOrders();
        }

        private void BtnStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["order_id"].Value);
            string newStatus = cmbNewStatus.SelectedItem.ToString();
            ds.UpdateOrderStatus(orderId, newStatus);
            LoadOrders();
            MessageBox.Show("Статус обновлён.");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            if (MessageBox.Show("Удалить заказ?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["order_id"].Value);
                ds.DeleteOrder(orderId);
                LoadOrders();
                MessageBox.Show("Заказ удалён.");
            }
        }
    }
}