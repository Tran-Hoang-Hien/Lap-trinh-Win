namespace DOANCUOIKY.QUANLYHOCSINH.GUI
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
            this.dgvLopHoc = new System.Windows.Forms.DataGridView();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnThayDoiQuiDinh = new System.Windows.Forms.Button(); 
            this.btnLapBaoCao = new System.Windows.Forms.Button();
            this.btnNhanBangDiem = new System.Windows.Forms.Button();
            this.btnTraCuu = new System.Windows.Forms.Button();
            this.btnLapDanhSachLop = new System.Windows.Forms.Button();
            this.btnThemHocSinh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLopHoc)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvLopHoc
            // 
            this.dgvLopHoc.AllowUserToAddRows = false;
            this.dgvLopHoc.AllowUserToDeleteRows = false;
            this.dgvLopHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLopHoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLopHoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLopHoc.Location = new System.Drawing.Point(0, 70);
            this.dgvLopHoc.Name = "dgvLopHoc";
            this.dgvLopHoc.ReadOnly = true;
            this.dgvLopHoc.RowHeadersWidth = 62;
            this.dgvLopHoc.RowTemplate.Height = 28;
            this.dgvLopHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLopHoc.Size = new System.Drawing.Size(1204, 380);
            this.dgvLopHoc.TabIndex = 0;
            // 
            // panelMenu
            // 
            this.panelMenu.Controls.Add(this.btnThayDoiQuiDinh);
            this.panelMenu.Controls.Add(this.btnLapBaoCao);
            this.panelMenu.Controls.Add(this.btnNhanBangDiem);
            this.panelMenu.Controls.Add(this.btnTraCuu);
            this.panelMenu.Controls.Add(this.btnLapDanhSachLop);
            this.panelMenu.Controls.Add(this.btnThemHocSinh);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1204, 70);
            this.panelMenu.TabIndex = 1;
            // 
            // btnThayDoiQuiDinh
            // 
            this.btnThayDoiQuiDinh.Location = new System.Drawing.Point(992, 12);
            this.btnThayDoiQuiDinh.Name = "btnThayDoiQuiDinh";
            this.btnThayDoiQuiDinh.Size = new System.Drawing.Size(188, 45);
            this.btnThayDoiQuiDinh.TabIndex = 5; // TabIndex = 5
            this.btnThayDoiQuiDinh.Text = "Thay đổi qui định";
            this.btnThayDoiQuiDinh.UseVisualStyleBackColor = true;
            this.btnThayDoiQuiDinh.Click += new System.EventHandler(this.btnThayDoiQuiDinh_Click);
            // 
            // btnLapBaoCao
            // 
            this.btnLapBaoCao.Location = new System.Drawing.Point(798, 12);
            this.btnLapBaoCao.Name = "btnLapBaoCao";
            this.btnLapBaoCao.Size = new System.Drawing.Size(188, 45);
            this.btnLapBaoCao.TabIndex = 4;
            this.btnLapBaoCao.Text = "Lập báo cáo";
            this.btnLapBaoCao.UseVisualStyleBackColor = true;
            this.btnLapBaoCao.Click += new System.EventHandler(this.btnLapBaoCao_Click);
            // 
            // btnNhanBangDiem
            // 
            this.btnNhanBangDiem.Location = new System.Drawing.Point(594, 12);
            this.btnNhanBangDiem.Name = "btnNhanBangDiem";
            this.btnNhanBangDiem.Size = new System.Drawing.Size(199, 45);
            this.btnNhanBangDiem.TabIndex = 3;
            this.btnNhanBangDiem.Text = "Nhận bảng điểm";
            this.btnNhanBangDiem.UseVisualStyleBackColor = true;
            this.btnNhanBangDiem.Click += new System.EventHandler(this.btnNhanBangDiem_Click);
            // 
            // btnTraCuu
            // 
            this.btnTraCuu.Location = new System.Drawing.Point(400, 12);
            this.btnTraCuu.Name = "btnTraCuu";
            this.btnTraCuu.Size = new System.Drawing.Size(188, 45);
            this.btnTraCuu.TabIndex = 2;
            this.btnTraCuu.Text = "Tra cứu học sinh";
            this.btnTraCuu.UseVisualStyleBackColor = true;
            this.btnTraCuu.Click += new System.EventHandler(this.btnTraCuu_Click);
            // 
            // btnLapDanhSachLop
            // 
            this.btnLapDanhSachLop.Location = new System.Drawing.Point(206, 12);
            this.btnLapDanhSachLop.Name = "btnLapDanhSachLop";
            this.btnLapDanhSachLop.Size = new System.Drawing.Size(188, 45);
            this.btnLapDanhSachLop.TabIndex = 1;
            this.btnLapDanhSachLop.Text = "Lập danh sách lớp";
            this.btnLapDanhSachLop.UseVisualStyleBackColor = true;
            this.btnLapDanhSachLop.Click += new System.EventHandler(this.btnLapDanhSachLop_Click);
            // 
            // btnThemHocSinh
            // 
            this.btnThemHocSinh.Location = new System.Drawing.Point(12, 12);
            this.btnThemHocSinh.Name = "btnThemHocSinh";
            this.btnThemHocSinh.Size = new System.Drawing.Size(188, 45);
            this.btnThemHocSinh.TabIndex = 0;
            this.btnThemHocSinh.Text = "Tiếp nhận học sinh";
            this.btnThemHocSinh.UseVisualStyleBackColor = true;
            this.btnThemHocSinh.Click += new System.EventHandler(this.btnThemHocSinh_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1204, 450); 
            this.Controls.Add(this.dgvLopHoc);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Quản lý Học sinh";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLopHoc)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLopHoc;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnThemHocSinh;
        private System.Windows.Forms.Button btnLapDanhSachLop;
        private System.Windows.Forms.Button btnTraCuu;
        private System.Windows.Forms.Button btnNhanBangDiem;
        private System.Windows.Forms.Button btnLapBaoCao;
        private System.Windows.Forms.Button btnThayDoiQuiDinh; 
    }
}