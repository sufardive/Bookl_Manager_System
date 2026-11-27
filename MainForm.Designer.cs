namespace Bookl_Manager_System
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new System.Windows.Forms.DataGridView();
            boxTitle = new System.Windows.Forms.TextBox();
            boxPrice = new System.Windows.Forms.TextBox();
            BtnAddBook = new System.Windows.Forms.Button();
            BtnUpdateBook = new System.Windows.Forms.Button();
            BtnRemoveBook = new System.Windows.Forms.Button();
            boxSearch = new System.Windows.Forms.TextBox();
            BtnSearchBook = new System.Windows.Forms.Button();
            BtnTCPConect = new System.Windows.Forms.Button();
            numTotalStock = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTotalStock).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Location = new System.Drawing.Point(316, 24);
            dataGridView1.Margin = new System.Windows.Forms.Padding(0);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new System.Drawing.Size(760, 652);
            dataGridView1.TabIndex = 8;
            // 
            // boxTitle
            // 
            boxTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            boxTitle.Location = new System.Drawing.Point(24, 24);
            boxTitle.Margin = new System.Windows.Forms.Padding(0);
            boxTitle.Name = "boxTitle";
            boxTitle.PlaceholderText = "书名";
            boxTitle.Size = new System.Drawing.Size(260, 23);
            boxTitle.TabIndex = 0;
            // 
            // boxPrice
            // 
            boxPrice.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            boxPrice.Location = new System.Drawing.Point(24, 64);
            boxPrice.Margin = new System.Windows.Forms.Padding(0);
            boxPrice.Name = "boxPrice";
            boxPrice.PlaceholderText = "价格";
            boxPrice.Size = new System.Drawing.Size(260, 23);
            boxPrice.TabIndex = 1;
            // 
            // BtnAddBook
            // 
            BtnAddBook.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            BtnAddBook.Location = new System.Drawing.Point(24, 106);
            BtnAddBook.Margin = new System.Windows.Forms.Padding(0);
            BtnAddBook.Name = "BtnAddBook";
            BtnAddBook.Size = new System.Drawing.Size(124, 36);
            BtnAddBook.TabIndex = 2;
            BtnAddBook.Text = "添加图书";
            BtnAddBook.UseVisualStyleBackColor = true;
            BtnAddBook.Click += BtnAddBook_Click;
            // 
            // BtnUpdateBook
            // 
            BtnUpdateBook.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            BtnUpdateBook.Location = new System.Drawing.Point(160, 106);
            BtnUpdateBook.Margin = new System.Windows.Forms.Padding(0);
            BtnUpdateBook.Name = "BtnUpdateBook";
            BtnUpdateBook.Size = new System.Drawing.Size(124, 36);
            BtnUpdateBook.TabIndex = 3;
            BtnUpdateBook.Text = "更新图书";
            BtnUpdateBook.UseVisualStyleBackColor = true;
            BtnUpdateBook.Click += BtnUpdateBook_Click;
            // 
            // BtnRemoveBook
            // 
            BtnRemoveBook.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            BtnRemoveBook.Location = new System.Drawing.Point(24, 152);
            BtnRemoveBook.Margin = new System.Windows.Forms.Padding(0);
            BtnRemoveBook.Name = "BtnRemoveBook";
            BtnRemoveBook.Size = new System.Drawing.Size(260, 36);
            BtnRemoveBook.TabIndex = 4;
            BtnRemoveBook.Text = "删除选中图书";
            BtnRemoveBook.UseVisualStyleBackColor = true;
            BtnRemoveBook.Click += BtnDeleteBook_Click;
            // 
            // boxSearch
            // 
            boxSearch.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            boxSearch.Location = new System.Drawing.Point(24, 202);
            boxSearch.Margin = new System.Windows.Forms.Padding(0);
            boxSearch.Name = "boxSearch";
            boxSearch.PlaceholderText = "按图书编号搜索";
            boxSearch.Size = new System.Drawing.Size(172, 23);
            boxSearch.TabIndex = 5;
            // 
            // BtnSearchBook
            // 
            BtnSearchBook.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            BtnSearchBook.Location = new System.Drawing.Point(204, 202);
            BtnSearchBook.Margin = new System.Windows.Forms.Padding(0);
            BtnSearchBook.Name = "BtnSearchBook";
            BtnSearchBook.Size = new System.Drawing.Size(80, 30);
            BtnSearchBook.TabIndex = 6;
            BtnSearchBook.Text = "搜索";
            BtnSearchBook.UseVisualStyleBackColor = true;
            BtnSearchBook.Click += BtnSearchBook_Click;
            // 
            // BtnTCPConect
            // 
            BtnTCPConect.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            BtnTCPConect.Location = new System.Drawing.Point(24, 244);
            BtnTCPConect.Margin = new System.Windows.Forms.Padding(0);
            BtnTCPConect.Name = "BtnTCPConect";
            BtnTCPConect.Size = new System.Drawing.Size(260, 36);
            BtnTCPConect.TabIndex = 7;
            BtnTCPConect.Text = "启动TCP连接";
            BtnTCPConect.UseVisualStyleBackColor = true;
            BtnTCPConect.Click += BtnTCPConect_Click;
            // 
            // numTotalStock
            // 
            numTotalStock.Location = new System.Drawing.Point(24, 293);
            numTotalStock.Name = "numTotalStock";
            numTotalStock.Size = new System.Drawing.Size(120, 23);
            numTotalStock.TabIndex = 9;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 700);
            Controls.Add(numTotalStock);
            Controls.Add(dataGridView1);
            Controls.Add(BtnTCPConect);
            Controls.Add(BtnSearchBook);
            Controls.Add(boxSearch);
            Controls.Add(BtnRemoveBook);
            Controls.Add(BtnUpdateBook);
            Controls.Add(BtnAddBook);
            Controls.Add(boxPrice);
            Controls.Add(boxTitle);
            Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            MinimumSize = new System.Drawing.Size(980, 640);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "图书管理系统";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTotalStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox boxTitle;
        private System.Windows.Forms.TextBox boxPrice;
        private System.Windows.Forms.Button BtnAddBook;
        private System.Windows.Forms.Button BtnUpdateBook;
        private System.Windows.Forms.Button BtnRemoveBook;
        private System.Windows.Forms.TextBox boxSearch;
        private System.Windows.Forms.Button BtnSearchBook;
        private System.Windows.Forms.Button BtnTCPConect;
        private System.Windows.Forms.NumericUpDown numTotalStock;
    }
}
