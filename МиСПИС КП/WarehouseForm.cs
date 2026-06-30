using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureApp
{
    public class WarehouseForm : Form
    {
        private DataGridView dgvMaterials;
        private Button btnSave, btnDelete, btnAdd;
        private TextBox txtName, txtUnit, txtStock, txtMinStock, txtPrice;
        private DataService ds = new DataService();
        private DataTable materialsTable;

        public WarehouseForm()
        {
            InitializeComponent();
            LoadMaterials();
        }

        private void InitializeComponent()
        {
            this.Text = "Склад материалов";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            // Таблица материалов
            dgvMaterials = new DataGridView { Location = new Point(10, 10), Width = 600, Height = 430 };
            dgvMaterials.ReadOnly = false;
            dgvMaterials.AllowUserToAddRows = false;
            dgvMaterials.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;

            // Панель добавления (справа)
            GroupBox grpAdd = new GroupBox { Text = "Добавить материал", Location = new Point(620, 10), Width = 250, Height = 250 };

            Label lblName = new Label { Text = "Название:", Location = new Point(10, 25), AutoSize = true };
            txtName = new TextBox { Location = new Point(100, 22), Width = 140 };

            Label lblUnit = new Label { Text = "Ед. изм.:", Location = new Point(10, 55), AutoSize = true };
            txtUnit = new TextBox { Location = new Point(100, 52), Width = 140 };

            Label lblStock = new Label { Text = "Остаток:", Location = new Point(10, 85), AutoSize = true };
            txtStock = new TextBox { Location = new Point(100, 82), Width = 140 };

            Label lblMin = new Label { Text = "Мин. запас:", Location = new Point(10, 115), AutoSize = true };
            txtMinStock = new TextBox { Location = new Point(100, 112), Width = 140 };

            Label lblPrice = new Label { Text = "Цена за ед.:", Location = new Point(10, 145), AutoSize = true };
            txtPrice = new TextBox { Location = new Point(100, 142), Width = 140 };

            btnAdd = new Button { Text = "Добавить", Location = new Point(100, 180), Width = 100 };
            btnAdd.Click += BtnAdd_Click;

            grpAdd.Controls.AddRange(new Control[] { lblName, txtName, lblUnit, txtUnit, lblStock, txtStock,
            lblMin, txtMinStock, lblPrice, txtPrice, btnAdd });

            // Кнопки сохранения/удаления
            btnSave = new Button { Text = "Сохранить изменения", Location = new Point(10, 450), Width = 150 };
            btnSave.Click += BtnSave_Click;

            btnDelete = new Button { Text = "Удалить выделенный", Location = new Point(170, 450), Width = 150 };
            btnDelete.Click += BtnDelete_Click;

            this.Controls.AddRange(new Control[] { dgvMaterials, grpAdd, btnSave, btnDelete });
        }

        private void LoadMaterials()
        {
            materialsTable = ds.LoadMaterials();
            dgvMaterials.DataSource = materialsTable;
            if (dgvMaterials.Columns["material_id"] != null)
                dgvMaterials.Columns["material_id"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                string unit = txtUnit.Text.Trim();
                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(unit))
                {
                    MessageBox.Show("Введите название и единицу измерения.");
                    return;
                }
                decimal stock = decimal.Parse(txtStock.Text);
                decimal min = decimal.Parse(txtMinStock.Text);
                decimal price = decimal.Parse(txtPrice.Text);

                ds.AddMaterial(name, unit, stock, min, price);
                MessageBox.Show("Материал добавлен.");
                // Очистить поля
                txtName.Clear(); txtUnit.Clear(); txtStock.Clear(); txtMinStock.Clear(); txtPrice.Clear();
                LoadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            dgvMaterials.EndEdit();
            DataTable changes = ((DataTable)dgvMaterials.DataSource).GetChanges();
            if (changes != null)
            {
                ds.SaveMaterials(materialsTable);
                MessageBox.Show("Изменения сохранены.");
                LoadMaterials();
            }
            else
            {
                MessageBox.Show("Нет изменений для сохранения.");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMaterials.CurrentRow == null || dgvMaterials.CurrentRow.IsNewRow) return;
            if (MessageBox.Show("Удалить материал?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int matId = Convert.ToInt32(dgvMaterials.CurrentRow.Cells["material_id"].Value);
                ds.DeleteMaterial(matId);
                LoadMaterials();
                MessageBox.Show("Материал удалён.");
            }
        }
    }
}