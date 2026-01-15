namespace LaptopManagementLINQ
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvLaptopList = new System.Windows.Forms.DataGridView();
            this.LaptopID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LaptopName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LaptopType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Processor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HDD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RAM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ImageName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.picLaptopImage = new System.Windows.Forms.PictureBox();
            this.btnLoadSQL = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdateSource = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaptopList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLaptopImage)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvLaptopList
            // 
            this.dgvLaptopList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLaptopList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.LaptopID,
            this.LaptopName,
            this.LaptopType,
            this.ProductDate,
            this.Processor,
            this.HDD,
            this.RAM,
            this.Price,
            this.ImageName});
            this.dgvLaptopList.Location = new System.Drawing.Point(16, 50);
            this.dgvLaptopList.MultiSelect = false;
            this.dgvLaptopList.Name = "dgvLaptopList";
            this.dgvLaptopList.RowHeadersWidth = 51;
            this.dgvLaptopList.RowTemplate.Height = 24;
            this.dgvLaptopList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvLaptopList.Size = new System.Drawing.Size(650, 292);
            this.dgvLaptopList.TabIndex = 0;
            this.dgvLaptopList.SelectionChanged += new System.EventHandler(this.dgvLaptopList_SelectionChanged);
            // 
            // LaptopID
            // 
            this.LaptopID.DataPropertyName = "LaptopID";
            this.LaptopID.HeaderText = "LaptopID";
            this.LaptopID.MinimumWidth = 6;
            this.LaptopID.Name = "LaptopID";
            this.LaptopID.Width = 80;
            // 
            // LaptopName
            // 
            this.LaptopName.DataPropertyName = "LaptopName";
            this.LaptopName.HeaderText = "Name";
            this.LaptopName.MinimumWidth = 6;
            this.LaptopName.Name = "LaptopName";
            this.LaptopName.Width = 120;
            // 
            // LaptopType
            // 
            this.LaptopType.DataPropertyName = "LaptopType";
            this.LaptopType.HeaderText = "Type";
            this.LaptopType.MinimumWidth = 6;
            this.LaptopType.Name = "LaptopType";
            this.LaptopType.Width = 80;
            // 
            // ProductDate
            // 
            this.ProductDate.DataPropertyName = "ProductDate";
            this.ProductDate.HeaderText = "Date";
            this.ProductDate.MinimumWidth = 6;
            this.ProductDate.Name = "ProductDate";
            this.ProductDate.Width = 80;
            // 
            // Processor
            // 
            this.Processor.DataPropertyName = "Processor";
            this.Processor.HeaderText = "Processor";
            this.Processor.MinimumWidth = 6;
            this.Processor.Name = "Processor";
            this.Processor.Width = 80;
            // 
            // HDD
            // 
            this.HDD.DataPropertyName = "HDD";
            this.HDD.HeaderText = "HDD";
            this.HDD.MinimumWidth = 6;
            this.HDD.Name = "HDD";
            this.HDD.Width = 60;
            // 
            // RAM
            // 
            this.RAM.DataPropertyName = "RAM";
            this.RAM.HeaderText = "RAM";
            this.RAM.MinimumWidth = 6;
            this.RAM.Name = "RAM";
            this.RAM.Width = 60;
            // 
            // Price
            // 
            this.Price.DataPropertyName = "Price";
            this.Price.HeaderText = "Price";
            this.Price.MinimumWidth = 6;
            this.Price.Name = "Price";
            this.Price.Width = 80;
            // 
            // ImageName
            // 
            this.ImageName.DataPropertyName = "ImageName";
            this.ImageName.HeaderText = "Image";
            this.ImageName.MinimumWidth = 6;
            this.ImageName.Name = "ImageName";
            this.ImageName.Width = 80;
            // 
            // picLaptopImage
            // 
            this.picLaptopImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLaptopImage.Location = new System.Drawing.Point(680, 50);
            this.picLaptopImage.Name = "picLaptopImage";
            this.picLaptopImage.Size = new System.Drawing.Size(200, 292);
            this.picLaptopImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLaptopImage.TabIndex = 1;
            this.picLaptopImage.TabStop = false;
            // 
            // btnLoadSQL
            // 
            this.btnLoadSQL.Location = new System.Drawing.Point(16, 12);
            this.btnLoadSQL.Name = "btnLoadSQL";
            this.btnLoadSQL.Size = new System.Drawing.Size(120, 30);
            this.btnLoadSQL.TabIndex = 3;
            this.btnLoadSQL.Text = "Load SQL";
            this.btnLoadSQL.UseVisualStyleBackColor = true;
            this.btnLoadSQL.Click += new System.EventHandler(this.btnLoadSQL_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(16, 360);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 30);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(110, 360);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 30);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(205, 360);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 30);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdateSource
            // 
            this.btnUpdateSource.Location = new System.Drawing.Point(300, 360);
            this.btnUpdateSource.Name = "btnUpdateSource";
            this.btnUpdateSource.Size = new System.Drawing.Size(180, 30);
            this.btnUpdateSource.TabIndex = 7;
            this.btnUpdateSource.Text = "Update To DataSource";
            this.btnUpdateSource.UseVisualStyleBackColor = true;
            this.btnUpdateSource.Click += new System.EventHandler(this.btnUpdateSource_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(288, 19);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(151, 22);
            this.txtSearch.TabIndex = 8;
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearch_TextChanged);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(445, 18);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 9;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 450);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnUpdateSource);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnLoadSQL);
            this.Controls.Add(this.picLaptopImage);
            this.Controls.Add(this.dgvLaptopList);
            this.Name = "Form1";
            this.Text = "Laptop Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaptopList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLaptopImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLaptopList;
        private System.Windows.Forms.PictureBox picLaptopImage;
        private System.Windows.Forms.Button btnLoadSQL;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdateSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn LaptopID;
        private System.Windows.Forms.DataGridViewTextBoxColumn LaptopName;
        private System.Windows.Forms.DataGridViewTextBoxColumn LaptopType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Processor;
        private System.Windows.Forms.DataGridViewTextBoxColumn HDD;
        private System.Windows.Forms.DataGridViewTextBoxColumn RAM;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn ImageName;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
    }
}