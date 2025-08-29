namespace InventoryManagementSystem
{
    partial class ProductsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Panel panelInputs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panelInputs = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panelInputs.SuspendLayout();
            this.SuspendLayout();

            // 
            // dataGridView1
            // 
            this.dataGridView1.Location = new System.Drawing.Point(20, 20);
            this.dataGridView1.Size = new System.Drawing.Size(720, 220);
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // 
            // panelInputs
            // 
            this.panelInputs.Location = new System.Drawing.Point(20, 260);
            this.panelInputs.Size = new System.Drawing.Size(720, 80);
            this.panelInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Labels
            this.lblName.Text = "Product Name:";
            this.lblName.Location = new System.Drawing.Point(10, 10);
            this.lblName.AutoSize = true;

            this.lblQuantity.Text = "Quantity:";
            this.lblQuantity.Location = new System.Drawing.Point(180, 10);
            this.lblQuantity.AutoSize = true;

            this.lblPrice.Text = "Price:";
            this.lblPrice.Location = new System.Drawing.Point(310, 10);
            this.lblPrice.AutoSize = true;

            this.lblCategory.Text = "Category:";
            this.lblCategory.Location = new System.Drawing.Point(440, 10);
            this.lblCategory.AutoSize = true;

            // TextBoxes
            this.txtName.Location = new System.Drawing.Point(10, 30);
            this.txtName.Size = new System.Drawing.Size(150, 22);

            this.txtQuantity.Location = new System.Drawing.Point(180, 30);
            this.txtQuantity.Size = new System.Drawing.Size(100, 22);

            this.txtPrice.Location = new System.Drawing.Point(310, 30);
            this.txtPrice.Size = new System.Drawing.Size(100, 22);

            // ComboBox
            this.cmbCategory.Location = new System.Drawing.Point(440, 30);
            this.cmbCategory.Size = new System.Drawing.Size(150, 24);
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Add Button
            this.btnAdd.Location = new System.Drawing.Point(610, 28);
            this.btnAdd.Size = new System.Drawing.Size(90, 28);
            this.btnAdd.Text = "Add";
            this.btnAdd.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // Add controls to panel
            this.panelInputs.Controls.Add(this.lblName);
            this.panelInputs.Controls.Add(this.txtName);
            this.panelInputs.Controls.Add(this.lblQuantity);
            this.panelInputs.Controls.Add(this.txtQuantity);
            this.panelInputs.Controls.Add(this.lblPrice);
            this.panelInputs.Controls.Add(this.txtPrice);
            this.panelInputs.Controls.Add(this.lblCategory);
            this.panelInputs.Controls.Add(this.cmbCategory);
            this.panelInputs.Controls.Add(this.btnAdd);

            // 
            // ProductsForm
            // 
            this.ClientSize = new System.Drawing.Size(760, 360);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panelInputs);
            this.Text = "Manage Products";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.ProductsForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panelInputs.ResumeLayout(false);
            this.panelInputs.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
