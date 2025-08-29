namespace InventoryManagementSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelContainer = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();

            this.panelContainer.SuspendLayout();
            this.SuspendLayout();

            // 
            // panelContainer
            // 
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContainer.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelContainer.Controls.Add(this.lblTitle);
            this.panelContainer.Controls.Add(this.btnProducts);
            this.panelContainer.Controls.Add(this.btnCategories);

            // 
            // lblTitle
            // 
            this.lblTitle.Text = "Inventory Management Dashboard";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(50, 20);

            // 
            // btnProducts
            // 
            this.btnProducts.Location = new System.Drawing.Point(50, 70);
            this.btnProducts.Size = new System.Drawing.Size(180, 60);
            this.btnProducts.Text = "Manage Products";
            this.btnProducts.BackColor = System.Drawing.Color.SteelBlue;
            this.btnProducts.ForeColor = System.Drawing.Color.White;
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);

            // 
            // btnCategories
            // 
            this.btnCategories.Location = new System.Drawing.Point(250, 70);
            this.btnCategories.Size = new System.Drawing.Size(180, 60);
            this.btnCategories.Text = "Manage Categories";
            this.btnCategories.BackColor = System.Drawing.Color.Teal;
            this.btnCategories.ForeColor = System.Drawing.Color.White;
            this.btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategories.FlatAppearance.BorderSize = 0;
            this.btnCategories.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);

            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(500, 200);
            this.Controls.Add(this.panelContainer);
            this.Text = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.panelContainer.ResumeLayout(false);
            this.panelContainer.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
