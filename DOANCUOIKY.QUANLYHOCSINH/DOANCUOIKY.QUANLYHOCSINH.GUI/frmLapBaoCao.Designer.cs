namespace DOANCUOIKY.QUANLYHOCSINH.GUI
{
    partial class frmLapBaoCao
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
            this.tabBaoCao = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvBaoCaoMon = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnXem_Tab1 = new System.Windows.Forms.Button();
            this.cmbHocKy_Tab1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbMonHoc_Tab1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvBaoCaoHocKy = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnXem_Tab2 = new System.Windows.Forms.Button();
            this.cmbHocKy_Tab2 = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tabBaoCao.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCaoMon)).BeginInit();
            this.panel1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCaoHocKy)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabBaoCao
            // 
            this.tabBaoCao.Controls.Add(this.tabPage1);
            this.tabBaoCao.Controls.Add(this.tabPage2);
            this.tabBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabBaoCao.Location = new System.Drawing.Point(0, 0);
            this.tabBaoCao.Name = "tabBaoCao";
            this.tabBaoCao.SelectedIndex = 0;
            this.tabBaoCao.Size = new System.Drawing.Size(978, 544);
            this.tabBaoCao.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvBaoCaoMon);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 34);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(970, 506);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Tổng kết Môn (BM5.1)";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvBaoCaoMon
            // 
            this.dgvBaoCaoMon.AllowUserToAddRows = false;
            this.dgvBaoCaoMon.AllowUserToDeleteRows = false;
            this.dgvBaoCaoMon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBaoCaoMon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBaoCaoMon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBaoCaoMon.Location = new System.Drawing.Point(3, 83);
            this.dgvBaoCaoMon.Name = "dgvBaoCaoMon";
            this.dgvBaoCaoMon.ReadOnly = true;
            this.dgvBaoCaoMon.RowHeadersWidth = 62;
            this.dgvBaoCaoMon.RowTemplate.Height = 28;
            this.dgvBaoCaoMon.Size = new System.Drawing.Size(964, 420);
            this.dgvBaoCaoMon.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnXem_Tab1);
            this.panel1.Controls.Add(this.cmbHocKy_Tab1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cmbMonHoc_Tab1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(964, 80);
            this.panel1.TabIndex = 0;
            // 
            // btnXem_Tab1
            // 
            this.btnXem_Tab1.Location = new System.Drawing.Point(822, 17);
            this.btnXem_Tab1.Name = "btnXem_Tab1";
            this.btnXem_Tab1.Size = new System.Drawing.Size(125, 45);
            this.btnXem_Tab1.TabIndex = 4;
            this.btnXem_Tab1.Text = "Xem";
            this.btnXem_Tab1.UseVisualStyleBackColor = true;
            this.btnXem_Tab1.Click += new System.EventHandler(this.btnXem_Tab1_Click);
            // 
            // cmbHocKy_Tab1
            // 
            this.cmbHocKy_Tab1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHocKy_Tab1.FormattingEnabled = true;
            this.cmbHocKy_Tab1.Location = new System.Drawing.Point(542, 24);
            this.cmbHocKy_Tab1.Name = "cmbHocKy_Tab1";
            this.cmbHocKy_Tab1.Size = new System.Drawing.Size(250, 33);
            this.cmbHocKy_Tab1.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(465, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Học kỳ:";
            // 
            // cmbMonHoc_Tab1
            // 
            this.cmbMonHoc_Tab1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMonHoc_Tab1.FormattingEnabled = true;
            this.cmbMonHoc_Tab1.Location = new System.Drawing.Point(111, 24);
            this.cmbMonHoc_Tab1.Name = "cmbMonHoc_Tab1";
            this.cmbMonHoc_Tab1.Size = new System.Drawing.Size(325, 33);
            this.cmbMonHoc_Tab1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Môn học:";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvBaoCaoHocKy);
            this.tabPage2.Controls.Add(this.panel2);
            this.tabPage2.Location = new System.Drawing.Point(4, 34);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(970, 506);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Tổng kết Học Kỳ (BM5.2)";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvBaoCaoHocKy
            // 
            this.dgvBaoCaoHocKy.AllowUserToAddRows = false;
            this.dgvBaoCaoHocKy.AllowUserToDeleteRows = false;
            this.dgvBaoCaoHocKy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBaoCaoHocKy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBaoCaoHocKy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBaoCaoHocKy.Location = new System.Drawing.Point(3, 83);
            this.dgvBaoCaoHocKy.Name = "dgvBaoCaoHocKy";
            this.dgvBaoCaoHocKy.ReadOnly = true;
            this.dgvBaoCaoHocKy.RowHeadersWidth = 62;
            this.dgvBaoCaoHocKy.RowTemplate.Height = 28;
            this.dgvBaoCaoHocKy.Size = new System.Drawing.Size(964, 420);
            this.dgvBaoCaoHocKy.TabIndex = 2;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnXem_Tab2);
            this.panel2.Controls.Add(this.cmbHocKy_Tab2);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(964, 80);
            this.panel2.TabIndex = 1;
            // 
            // btnXem_Tab2
            // 
            this.btnXem_Tab2.Location = new System.Drawing.Point(393, 17);
            this.btnXem_Tab2.Name = "btnXem_Tab2";
            this.btnXem_Tab2.Size = new System.Drawing.Size(125, 45);
            this.btnXem_Tab2.TabIndex = 7;
            this.btnXem_Tab2.Text = "Xem";
            this.btnXem_Tab2.UseVisualStyleBackColor = true;
            this.btnXem_Tab2.Click += new System.EventHandler(this.btnXem_Tab2_Click);
            // 
            // cmbHocKy_Tab2
            // 
            this.cmbHocKy_Tab2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHocKy_Tab2.FormattingEnabled = true;
            this.cmbHocKy_Tab2.Location = new System.Drawing.Point(98, 24);
            this.cmbHocKy_Tab2.Name = "cmbHocKy_Tab2";
            this.cmbHocKy_Tab2.Size = new System.Drawing.Size(271, 33);
            this.cmbHocKy_Tab2.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "Học kỳ:";
            // 
            // frmLapBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 544);
            this.Controls.Add(this.tabBaoCao);
            this.Name = "frmLapBaoCao";
            this.Text = "Lập Báo Cáo Tổng Kết";
            this.Load += new System.EventHandler(this.frmLapBaoCao_Load);
            this.tabBaoCao.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCaoMon)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCaoHocKy)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabBaoCao;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbMonHoc_Tab1;
        private System.Windows.Forms.ComboBox cmbHocKy_Tab1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnXem_Tab1;
        private System.Windows.Forms.DataGridView dgvBaoCaoMon;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnXem_Tab2;
        private System.Windows.Forms.ComboBox cmbHocKy_Tab2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvBaoCaoHocKy;
    }
}