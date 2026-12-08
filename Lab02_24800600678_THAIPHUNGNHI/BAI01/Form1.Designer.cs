namespace BAI01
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
            txtSo1 = new TextBox();
            btnCong = new Button();
            label2 = new Label();
            txtSo2 = new TextBox();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            btnXoaLichSu = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lstLichSu = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 45);
            label1.Name = "label1";
            label1.Size = new Size(56, 15);
            label1.TabIndex = 0;
            label1.Text = "Số thứ 1 :";
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(132, 47);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(322, 23);
            txtSo1.TabIndex = 1;
            // 
            // btnCong
            // 
            btnCong.Location = new Point(69, 131);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(75, 39);
            btnCong.TabIndex = 2;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnCong_nenha;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(72, 90);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 0;
            label2.Text = "Số thứ 2 :";
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(132, 87);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(322, 23);
            txtSo2.TabIndex = 1;
            // 
            // btnTru
            // 
            btnTru.Location = new Point(178, 131);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(75, 39);
            btnTru.TabIndex = 2;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnTru_ne;
            // 
            // btnNhan
            // 
            btnNhan.Location = new Point(281, 131);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(75, 39);
            btnNhan.TabIndex = 2;
            btnNhan.Text = "X";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnNhan_ne;
            // 
            // btnChia
            // 
            btnChia.Location = new Point(379, 131);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(75, 39);
            btnChia.TabIndex = 2;
            btnChia.Text = "/";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnChia_Click;
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Location = new Point(360, 189);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(94, 23);
            btnXoaLichSu.TabIndex = 2;
            btnXoaLichSu.Text = "Xóa lịch sử ";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(69, 197);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 0;
            label3.Text = "Kết quả :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(72, 235);
            label4.Name = "label4";
            label4.Size = new Size(98, 15);
            label4.TabIndex = 0;
            label4.Text = "Lịch sử tính toán ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(128, 197);
            label5.Name = "label5";
            label5.Size = new Size(28, 15);
            label5.TabIndex = 0;
            label5.Text = ".......";
            // 
            // lstLichSu
            // 
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(72, 263);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(382, 109);
            lstLichSu.TabIndex = 3;
            lstLichSu.SelectedIndexChanged += lstLichSu_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(649, 394);
            Controls.Add(lstLichSu);
            Controls.Add(btnChia);
            Controls.Add(btnTru);
            Controls.Add(btnNhan);
            Controls.Add(btnXoaLichSu);
            Controls.Add(btnCong);
            Controls.Add(txtSo2);
            Controls.Add(label2);
            Controls.Add(txtSo1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSo1;
        private Button btnCong;
        private Label label2;
        private TextBox txtSo2;
        private Button btnTru;
        private Button btnNhan;

        private Button btnXoaLichSu;
        private Label label3;
        private Label label4;
        private Label label5;
        private ListBox lstLichSu;
        private Button btnChia;
    }
}
