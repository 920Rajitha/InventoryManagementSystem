using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventoryManagementSystem
{
    public partial class CategoriesForm : Form
    {
        public CategoriesForm()
        {
            InitializeComponent();
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Categories", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void CategoriesForm_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Categories (Name) VALUES (@Name)", conn);
                cmd.Parameters.AddWithValue("@Name", txtCategoryName.Text);
                cmd.ExecuteNonQuery();
                LoadCategories();
            }
        }
    }
}
