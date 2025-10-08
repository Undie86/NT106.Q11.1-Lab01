namespace Lab01
{
    partial class Bai05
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
            this.lblNhapA = new System.Windows.Forms.Label();
            this.lblNhapB = new System.Windows.Forms.Label();
            this.txtNhapA = new System.Windows.Forms.TextBox();
            this.txtNhapB = new System.Windows.Forms.TextBox();
            this.cboChucNang = new System.Windows.Forms.ComboBox();
            this.btnTinhCacGiaTri = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.rtbKetQua = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // lblNhapA
            // 
            this.lblNhapA.AutoSize = true;
            this.lblNhapA.Location = new System.Drawing.Point(30, 30);
            this.lblNhapA.Name = "lblNhapA";
            this.lblNhapA.Size = new System.Drawing.Size(51, 16);
            this.lblNhapA.TabIndex = 0;
            this.lblNhapA.Text = "Nhập A";
            // 
            // lblNhapB
            // 
            this.lblNhapB.AutoSize = true;
            this.lblNhapB.Location = new System.Drawing.Point(420, 30);
            this.lblNhapB.Name = "lblNhapB";
            this.lblNhapB.Size = new System.Drawing.Size(51, 16);
            this.lblNhapB.TabIndex = 1;
            this.lblNhapB.Text = "Nhập B";
            // 
            // txtNhapA
            // 
            this.txtNhapA.Location = new System.Drawing.Point(100, 27);
            this.txtNhapA.Name = "txtNhapA";
            this.txtNhapA.Size = new System.Drawing.Size(250, 22);
            this.txtNhapA.TabIndex = 2;
            // 
            // txtNhapB
            // 
            this.txtNhapB.Location = new System.Drawing.Point(490, 27);
            this.txtNhapB.Name = "txtNhapB";
            this.txtNhapB.Size = new System.Drawing.Size(250, 22);
            this.txtNhapB.TabIndex = 3;
            // 
            // cboChucNang
            // 
            this.cboChucNang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChucNang.FormattingEnabled = true;
            this.cboChucNang.Items.AddRange(new object[] {
            "Bảng cửu chương",
            "Tính toán giá trị"});
            this.cboChucNang.Location = new System.Drawing.Point(280, 70);
            this.cboChucNang.Name = "cboChucNang";
            this.cboChucNang.Size = new System.Drawing.Size(200, 24);
            this.cboChucNang.TabIndex = 4;
            // 
            // btnTinhCacGiaTri
            // 
            this.btnTinhCacGiaTri.Location = new System.Drawing.Point(80, 120);
            this.btnTinhCacGiaTri.Name = "btnTinhCacGiaTri";
            this.btnTinhCacGiaTri.Size = new System.Drawing.Size(150, 40);
            this.btnTinhCacGiaTri.TabIndex = 5;
            this.btnTinhCacGiaTri.Text = "Tính các giá trị";
            this.btnTinhCacGiaTri.UseVisualStyleBackColor = true;
            this.btnTinhCacGiaTri.Click += new System.EventHandler(this.btnTinhCacGiaTri_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(310, 120);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(150, 40);
            this.btnXoa.TabIndex = 6;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(540, 120);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(150, 40);
            this.btnThoat.TabIndex = 7;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKetQua.Location = new System.Drawing.Point(30, 180);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(87, 20);
            this.lblKetQua.TabIndex = 8;
            this.lblKetQua.Text = "KẾT QUẢ";
            // 
            // rtbKetQua
            // 
            this.rtbKetQua.Location = new System.Drawing.Point(30, 210);
            this.rtbKetQua.Name = "rtbKetQua";
            this.rtbKetQua.ReadOnly = true;
            this.rtbKetQua.Size = new System.Drawing.Size(710, 220);
            this.rtbKetQua.TabIndex = 9;
            this.rtbKetQua.Text = "";
            // 
            // Bai05
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(770, 450);
            this.Controls.Add(this.rtbKetQua);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnTinhCacGiaTri);
            this.Controls.Add(this.cboChucNang);
            this.Controls.Add(this.txtNhapB);
            this.Controls.Add(this.txtNhapA);
            this.Controls.Add(this.lblNhapB);
            this.Controls.Add(this.lblNhapA);
            this.Name = "Bai05";
            this.Text = "Bài 5";
            this.Load += new System.EventHandler(this.Bai05_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNhapA;
        private System.Windows.Forms.Label lblNhapB;
        private System.Windows.Forms.TextBox txtNhapA;
        private System.Windows.Forms.TextBox txtNhapB;
        private System.Windows.Forms.ComboBox cboChucNang;
        private System.Windows.Forms.Button btnTinhCacGiaTri;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.RichTextBox rtbKetQua;
    }
}