namespace DOANCUOIKY.QUANLYHOCSINH.GUI
{
    partial class frmLapDanhSachLop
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
            panelTop = new Panel();
            txtSiSo = new TextBox();
            label2 = new Label();
            cmbChonLop = new ComboBox();
            label1 = new Label();
            panelBottom = new Panel();
            btnThoat = new Button();
            splitContainer1 = new SplitContainer();
            dgvHocSinhTrongLop = new DataGridView();
            label3 = new Label();
            btnThemVaoLop = new Button();
            dgvHocSinhChuaCoLop = new DataGridView();
            label4 = new Label();
            panelTop.SuspendLayout();
            panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHocSinhTrongLop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHocSinhChuaCoLop).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(txtSiSo);
            panelTop.Controls.Add(label2);
            panelTop.Controls.Add(cmbChonLop);
            panelTop.Controls.Add(label1);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1296, 71);
            panelTop.TabIndex = 0;
            // 
            // txtSiSo
            // 
            txtSiSo.Location = new Point(578, 18);
            txtSiSo.Name = "txtSiSo";
            txtSiSo.ReadOnly = true;
            txtSiSo.Size = new Size(80, 34);
            txtSiSo.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(509, 21);
            label2.Name = "label2";
            label2.Size = new Size(57, 28);
            label2.TabIndex = 2;
            label2.Text = "Sĩ số:";
            // 
            // cmbChonLop
            // 
            cmbChonLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChonLop.FormattingEnabled = true;
            cmbChonLop.Location = new Point(122, 18);
            cmbChonLop.Name = "cmbChonLop";
            cmbChonLop.Size = new Size(357, 36);
            cmbChonLop.TabIndex = 1;
            cmbChonLop.SelectedIndexChanged += cmbChonLop_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 21);
            label1.Name = "label1";
            label1.Size = new Size(100, 28);
            label1.TabIndex = 0;
            label1.Text = "Chọn Lớp:";
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(btnThoat);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 654);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1296, 67);
            panelBottom.TabIndex = 1;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThoat.Location = new Point(1145, 8);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(138, 50);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 71);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(dgvHocSinhTrongLop);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Padding = new Padding(11, 11, 11, 11);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btnThemVaoLop);
            splitContainer1.Panel2.Controls.Add(dgvHocSinhChuaCoLop);
            splitContainer1.Panel2.Controls.Add(label4);
            splitContainer1.Panel2.Padding = new Padding(11, 11, 11, 11);
            splitContainer1.Size = new Size(1296, 583);
            splitContainer1.SplitterDistance = 648;
            splitContainer1.TabIndex = 2;
            // 
            // dgvHocSinhTrongLop
            // 
            dgvHocSinhTrongLop.AllowUserToAddRows = false;
            dgvHocSinhTrongLop.AllowUserToDeleteRows = false;
            dgvHocSinhTrongLop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHocSinhTrongLop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHocSinhTrongLop.Dock = DockStyle.Fill;
            dgvHocSinhTrongLop.Location = new Point(11, 39);
            dgvHocSinhTrongLop.Name = "dgvHocSinhTrongLop";
            dgvHocSinhTrongLop.ReadOnly = true;
            dgvHocSinhTrongLop.RowHeadersWidth = 62;
            dgvHocSinhTrongLop.RowTemplate.Height = 28;
            dgvHocSinhTrongLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHocSinhTrongLop.Size = new Size(626, 533);
            dgvHocSinhTrongLop.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Top;
            label3.Location = new Point(11, 11);
            label3.Name = "label3";
            label3.Size = new Size(179, 28);
            label3.TabIndex = 0;
            label3.Text = "Học sinh trong lớp:";
            // 
            // btnThemVaoLop
            // 
            btnThemVaoLop.Location = new Point(18, 249);
            btnThemVaoLop.Name = "btnThemVaoLop";
            btnThemVaoLop.Size = new Size(55, 50);
            btnThemVaoLop.TabIndex = 3;
            btnThemVaoLop.Text = "<<";
            btnThemVaoLop.UseVisualStyleBackColor = true;
            btnThemVaoLop.Click += btnThemVaoLop_Click;
            // 
            // dgvHocSinhChuaCoLop
            // 
            dgvHocSinhChuaCoLop.AllowUserToAddRows = false;
            dgvHocSinhChuaCoLop.AllowUserToDeleteRows = false;
            dgvHocSinhChuaCoLop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHocSinhChuaCoLop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHocSinhChuaCoLop.Dock = DockStyle.Right;
            dgvHocSinhChuaCoLop.Location = new Point(80, 39);
            dgvHocSinhChuaCoLop.Name = "dgvHocSinhChuaCoLop";
            dgvHocSinhChuaCoLop.ReadOnly = true;
            dgvHocSinhChuaCoLop.RowHeadersWidth = 62;
            dgvHocSinhChuaCoLop.RowTemplate.Height = 28;
            dgvHocSinhChuaCoLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHocSinhChuaCoLop.Size = new Size(553, 533);
            dgvHocSinhChuaCoLop.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Top;
            label4.Location = new Point(11, 11);
            label4.Name = "label4";
            label4.Size = new Size(221, 28);
            label4.TabIndex = 1;
            label4.Text = "Học sinh chưa phân lớp:";
            // 
            // frmLapDanhSachLop
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1296, 721);
            Controls.Add(splitContainer1);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            Name = "frmLapDanhSachLop";
            Text = "Lập Danh Sách Lớp";
            Load += frmLapDanhSachLop_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelBottom.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHocSinhTrongLop).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHocSinhChuaCoLop).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbChonLop;
        private System.Windows.Forms.TextBox txtSiSo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dgvHocSinhTrongLop;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvHocSinhChuaCoLop;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnThemVaoLop;
        private System.Windows.Forms.Button btnThoat;
    }
}