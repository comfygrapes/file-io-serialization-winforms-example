namespace WinFormsApp1
{
    partial class ProductForm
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
            addProductBtn = new Button();
            nameTextBox = new TextBox();
            sizesBox = new ListBox();
            sizeTextBox = new TextBox();
            addSizeBtn = new Button();
            label3 = new Label();
            label4 = new Label();
            priceField = new NumericUpDown();
            label5 = new Label();
            productsDataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)priceField).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // addProductBtn
            // 
            addProductBtn.Location = new Point(12, 293);
            addProductBtn.Name = "addProductBtn";
            addProductBtn.Size = new Size(120, 23);
            addProductBtn.TabIndex = 2;
            addProductBtn.Text = "Add Product";
            addProductBtn.UseVisualStyleBackColor = true;
            addProductBtn.Click += addProductBtn_Click;
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(12, 209);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(120, 23);
            nameTextBox.TabIndex = 3;
            // 
            // sizesBox
            // 
            sizesBox.FormattingEnabled = true;
            sizesBox.ItemHeight = 15;
            sizesBox.Location = new Point(155, 209);
            sizesBox.Name = "sizesBox";
            sizesBox.Size = new Size(120, 94);
            sizesBox.TabIndex = 5;
            // 
            // sizeTextBox
            // 
            sizeTextBox.Location = new Point(281, 209);
            sizeTextBox.Name = "sizeTextBox";
            sizeTextBox.Size = new Size(100, 23);
            sizeTextBox.TabIndex = 6;
            // 
            // addSizeBtn
            // 
            addSizeBtn.Location = new Point(281, 237);
            addSizeBtn.Name = "addSizeBtn";
            addSizeBtn.Size = new Size(75, 23);
            addSizeBtn.TabIndex = 7;
            addSizeBtn.Text = "Add Size";
            addSizeBtn.UseVisualStyleBackColor = true;
            addSizeBtn.Click += addSizeBtn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 191);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 8;
            label3.Text = "Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 237);
            label4.Name = "label4";
            label4.Size = new Size(33, 15);
            label4.TabIndex = 9;
            label4.Text = "Price";
            // 
            // priceField
            // 
            priceField.Location = new Point(12, 255);
            priceField.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            priceField.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            priceField.Name = "priceField";
            priceField.Size = new Size(120, 23);
            priceField.TabIndex = 10;
            priceField.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(281, 191);
            label5.Name = "label5";
            label5.Size = new Size(27, 15);
            label5.TabIndex = 11;
            label5.Text = "Size";
            // 
            // productsDataGridView
            // 
            productsDataGridView.AllowUserToAddRows = false;
            productsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            productsDataGridView.BackgroundColor = SystemColors.Control;
            productsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            productsDataGridView.Location = new Point(12, 12);
            productsDataGridView.Name = "productsDataGridView";
            productsDataGridView.Size = new Size(369, 169);
            productsDataGridView.TabIndex = 13;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(392, 325);
            Controls.Add(productsDataGridView);
            Controls.Add(label5);
            Controls.Add(priceField);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(addSizeBtn);
            Controls.Add(sizeTextBox);
            Controls.Add(sizesBox);
            Controls.Add(nameTextBox);
            Controls.Add(addProductBtn);
            Name = "ProductForm";
            Text = "Manage Product";
            FormClosing += ProductForm_FormClosing;
            Load += ProductForm_Load;
            ((System.ComponentModel.ISupportInitialize)priceField).EndInit();
            ((System.ComponentModel.ISupportInitialize)productsDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button addProductBtn;
        private TextBox nameTextBox;
        private ListBox sizesBox;
        private TextBox sizeTextBox;
        private Button addSizeBtn;
        private Label label3;
        private Label label4;
        private NumericUpDown priceField;
        private Label label5;
        private DataGridView productsDataGridView;
    }
}
