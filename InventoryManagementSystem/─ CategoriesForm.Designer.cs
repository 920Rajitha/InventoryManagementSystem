namespace InventoryManagementSystem
{
    partial class CategoriesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblCategoryName;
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
            this.lblCategoryName = new System.Windows.Forms.Label();
            this.txtCategoryName = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panelInputs.SuspendLayout();
            this.SuspendLayout();

            // 
            // dataGridView1
            // 
            this.dataGridView1.Location = new System.Drawing.Point(20, 20);
            this.dataGridView1.Size = new System.Drawing.Size(400, 200);
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // 
            // panelInputs
            // 
            this.panelInputs.Location = new System.Drawing.Point(20, 240);
            this.panelInputs.Size = new System.Drawing.Size(400, 50);
            this.panelInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // lblCategoryName
            // 
            this.lblCategoryName.Text = "Category Name:";
            this.lblCategoryName.Location = new System.Drawing.Point(10, 10);
            this.lblCategoryName.AutoSize = true;

            // 
            // txtCategoryName
            // 
            this.txtCategoryName.Location = new System.Drawing.Point(110, 8);
            this.txtCategoryName.Size = new System.Drawing.Size(180, 22);

            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(310, 5);
            this.btnAdd.Size = new System.Drawing.Size(75, 28);
            this.btnAdd.Text = "Add";
            this.btnAdd.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // Add controls to panel
            this.panelInputs.Controls.Add(this.lblCategoryName);
            this.panelInputs.Controls.Add(this.txtCategoryName);
            this.panelInputs.Controls.Add(this.btnAdd);

            // 
            // CategoriesForm
            // 
            this.ClientSize = new System.Drawing.Size(450, 310);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panelInputs);
            this.Text = "Manage Categories";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.CategoriesForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panelInputs.ResumeLayout(false);
            this.panelInputs.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
