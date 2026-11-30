namespace HotelManagement.BaoCao
{
    partial class FormBaoCaoThongKe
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
            panelTop = new Panel();
            labelTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            labelDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            btnXemThongKe = new Button();
            panelContent = new Panel();
            panelCard1 = new Panel();
            picCard1 = new PictureBox();
            lblTitleCard1 = new Label();
            lblValCard1 = new Label();
            panelCard2 = new Panel();
            picCard2 = new PictureBox();
            lblTitleCard2 = new Label();
            lblValCard2 = new Label();
            panelCard3 = new Panel();
            picCard3 = new PictureBox();
            lblTitleCard3 = new Label();
            lblValCard3 = new Label();
            panelLeft = new Panel();
            panelRank1 = new Panel();
            picRank1 = new PictureBox();
            lblTitleRank1 = new Label();
            lblValRank1 = new Label();
            panelRank2 = new Panel();
            picRank2 = new PictureBox();
            lblTitleRank2 = new Label();
            lblValRank2 = new Label();
            panelRank3 = new Panel();
            picRank3 = new PictureBox();
            lblTitleRank3 = new Label();
            lblValRank3 = new Label();
            panelPieChart = new Panel();
            lblTitlePie = new Label();
            panelRight = new Panel();
            panelBarDoanhThu = new Panel();
            lblTitleBarDoanhThu = new Label();
            panelBarSoLuong = new Panel();
            lblTitleBarSoLuong = new Label();
            panelTop.SuspendLayout();
            panelContent.SuspendLayout();
            panelCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard1).BeginInit();
            panelCard2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard2).BeginInit();
            panelCard3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard3).BeginInit();
            panelLeft.SuspendLayout();
            panelRank1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picRank1).BeginInit();
            panelRank2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picRank2).BeginInit();
            panelRank3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picRank3).BeginInit();
            panelPieChart.SuspendLayout();
            panelRight.SuspendLayout();
            panelBarDoanhThu.SuspendLayout();
            panelBarSoLuong.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(labelTuNgay);
            panelTop.Controls.Add(dtpTuNgay);
            panelTop.Controls.Add(labelDenNgay);
            panelTop.Controls.Add(dtpDenNgay);
            panelTop.Controls.Add(btnXemThongKe);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1160, 55);
            panelTop.TabIndex = 0;
            // 
            // labelTuNgay
            // 
            labelTuNgay.AutoSize = true;
            labelTuNgay.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTuNgay.Location = new Point(25, 17);
            labelTuNgay.Name = "labelTuNgay";
            labelTuNgay.Size = new Size(74, 23);
            labelTuNgay.TabIndex = 0;
            labelTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(105, 14);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(180, 30);
            dtpTuNgay.TabIndex = 1;
            // 
            // labelDenNgay
            // 
            labelDenNgay.AutoSize = true;
            labelDenNgay.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDenNgay.Location = new Point(320, 17);
            labelDenNgay.Name = "labelDenNgay";
            labelDenNgay.Size = new Size(87, 23);
            labelDenNgay.TabIndex = 2;
            labelDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(415, 14);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(180, 30);
            dtpDenNgay.TabIndex = 3;
            // 
            // btnXemThongKe
            // 
            btnXemThongKe.BackColor = Color.DodgerBlue;
            btnXemThongKe.FlatStyle = FlatStyle.Flat;
            btnXemThongKe.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXemThongKe.ForeColor = Color.White;
            btnXemThongKe.Location = new Point(630, 11);
            btnXemThongKe.Name = "btnXemThongKe";
            btnXemThongKe.Size = new Size(160, 35);
            btnXemThongKe.TabIndex = 4;
            btnXemThongKe.Text = "Xem thống kê";
            btnXemThongKe.UseVisualStyleBackColor = false;
            btnXemThongKe.Click += btnXemThongKe_Click;
            // 
            // panelContent
            // 
            panelContent.AutoScroll = true;
            panelContent.BackColor = Color.FromArgb(245, 245, 250);
            panelContent.Controls.Add(panelCard1);
            panelContent.Controls.Add(panelCard2);
            panelContent.Controls.Add(panelCard3);
            panelContent.Controls.Add(panelLeft);
            panelContent.Controls.Add(panelRight);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 55);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1160, 795);
            panelContent.TabIndex = 1;
            // 
            // panelCard1
            // 
            panelCard1.BackColor = Color.FromArgb(255, 110, 100);
            panelCard1.Controls.Add(picCard1);
            panelCard1.Controls.Add(lblTitleCard1);
            panelCard1.Controls.Add(lblValCard1);
            panelCard1.Location = new Point(25, 15);
            panelCard1.Name = "panelCard1";
            panelCard1.Size = new Size(345, 80);
            panelCard1.TabIndex = 0;
            // 
            // picCard1
            // 
            picCard1.Image = Properties.Resources.DoanhThuThue;
            picCard1.Location = new Point(15, 15);
            picCard1.Name = "picCard1";
            picCard1.Size = new Size(50, 50);
            picCard1.SizeMode = PictureBoxSizeMode.Zoom;
            picCard1.TabIndex = 0;
            picCard1.TabStop = false;
            // 
            // lblTitleCard1
            // 
            lblTitleCard1.AutoSize = true;
            lblTitleCard1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitleCard1.ForeColor = Color.White;
            lblTitleCard1.Location = new Point(80, 15);
            lblTitleCard1.Name = "lblTitleCard1";
            lblTitleCard1.Size = new Size(183, 23);
            lblTitleCard1.TabIndex = 1;
            lblTitleCard1.Text = "Doanh thu thuê phòng";
            // 
            // lblValCard1
            // 
            lblValCard1.AutoSize = true;
            lblValCard1.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValCard1.ForeColor = Color.White;
            lblValCard1.Location = new Point(80, 40);
            lblValCard1.Name = "lblValCard1";
            lblValCard1.Size = new Size(77, 30);
            lblValCard1.TabIndex = 2;
            lblValCard1.Text = "0 VND";
            // 
            // panelCard2
            // 
            panelCard2.BackColor = Color.FromArgb(230, 175, 100);
            panelCard2.Controls.Add(picCard2);
            panelCard2.Controls.Add(lblTitleCard2);
            panelCard2.Controls.Add(lblValCard2);
            panelCard2.Location = new Point(395, 15);
            panelCard2.Name = "panelCard2";
            panelCard2.Size = new Size(345, 80);
            panelCard2.TabIndex = 1;
            // 
            // picCard2
            // 
            picCard2.Image = Properties.Resources.DoanhThu;
            picCard2.Location = new Point(15, 15);
            picCard2.Name = "picCard2";
            picCard2.Size = new Size(50, 50);
            picCard2.SizeMode = PictureBoxSizeMode.Zoom;
            picCard2.TabIndex = 0;
            picCard2.TabStop = false;
            // 
            // lblTitleCard2
            // 
            lblTitleCard2.AutoSize = true;
            lblTitleCard2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitleCard2.ForeColor = Color.White;
            lblTitleCard2.Location = new Point(80, 15);
            lblTitleCard2.Name = "lblTitleCard2";
            lblTitleCard2.Size = new Size(150, 23);
            lblTitleCard2.TabIndex = 1;
            lblTitleCard2.Text = "Doanh thu dịch vụ";
            // 
            // lblValCard2
            // 
            lblValCard2.AutoSize = true;
            lblValCard2.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValCard2.ForeColor = Color.White;
            lblValCard2.Location = new Point(80, 40);
            lblValCard2.Name = "lblValCard2";
            lblValCard2.Size = new Size(77, 30);
            lblValCard2.TabIndex = 2;
            lblValCard2.Text = "0 VND";
            // 
            // panelCard3
            // 
            panelCard3.BackColor = Color.FromArgb(100, 195, 130);
            panelCard3.Controls.Add(picCard3);
            panelCard3.Controls.Add(lblTitleCard3);
            panelCard3.Controls.Add(lblValCard3);
            panelCard3.Location = new Point(765, 15);
            panelCard3.Name = "panelCard3";
            panelCard3.Size = new Size(365, 80);
            panelCard3.TabIndex = 2;
            // 
            // picCard3
            // 
            picCard3.Image = Properties.Resources.SoPhongDat;
            picCard3.Location = new Point(15, 15);
            picCard3.Name = "picCard3";
            picCard3.Size = new Size(50, 50);
            picCard3.SizeMode = PictureBoxSizeMode.Zoom;
            picCard3.TabIndex = 0;
            picCard3.TabStop = false;
            // 
            // lblTitleCard3
            // 
            lblTitleCard3.AutoSize = true;
            lblTitleCard3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitleCard3.ForeColor = Color.White;
            lblTitleCard3.Location = new Point(80, 15);
            lblTitleCard3.Name = "lblTitleCard3";
            lblTitleCard3.Size = new Size(111, 23);
            lblTitleCard3.TabIndex = 1;
            lblTitleCard3.Text = "Số phòng đặt";
            // 
            // lblValCard3
            // 
            lblValCard3.AutoSize = true;
            lblValCard3.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValCard3.ForeColor = Color.White;
            lblValCard3.Location = new Point(80, 40);
            lblValCard3.Name = "lblValCard3";
            lblValCard3.Size = new Size(26, 30);
            lblValCard3.TabIndex = 2;
            lblValCard3.Text = "0";
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(panelRank1);
            panelLeft.Controls.Add(panelRank2);
            panelLeft.Controls.Add(panelRank3);
            panelLeft.Controls.Add(panelPieChart);
            panelLeft.Location = new Point(25, 110);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(490, 660);
            panelLeft.TabIndex = 3;
            // 
            // panelRank1
            // 
            panelRank1.BackColor = Color.White;
            panelRank1.Controls.Add(picRank1);
            panelRank1.Controls.Add(lblTitleRank1);
            panelRank1.Controls.Add(lblValRank1);
            panelRank1.Location = new Point(0, 0);
            panelRank1.Name = "panelRank1";
            panelRank1.Size = new Size(490, 65);
            panelRank1.TabIndex = 0;
            // 
            // picRank1
            // 
            picRank1.Image = Properties.Resources.top1;
            picRank1.Location = new Point(12, 12);
            picRank1.Name = "picRank1";
            picRank1.Size = new Size(40, 40);
            picRank1.SizeMode = PictureBoxSizeMode.Zoom;
            picRank1.TabIndex = 0;
            picRank1.TabStop = false;
            // 
            // lblTitleRank1
            // 
            lblTitleRank1.AutoSize = true;
            lblTitleRank1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitleRank1.ForeColor = Color.Gray;
            lblTitleRank1.Location = new Point(65, 10);
            lblTitleRank1.Name = "lblTitleRank1";
            lblTitleRank1.Size = new Size(235, 21);
            lblTitleRank1.TabIndex = 1;
            lblTitleRank1.Text = "Loại phòng doanh thu cao nhất";
            // 
            // lblValRank1
            // 
            lblValRank1.AutoSize = true;
            lblValRank1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValRank1.ForeColor = Color.MediumBlue;
            lblValRank1.Location = new Point(65, 33);
            lblValRank1.Name = "lblValRank1";
            lblValRank1.Size = new Size(130, 25);
            lblValRank1.TabIndex = 2;
            lblValRank1.Text = "Chưa có số liệu";
            // 
            // panelRank2
            // 
            panelRank2.BackColor = Color.White;
            panelRank2.Controls.Add(picRank2);
            panelRank2.Controls.Add(lblTitleRank2);
            panelRank2.Controls.Add(lblValRank2);
            panelRank2.Location = new Point(0, 75);
            panelRank2.Name = "panelRank2";
            panelRank2.Size = new Size(490, 65);
            panelRank2.TabIndex = 1;
            // 
            // picRank2
            // 
            picRank2.Image = Properties.Resources.top1;
            picRank2.Location = new Point(12, 12);
            picRank2.Name = "picRank2";
            picRank2.Size = new Size(40, 40);
            picRank2.SizeMode = PictureBoxSizeMode.Zoom;
            picRank2.TabIndex = 0;
            picRank2.TabStop = false;
            // 
            // lblTitleRank2
            // 
            lblTitleRank2.AutoSize = true;
            lblTitleRank2.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitleRank2.ForeColor = Color.Gray;
            lblTitleRank2.Location = new Point(65, 10);
            lblTitleRank2.Name = "lblTitleRank2";
            lblTitleRank2.Size = new Size(222, 21);
            lblTitleRank2.TabIndex = 1;
            lblTitleRank2.Text = "Loại phòng được đặt nhiều nhất";
            // 
            // lblValRank2
            // 
            lblValRank2.AutoSize = true;
            lblValRank2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValRank2.ForeColor = Color.MediumBlue;
            lblValRank2.Location = new Point(65, 33);
            lblValRank2.Name = "lblValRank2";
            lblValRank2.Size = new Size(130, 25);
            lblValRank2.TabIndex = 2;
            lblValRank2.Text = "Chưa có số liệu";
            // 
            // panelRank3
            // 
            panelRank3.BackColor = Color.White;
            panelRank3.Controls.Add(picRank3);
            panelRank3.Controls.Add(lblTitleRank3);
            panelRank3.Controls.Add(lblValRank3);
            panelRank3.Location = new Point(0, 150);
            panelRank3.Name = "panelRank3";
            panelRank3.Size = new Size(490, 65);
            panelRank3.TabIndex = 2;
            // 
            // picRank3
            // 
            picRank3.Image = Properties.Resources.top1;
            picRank3.Location = new Point(12, 12);
            picRank3.Name = "picRank3";
            picRank3.Size = new Size(40, 40);
            picRank3.SizeMode = PictureBoxSizeMode.Zoom;
            picRank3.TabIndex = 0;
            picRank3.TabStop = false;
            // 
            // lblTitleRank3
            // 
            lblTitleRank3.AutoSize = true;
            lblTitleRank3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitleRank3.ForeColor = Color.Gray;
            lblTitleRank3.Location = new Point(65, 10);
            lblTitleRank3.Name = "lblTitleRank3";
            lblTitleRank3.Size = new Size(199, 21);
            lblTitleRank3.TabIndex = 1;
            lblTitleRank3.Text = "Dịch vụ doanh thu cao nhất";
            // 
            // lblValRank3
            // 
            lblValRank3.AutoSize = true;
            lblValRank3.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValRank3.ForeColor = Color.MediumBlue;
            lblValRank3.Location = new Point(65, 33);
            lblValRank3.Name = "lblValRank3";
            lblValRank3.Size = new Size(130, 25);
            lblValRank3.TabIndex = 2;
            lblValRank3.Text = "Chưa có số liệu";
            // 
            // panelPieChart
            // 
            panelPieChart.BackColor = Color.White;
            panelPieChart.Controls.Add(lblTitlePie);
            panelPieChart.Location = new Point(0, 225);
            panelPieChart.Name = "panelPieChart";
            panelPieChart.Size = new Size(490, 430);
            panelPieChart.TabIndex = 3;
            panelPieChart.Paint += panelPieChart_Paint;
            // 
            // lblTitlePie
            // 
            lblTitlePie.AutoSize = true;
            lblTitlePie.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitlePie.ForeColor = Color.DarkSlateBlue;
            lblTitlePie.Location = new Point(15, 15);
            lblTitlePie.Name = "lblTitlePie";
            lblTitlePie.Size = new Size(230, 25);
            lblTitlePie.TabIndex = 0;
            lblTitlePie.Text = "Các dịch vụ được sử dụng";
            // 
            // panelRight
            // 
            panelRight.Controls.Add(panelBarDoanhThu);
            panelRight.Controls.Add(panelBarSoLuong);
            panelRight.Location = new Point(530, 110);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(600, 660);
            panelRight.TabIndex = 4;
            // 
            // panelBarDoanhThu
            // 
            panelBarDoanhThu.BackColor = Color.White;
            panelBarDoanhThu.Controls.Add(lblTitleBarDoanhThu);
            panelBarDoanhThu.Location = new Point(0, 0);
            panelBarDoanhThu.Name = "panelBarDoanhThu";
            panelBarDoanhThu.Size = new Size(600, 315);
            panelBarDoanhThu.TabIndex = 0;
            panelBarDoanhThu.Paint += panelBarDoanhThu_Paint;
            // 
            // lblTitleBarDoanhThu
            // 
            lblTitleBarDoanhThu.AutoSize = true;
            lblTitleBarDoanhThu.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleBarDoanhThu.ForeColor = Color.DarkSlateBlue;
            lblTitleBarDoanhThu.Location = new Point(15, 12);
            lblTitleBarDoanhThu.Name = "lblTitleBarDoanhThu";
            lblTitleBarDoanhThu.Size = new Size(211, 25);
            lblTitleBarDoanhThu.TabIndex = 0;
            lblTitleBarDoanhThu.Text = "Doanh thu thuê phòng";
            // 
            // panelBarSoLuong
            // 
            panelBarSoLuong.BackColor = Color.White;
            panelBarSoLuong.Controls.Add(lblTitleBarSoLuong);
            panelBarSoLuong.Location = new Point(0, 335);
            panelBarSoLuong.Name = "panelBarSoLuong";
            panelBarSoLuong.Size = new Size(600, 320);
            panelBarSoLuong.TabIndex = 1;
            panelBarSoLuong.Paint += panelBarSoLuong_Paint;
            // 
            // lblTitleBarSoLuong
            // 
            lblTitleBarSoLuong.AutoSize = true;
            lblTitleBarSoLuong.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleBarSoLuong.ForeColor = Color.DarkSlateBlue;
            lblTitleBarSoLuong.Location = new Point(15, 12);
            lblTitleBarSoLuong.Name = "lblTitleBarSoLuong";
            lblTitleBarSoLuong.Size = new Size(167, 25);
            lblTitleBarSoLuong.TabIndex = 0;
            lblTitleBarSoLuong.Text = "Số phòng được đặt";
            // 
            // FormBaoCaoThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 850);
            Controls.Add(panelContent);
            Controls.Add(panelTop);
            Name = "FormBaoCaoThongKe";
            Text = "Báo cáo thống kê hoạt động kinh doanh";
            Load += FormBaoCaoThongKe_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelContent.ResumeLayout(false);
            panelCard1.ResumeLayout(false);
            panelCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCard1).EndInit();
            panelCard2.ResumeLayout(false);
            panelCard2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCard2).EndInit();
            panelCard3.ResumeLayout(false);
            panelCard3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCard3).EndInit();
            panelLeft.ResumeLayout(false);
            panelRank1.ResumeLayout(false);
            panelRank1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picRank1).EndInit();
            panelRank2.ResumeLayout(false);
            panelRank2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picRank2).EndInit();
            panelRank3.ResumeLayout(false);
            panelRank3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picRank3).EndInit();
            panelPieChart.ResumeLayout(false);
            panelPieChart.PerformLayout();
            panelRight.ResumeLayout(false);
            panelBarDoanhThu.ResumeLayout(false);
            panelBarDoanhThu.PerformLayout();
            panelBarSoLuong.ResumeLayout(false);
            panelBarSoLuong.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label labelTuNgay;
        private DateTimePicker dtpTuNgay;
        private Label labelDenNgay;
        private DateTimePicker dtpDenNgay;
        private Button btnXemThongKe;
        private Panel panelContent;
        private Panel panelCard1;
        private PictureBox picCard1;
        private Label lblTitleCard1;
        private Label lblValCard1;
        private Panel panelCard2;
        private PictureBox picCard2;
        private Label lblTitleCard2;
        private Label lblValCard2;
        private Panel panelCard3;
        private PictureBox picCard3;
        private Label lblTitleCard3;
        private Label lblValCard3;
        private Panel panelLeft;
        private Panel panelRank1;
        private PictureBox picRank1;
        private Label lblTitleRank1;
        private Label lblValRank1;
        private Panel panelRank2;
        private PictureBox picRank2;
        private Label lblTitleRank2;
        private Label lblValRank2;
        private Panel panelRank3;
        private PictureBox picRank3;
        private Label lblTitleRank3;
        private Label lblValRank3;
        private Panel panelPieChart;
        private Label lblTitlePie;
        private Panel panelRight;
        private Panel panelBarDoanhThu;
        private Label lblTitleBarDoanhThu;
        private Panel panelBarSoLuong;
        private Label lblTitleBarSoLuong;
    }
}
