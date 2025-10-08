namespace Lab01
{
    partial class Bai04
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblMovie = new System.Windows.Forms.Label();
            this.cboMovie = new System.Windows.Forms.ComboBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.cboRoom = new System.Windows.Forms.ComboBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.pnlScreen = new System.Windows.Forms.Panel();
            this.lblScreen = new System.Windows.Forms.Label();
            this.clbSeats = new System.Windows.Forms.CheckedListBox();
            this.pnlLegend = new System.Windows.Forms.Panel();
            this.lblLegendSelected = new System.Windows.Forms.Label();
            this.lblLegendSold = new System.Windows.Forms.Label();
            this.lblLegendVIP = new System.Windows.Forms.Label();
            this.lblLegendThuong = new System.Windows.Forms.Label();
            this.lblLegendVot = new System.Windows.Forms.Label();
            this.pnlScreen.SuspendLayout();
            this.pnlLegend.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(200, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(425, 31);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "HỆ THỐNG ĐẶT VÉ RẠP PHIM";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Location = new System.Drawing.Point(30, 65);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(88, 16);
            this.lblCustomerName.TabIndex = 1;
            this.lblCustomerName.Text = "Họ và tên KH:";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Location = new System.Drawing.Point(130, 62);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(250, 22);
            this.txtCustomerName.TabIndex = 2;
            // 
            // lblMovie
            // 
            this.lblMovie.AutoSize = true;
            this.lblMovie.Location = new System.Drawing.Point(30, 100);
            this.lblMovie.Name = "lblMovie";
            this.lblMovie.Size = new System.Drawing.Size(73, 16);
            this.lblMovie.TabIndex = 3;
            this.lblMovie.Text = "Chọn phim:";
            // 
            // cboMovie
            // 
            this.cboMovie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMovie.FormattingEnabled = true;
            this.cboMovie.Location = new System.Drawing.Point(130, 97);
            this.cboMovie.Name = "cboMovie";
            this.cboMovie.Size = new System.Drawing.Size(250, 24);
            this.cboMovie.TabIndex = 4;
            this.cboMovie.SelectedIndexChanged += new System.EventHandler(this.cboMovie_SelectedIndexChanged);
            // 
            // lblRoom
            // 
            this.lblRoom.AutoSize = true;
            this.lblRoom.Location = new System.Drawing.Point(30, 135);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(117, 16);
            this.lblRoom.TabIndex = 5;
            this.lblRoom.Text = "Chọn phòng chiếu:";
            // 
            // cboRoom
            // 
            this.cboRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoom.FormattingEnabled = true;
            this.cboRoom.Location = new System.Drawing.Point(153, 132);
            this.cboRoom.Name = "cboRoom";
            this.cboRoom.Size = new System.Drawing.Size(227, 24);
            this.cboRoom.TabIndex = 6;
            this.cboRoom.SelectedIndexChanged += new System.EventHandler(this.cboRoom_SelectedIndexChanged);
            // 
            // btnCalculate
            // 
            this.btnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.Location = new System.Drawing.Point(400, 62);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(120, 40);
            this.btnCalculate.TabIndex = 9;
            this.btnCalculate.Text = "Tính tiền";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnReset.Location = new System.Drawing.Point(400, 115);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 40);
            this.btnReset.TabIndex = 10;
            this.btnReset.Text = "Làm mới";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblResult.Location = new System.Drawing.Point(30, 505);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(118, 20);
            this.lblResult.TabIndex = 11;
            this.lblResult.Text = "Thông tin vé:";
            // 
            // txtResult
            // 
            this.txtResult.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtResult.Location = new System.Drawing.Point(30, 530);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResult.Size = new System.Drawing.Size(730, 130);
            this.txtResult.TabIndex = 12;
            // 
            // pnlScreen
            // 
            this.pnlScreen.BackColor = System.Drawing.Color.LightGray;
            this.pnlScreen.Controls.Add(this.lblScreen);
            this.pnlScreen.Location = new System.Drawing.Point(180, 170);
            this.pnlScreen.Name = "pnlScreen";
            this.pnlScreen.Size = new System.Drawing.Size(420, 35);
            this.pnlScreen.TabIndex = 13;
            // 
            // lblScreen
            // 
            this.lblScreen.AutoSize = true;
            this.lblScreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblScreen.Location = new System.Drawing.Point(165, 5);
            this.lblScreen.Name = "lblScreen";
            this.lblScreen.Size = new System.Drawing.Size(96, 29);
            this.lblScreen.TabIndex = 0;
            this.lblScreen.Text = "Screen";
            // 
            // clbSeats
            // 
            this.clbSeats.CheckOnClick = true;
            this.clbSeats.ColumnWidth = 138;
            this.clbSeats.Font = new System.Drawing.Font("Consolas", 9F);
            this.clbSeats.FormattingEnabled = true;
            this.clbSeats.Location = new System.Drawing.Point(30, 215);
            this.clbSeats.MultiColumn = true;
            this.clbSeats.Name = "clbSeats";
            this.clbSeats.Size = new System.Drawing.Size(730, 72);
            this.clbSeats.TabIndex = 14;
            this.clbSeats.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbSeats_ItemCheck);
            // 
            // pnlLegend
            // 
            this.pnlLegend.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLegend.Controls.Add(this.lblLegendSelected);
            this.pnlLegend.Controls.Add(this.lblLegendSold);
            this.pnlLegend.Controls.Add(this.lblLegendVIP);
            this.pnlLegend.Controls.Add(this.lblLegendThuong);
            this.pnlLegend.Controls.Add(this.lblLegendVot);
            this.pnlLegend.Location = new System.Drawing.Point(30, 460);
            this.pnlLegend.Name = "pnlLegend";
            this.pnlLegend.Size = new System.Drawing.Size(730, 35);
            this.pnlLegend.TabIndex = 15;
            // 
            // lblLegendSelected
            // 
            this.lblLegendSelected.AutoSize = true;
            this.lblLegendSelected.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLegendSelected.Location = new System.Drawing.Point(510, 8);
            this.lblLegendSelected.Name = "lblLegendSelected";
            this.lblLegendSelected.Size = new System.Drawing.Size(102, 18);
            this.lblLegendSelected.TabIndex = 4;
            this.lblLegendSelected.Text = "🟧 Đang chọn";
            // 
            // lblLegendSold
            // 
            this.lblLegendSold.AutoSize = true;
            this.lblLegendSold.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLegendSold.Location = new System.Drawing.Point(400, 8);
            this.lblLegendSold.Name = "lblLegendSold";
            this.lblLegendSold.Size = new System.Drawing.Size(77, 18);
            this.lblLegendSold.TabIndex = 3;
            this.lblLegendSold.Text = "⬛ Đã bán";
            // 
            // lblLegendVIP
            // 
            this.lblLegendVIP.AutoSize = true;
            this.lblLegendVIP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLegendVIP.Location = new System.Drawing.Point(270, 8);
            this.lblLegendVIP.Name = "lblLegendVIP";
            this.lblLegendVIP.Size = new System.Drawing.Size(103, 18);
            this.lblLegendVIP.TabIndex = 2;
            this.lblLegendVIP.Text = "🟦 VIP (200%)";
            // 
            // lblLegendThuong
            // 
            this.lblLegendThuong.AutoSize = true;
            this.lblLegendThuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLegendThuong.Location = new System.Drawing.Point(120, 8);
            this.lblLegendThuong.Name = "lblLegendThuong";
            this.lblLegendThuong.Size = new System.Drawing.Size(124, 18);
            this.lblLegendThuong.TabIndex = 1;
            this.lblLegendThuong.Text = "⬜ Thường (100%)";
            // 
            // lblLegendVot
            // 
            this.lblLegendVot.AutoSize = true;
            this.lblLegendVot.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblLegendVot.Location = new System.Drawing.Point(10, 8);
            this.lblLegendVot.Name = "lblLegendVot";
            this.lblLegendVot.Size = new System.Drawing.Size(88, 18);
            this.lblLegendVot.TabIndex = 0;
            this.lblLegendVot.Text = "⬜ Vớt (25%)";
            // 
            // Bai04
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 680);
            this.Controls.Add(this.pnlLegend);
            this.Controls.Add(this.clbSeats);
            this.Controls.Add(this.pnlScreen);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.cboRoom);
            this.Controls.Add(this.lblRoom);
            this.Controls.Add(this.cboMovie);
            this.Controls.Add(this.lblMovie);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.lblCustomerName);
            this.Controls.Add(this.lblTitle);
            this.Name = "Bai04";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bài 4";
            this.pnlScreen.ResumeLayout(false);
            this.pnlScreen.PerformLayout();
            this.pnlLegend.ResumeLayout(false);
            this.pnlLegend.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblMovie;
        private System.Windows.Forms.ComboBox cboMovie;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.ComboBox cboRoom;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Panel pnlScreen;
        private System.Windows.Forms.Label lblScreen;
        private System.Windows.Forms.CheckedListBox clbSeats;
        private System.Windows.Forms.Panel pnlLegend;
        private System.Windows.Forms.Label lblLegendVot;
        private System.Windows.Forms.Label lblLegendThuong;
        private System.Windows.Forms.Label lblLegendVIP;
        private System.Windows.Forms.Label lblLegendSold;
        private System.Windows.Forms.Label lblLegendSelected;
    }
}