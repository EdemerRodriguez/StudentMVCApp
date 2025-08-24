namespace StudentMVCApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            txtAge = new TextBox();
            btnAdd = new Button();
            btnViewAll = new Button();
            lstStudents = new ListView();
            btnEdit = new Button();
            btnDelete = new Button();
            txtSearchBar = new TextBox();
            label3 = new Label();
            btnSearch = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 0;
            label1.Text = "Full Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 32);
            txtName.Name = "txtName";
            txtName.Size = new Size(274, 27);
            txtName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(296, 9);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 2;
            label2.Text = "Age";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(296, 32);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(73, 27);
            txtAge.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(252, 507);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnViewAll
            // 
            btnViewAll.Location = new Point(395, 507);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(131, 29);
            btnViewAll.TabIndex = 5;
            btnViewAll.Text = "View All Student";
            btnViewAll.UseVisualStyleBackColor = true;
            btnViewAll.Click += btnViewAll_Click;
            // 
            // lstStudents
            // 
            lstStudents.Location = new Point(12, 175);
            lstStudents.Name = "lstStudents";
            lstStudents.Size = new Size(514, 316);
            lstStudents.TabIndex = 6;
            lstStudents.UseCompatibleStateImageBehavior = false;
            lstStudents.View = System.Windows.Forms.View.List;
            lstStudents.SelectedIndexChanged += lstStudents_SelectedIndexChanged;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(311, 128);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(423, 128);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // txtSearchBar
            // 
            txtSearchBar.Location = new Point(12, 85);
            txtSearchBar.Name = "txtSearchBar";
            txtSearchBar.Size = new Size(274, 27);
            txtSearchBar.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 62);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 10;
            label3.Text = "Search";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(296, 85);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(538, 548);
            Controls.Add(btnSearch);
            Controls.Add(label3);
            Controls.Add(txtSearchBar);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(lstStudents);
            Controls.Add(btnViewAll);
            Controls.Add(btnAdd);
            Controls.Add(txtAge);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private Label label2;
        private TextBox txtAge;
        private Button btnAdd;
        private Button btnViewAll;
        private ListView lstStudents;
        private Button btnEdit;
        private Button btnDelete;
        private TextBox txtSearchBar;
        private Label label3;
        private Button btnSearch;
    }
}
