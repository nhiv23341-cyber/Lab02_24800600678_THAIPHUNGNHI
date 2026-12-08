using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace BAI03
{
    partial class Form1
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
            groupBox1 = new FlowLayoutPanel();
            comboBox1 = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button33 = new Button();
            button42 = new Button();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(40, 96);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(430, 235);
            groupBox1.TabIndex = 0;
            groupBox1.Paint += groupBox1_Paint;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(106, 58);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(302, 28);
            comboBox1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 67);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 2;
            label1.Text = "Phim:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(495, 110);
            label2.Name = "label2";
            label2.Size = new Size(95, 20);
            label2.TabIndex = 3;
            label2.Text = "Ghế đã chọn:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(495, 142);
            label3.Name = "label3";
            label3.Size = new Size(145, 20);
            label3.TabIndex = 4;
            label3.Text = "(chưa chọn ghế nào)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(495, 235);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 5;
            label4.Text = "Tổng tiền:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(-200, -200);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 6;
            textBox1.Visible = false;
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.ForeColor = Color.Red;
            textBox2.Location = new Point(495, 258);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(160, 20);
            textBox2.TabIndex = 7;
            textBox2.Text = "0đ";
            // 
            // button33
            // 
            button33.BackColor = Color.SeaGreen;
            button33.ForeColor = Color.White;
            button33.Location = new Point(495, 330);
            button33.Name = "button33";
            button33.Size = new Size(220, 40);
            button33.TabIndex = 8;
            button33.Text = "Xác nhận đặt vé";
            button33.UseVisualStyleBackColor = false;
            // 
            // button42
            // 
            button42.BackColor = Color.DimGray;
            button42.ForeColor = Color.White;
            button42.Location = new Point(495, 380);
            button42.Name = "button42";
            button42.Size = new Size(220, 40);
            button42.TabIndex = 9;
            button42.Text = "Hủy chọn ghế";
            button42.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(85, 355);
            label5.Name = "label5";
            label5.Size = new Size(47, 20);
            label5.TabIndex = 10;
            label5.Text = "Trống";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(190, 355);
            label6.Name = "label6";
            label6.Size = new Size(81, 20);
            label6.TabIndex = 11;
            label6.Text = "Đang chọn";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(332, 355);
            label7.Name = "label7";
            label7.Size = new Size(57, 20);
            label7.TabIndex = 12;
            label7.Text = "Đã bán";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Location = new Point(42, 350);
            panel1.Name = "panel1";
            panel1.Size = new Size(32, 32);
            panel1.TabIndex = 13;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Yellow;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Location = new Point(150, 350);
            panel2.Name = "panel2";
            panel2.Size = new Size(32, 32);
            panel2.TabIndex = 14;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Red;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Location = new Point(290, 350);
            panel3.Name = "panel3";
            panel3.Size = new Size(32, 32);
            panel3.TabIndex = 15;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(752, 453);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(button42);
            Controls.Add(button33);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Đặt Vé Xem Phim";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel groupBox1;
        private ComboBox comboBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button33;
        private Button button42;
        private Label label5;
        private Label label6;
        private Label label7;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
    }
}