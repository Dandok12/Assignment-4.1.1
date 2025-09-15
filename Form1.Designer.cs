namespace Assignment_4._1._1
{
    partial class Form1
    {
        
        private System.ComponentModel.IContainer components = null;

        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        
        private void InitializeComponent()
        {
            dataGridView = new DataGridView();
            txtMobile = new TextBox();
            btnAdd = new Button();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            txtWork = new TextBox();
            txtAddress = new TextBox();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            firstname = new Label();
            lastname = new Label();
            mobilenumber = new Label();
            workmobile = new Label();
            Address = new Label();
            txtSearch = new TextBox();
            search = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(0, 0);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(900, 280);
            dataGridView.TabIndex = 0;
            
            
            txtMobile.Location = new Point(293, 314);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(100, 23);
            txtMobile.TabIndex = 2;
            
            
            btnAdd.Location = new Point(104, 372);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            

            txtLastName.Location = new Point(178, 314);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(100, 23);
            txtLastName.TabIndex = 4;
            
            
            txtFirstName.Location = new Point(55, 314);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(100, 23);
            txtFirstName.TabIndex = 5;
            
            
            txtWork.Location = new Point(419, 314);
            txtWork.Name = "txtWork";
            txtWork.Size = new Size(100, 23);
            txtWork.TabIndex = 6;
            
            
            txtAddress.Location = new Point(556, 314);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(100, 23);
            txtAddress.TabIndex = 7;
            


            btnDelete.Location = new Point(221, 372);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
             
            btnSearch.Location = new Point(318, 372);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            
            btnClear.Location = new Point(435, 372);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
           
            firstname.AutoSize = true;
            firstname.Location = new Point(55, 296);
            firstname.Name = "firstname";
            firstname.Size = new Size(64, 15);
            firstname.TabIndex = 11;
            firstname.Text = "First Name";
            
            
            lastname.AutoSize = true;
            lastname.Location = new Point(178, 296);
            lastname.Name = "lastname";
            lastname.Size = new Size(63, 15);
            lastname.TabIndex = 12;
            lastname.Text = "Last Name";
            
            
            mobilenumber.AutoSize = true;
            mobilenumber.Location = new Point(293, 296);
            mobilenumber.Name = "mobilenumber";
            mobilenumber.Size = new Size(37, 15);
            mobilenumber.TabIndex = 13;
            mobilenumber.Text = "Cell #";
            
            
            workmobile.AutoSize = true;
            workmobile.Location = new Point(419, 296);
            workmobile.Name = "workmobile";
            workmobile.Size = new Size(45, 15);
            workmobile.TabIndex = 14;
            workmobile.Text = "Work #";
            
            
            Address.AutoSize = true;
            Address.Location = new Point(556, 296);
            Address.Name = "Address";
            Address.Size = new Size(49, 15);
            Address.TabIndex = 15;
            Address.Text = "Address";
            
            
            txtSearch.Location = new Point(672, 314);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(100, 23);
            txtSearch.TabIndex = 16;
            
            
            search.AutoSize = true;
            search.Location = new Point(672, 296);
            search.Name = "search";
            search.Size = new Size(42, 15);
            search.TabIndex = 17;
            search.Text = "Search";
            
            
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(search);
            Controls.Add(txtSearch);
            Controls.Add(Address);
            Controls.Add(workmobile);
            Controls.Add(mobilenumber);
            Controls.Add(lastname);
            Controls.Add(firstname);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(txtAddress);
            Controls.Add(txtWork);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(btnAdd);
            Controls.Add(txtMobile);
            Controls.Add(dataGridView);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView;
        private TextBox txtMobile;
        private Button btnAdd;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private TextBox txtWork;
        private TextBox txtAddress;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private Label firstname;
        private Label lastname;
        private Label mobilenumber;
        private Label workmobile;
        private Label Address;
        private TextBox txtSearch;
        private Label search;
    }
}
