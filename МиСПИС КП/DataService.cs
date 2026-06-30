using Npgsql;
using System;
using System.Data;

namespace FurnitureApp
{
    public class DataService
    {
        private PostgresConnector pg = new PostgresConnector();

        // Проверка логина/пароля
        public bool CheckLogin(string login, string password)
        {
            pg.OpenConnection();
            string sql = "SELECT COUNT(*) FROM staff WHERE login = @login AND password = @pass";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, pg.GetConnection());
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@pass", password); 
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            pg.CloseConnection();
            return count > 0;
        }

        // Загрузка заказов с клиентами и изделиями (опционально фильтр по статусу)
        public DataTable LoadOrders(string statusFilter = null)
        {
            pg.OpenConnection();
            string query = @"SELECT o.order_id, c.full_name AS client, p.name AS product,
                                    o.status, o.order_date, o.planned_completion_date
                             FROM orders o
                             JOIN clients c ON o.client_id = c.client_id
                             JOIN products p ON o.product_id = p.product_id";
            if (!string.IsNullOrEmpty(statusFilter))
                query += " WHERE o.status = @status";
            NpgsqlCommand cmd = new NpgsqlCommand(query, pg.GetConnection());
            if (!string.IsNullOrEmpty(statusFilter))
                cmd.Parameters.AddWithValue("@status", statusFilter);
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            pg.CloseConnection();
            return dt;
        }

        // Изменение статуса заказа
        public void UpdateOrderStatus(int orderId, string newStatus)
        {
            pg.OpenConnection();
            string sql = "UPDATE orders SET status = @status WHERE order_id = @id";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, pg.GetConnection());
            cmd.Parameters.AddWithValue("@status", newStatus);
            cmd.Parameters.AddWithValue("@id", orderId);
            cmd.ExecuteNonQuery();
            pg.CloseConnection();
        }

        // Удаление заказа
        public void DeleteOrder(int orderId)
        {
            pg.OpenConnection();
            string sql = "DELETE FROM orders WHERE order_id = @id";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, pg.GetConnection());
            cmd.Parameters.AddWithValue("@id", orderId);
            cmd.ExecuteNonQuery();
            pg.CloseConnection();
        }

        // Добавление нового заказа
        public void AddOrder(int clientId, int staffId, int productId, DateTime plannedDate, decimal totalCost)
        {
            pg.OpenConnection();
            string sql = @"INSERT INTO orders (client_id, staff_id, product_id, status, order_date, planned_completion_date, total_cost)
                           VALUES (@cl, @st, @pr, 'Принят', CURRENT_DATE, @plan, @cost)";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, pg.GetConnection());
            cmd.Parameters.AddWithValue("@cl", clientId);
            cmd.Parameters.AddWithValue("@st", staffId);
            cmd.Parameters.AddWithValue("@pr", productId);
            cmd.Parameters.AddWithValue("@plan", plannedDate);
            cmd.Parameters.AddWithValue("@cost", totalCost);
            cmd.ExecuteNonQuery();
            pg.CloseConnection();
        }

        // Загрузка клиентов для выпадающего списка
        public DataTable LoadClients()
        {
            pg.OpenConnection();
            string sql = "SELECT client_id, full_name FROM clients ORDER BY full_name";
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, pg.GetConnection());
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            pg.CloseConnection();
            return dt;
        }

        // Загрузка изделий для выпадающего списка
        public DataTable LoadProducts()
        {
            pg.OpenConnection();
            string sql = "SELECT product_id, name, standard_price FROM products ORDER BY name";
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, pg.GetConnection());
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            pg.CloseConnection();
            return dt;
        }

        // Загрузка материалов (склад)
        public DataTable LoadMaterials()
        {
            pg.OpenConnection();
            string sql = "SELECT material_id, name, unit, current_stock, min_stock, price_per_unit FROM materials ORDER BY name";
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, pg.GetConnection());
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            pg.CloseConnection();
            return dt;
        }

        // Сохранение изменений по складу (добавление, обновление)
        public void SaveMaterials(DataTable dt)
        {
            pg.OpenConnection();
            foreach (DataRow row in dt.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                if (row.RowState == DataRowState.Added)
                {
                    string sql = @"INSERT INTO materials (name, unit, current_stock, min_stock, price_per_unit)
                                   VALUES (@n, @u, @cs, @ms, @p)";
                    NpgsqlCommand cmd = new NpgsqlCommand(sql, pg.GetConnection());
                    cmd.Parameters.AddWithValue("@n", row["name"]);
                    cmd.Parameters.AddWithValue("@u", row["unit"]);
                    cmd.Parameters.AddWithValue("@cs", row["current_stock"]);
                    cmd.Parameters.AddWithValue("@ms", row["min_stock"]);
                    cmd.Parameters.AddWithValue("@p", row["price_per_unit"]);
                    cmd.ExecuteNonQuery();
                }
                else if (row.RowState == DataRowState.Modified)
                {
                    string sql = @"UPDATE materials SET name=@n, unit=@u, current_stock=@cs, min_stock=@ms, price_per_unit=@p
                                   WHERE material_id = @id";
                    NpgsqlCommand cmd = new NpgsqlCommand(sql, pg.GetConnection());
                    cmd.Parameters.AddWithValue("@n", row["name"]);
                    cmd.Parameters.AddWithValue("@u", row["unit"]);
                    cmd.Parameters.AddWithValue("@cs", row["current_stock"]);
                    cmd.Parameters.AddWithValue("@ms", row["min_stock"]);
                    cmd.Parameters.AddWithValue("@p", row["price_per_unit"]);
                    cmd.Parameters.AddWithValue("@id", row["material_id"]);
                    cmd.ExecuteNonQuery();
                }
            }
            pg.CloseConnection();
        }

        // Удаление материала по id
        public void DeleteMaterial(int materialId)
        {
            pg.OpenConnection();
            string sql = "DELETE FROM materials WHERE material_id = @id";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, pg.GetConnection());
            cmd.Parameters.AddWithValue("@id", materialId);
            cmd.ExecuteNonQuery();
            pg.CloseConnection();
        }
        public int AddClient(string fullName, string phone, string address)
        {
            pg.OpenConnection();
            string sql = @"INSERT INTO clients (full_name, phone, address) 
                   VALUES (@name, @phone, @addr) RETURNING client_id";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, pg.GetConnection());
            cmd.Parameters.AddWithValue("@name", fullName);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@addr", (object)address ?? DBNull.Value);
            int newId = Convert.ToInt32(cmd.ExecuteScalar());
            pg.CloseConnection();
            return newId;
        }

        public int AddMaterial(string name, string unit, decimal currentStock, decimal minStock, decimal price)
        {
            pg.OpenConnection();
            string sql = @"INSERT INTO materials (name, unit, current_stock, min_stock, price_per_unit)
                   VALUES (@n, @u, @cs, @ms, @p) RETURNING material_id";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, pg.GetConnection());
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@u", unit);
            cmd.Parameters.AddWithValue("@cs", currentStock);
            cmd.Parameters.AddWithValue("@ms", minStock);
            cmd.Parameters.AddWithValue("@p", price);
            int newId = Convert.ToInt32(cmd.ExecuteScalar());
            pg.CloseConnection();
            return newId;
        }
    }
}