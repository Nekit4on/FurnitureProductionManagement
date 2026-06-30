using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureApp
{
    public class OrderEditForm : Form
    {
        private ComboBox cmbProduct;
        private DateTimePicker dtpPlanned;
        private TextBox txtCost;
        private Button btnSave, btnCancel;

        // Новые поля для клиента
        private TextBox txtClientName, txtClientPhone, txtClientAddress;

        private DataService ds = new DataService();
        private DataTable products;
        private int currentStaffId = 1; // менеджер по умолчанию

        public OrderEditForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.Text = "Новый заказ";
            this.Size = new Size(400, 320);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // --- Клиент ---
            Label lblClient = new Label { Text = "Клиент (ФИО):", Location = new Point(15, 15), AutoSize = true };
            txtClientName = new TextBox { Location = new Point(150, 12), Width = 200 };

            Label lblPhone = new Label { Text = "Телефон:", Location = new Point(15, 45), AutoSize = true };
            txtClientPhone = new TextBox { Location = new Point(150, 42), Width = 200 };

            Label lblAddr = new Label { Text = "Адрес:", Location = new Point(15, 75), AutoSize = true };
            txtClientAddress = new TextBox { Location = new Point(150, 72), Width = 200 };

            // --- Изделие ---
            Label lblProduct = new Label { Text = "Изделие:", Location = new Point(15, 110), AutoSize = true };
            cmbProduct = new ComboBox { Location = new Point(150, 107), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbProduct.SelectedIndexChanged += CmbProduct_SelectedIndexChanged;

            // --- Дата ---
            Label lblDate = new Label { Text = "План. дата:", Location = new Point(15, 145), AutoSize = true };
            dtpPlanned = new DateTimePicker { Location = new Point(150, 142), Width = 200, MinDate = DateTime.Today };

            // --- Стоимость ---
            Label lblCost = new Label { Text = "Стоимость (руб):", Location = new Point(15, 180), AutoSize = true };
            txtCost = new TextBox { Location = new Point(150, 177), Width = 200, ReadOnly = true };

            // --- Кнопки ---
            btnSave = new Button { Text = "Сохранить", Location = new Point(100, 225), Width = 90 };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button { Text = "Отмена", Location = new Point(210, 225), Width = 90 };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.AddRange(new Control[] { lblClient, txtClientName, lblPhone, txtClientPhone,
            lblAddr, txtClientAddress, lblProduct, cmbProduct, lblDate, dtpPlanned,
            lblCost, txtCost, btnSave, btnCancel });
        }

        private void LoadProducts()
        {
            products = ds.LoadProducts();
            cmbProduct.DataSource = products;
            cmbProduct.DisplayMember = "name";
            cmbProduct.ValueMember = "product_id";
        }

        private void CmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue != null && products != null)
            {
                DataRow[] rows = products.Select($"product_id = {(int)cmbProduct.SelectedValue}");
                if (rows.Length > 0)
                    txtCost.Text = rows[0]["standard_price"].ToString();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string clientName = txtClientName.Text.Trim();
            string clientPhone = txtClientPhone.Text.Trim();
            string clientAddr = txtClientAddress.Text.Trim();

            if (string.IsNullOrEmpty(clientName) || string.IsNullOrEmpty(clientPhone))
            {
                MessageBox.Show("Введите ФИО и телефон клиента.");
                return;
            }
            if (cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Выберите изделие.");
                return;
            }

            try
            {
                // Добавляем клиента
                int clientId = ds.AddClient(clientName, clientPhone, clientAddr);

                int productId = (int)cmbProduct.SelectedValue;
                decimal totalCost = decimal.Parse(txtCost.Text);
                DateTime planned = dtpPlanned.Value;

                ds.AddOrder(clientId, currentStaffId, productId, planned, totalCost);
                MessageBox.Show("Заказ добавлен.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }
    }
}