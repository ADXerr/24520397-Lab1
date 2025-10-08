namespace Lab1
{
    partial class BAI1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SoThuNhat = new System.Windows.Forms.TextBox();
            this.SoThuHai = new System.Windows.Forms.TextBox();
            this.SumButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.KetQua = new System.Windows.Forms.TextBox();
            this.Exit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 16.27826F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(271, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(258, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tính tổng số nguyên";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(184, 174);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Số thứ nhất: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(184, 220);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số thứ hai: ";
            // 
            // SoThuNhat
            // 
            this.SoThuNhat.Location = new System.Drawing.Point(308, 178);
            this.SoThuNhat.Name = "SoThuNhat";
            this.SoThuNhat.Size = new System.Drawing.Size(290, 22);
            this.SoThuNhat.TabIndex = 3;
            // 
            // SoThuHai
            // 
            this.SoThuHai.Location = new System.Drawing.Point(308, 224);
            this.SoThuHai.Name = "SoThuHai";
            this.SoThuHai.Size = new System.Drawing.Size(290, 22);
            this.SoThuHai.TabIndex = 4;
            // 
            // SumButton
            // 
            this.SumButton.Font = new System.Drawing.Font("Segoe UI Semibold", 11.89565F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SumButton.Location = new System.Drawing.Point(308, 286);
            this.SumButton.Name = "SumButton";
            this.SumButton.Size = new System.Drawing.Size(136, 41);
            this.SumButton.TabIndex = 5;
            this.SumButton.Text = "Tính tổng";
            this.SumButton.UseVisualStyleBackColor = true;
            this.SumButton.Click += new System.EventHandler(this.SumButton_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(184, 353);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 25);
            this.label4.TabIndex = 6;
            this.label4.Text = "Kết quả:";
            // 
            // KetQua
            // 
            this.KetQua.Location = new System.Drawing.Point(308, 353);
            this.KetQua.Name = "KetQua";
            this.KetQua.ReadOnly = true;
            this.KetQua.Size = new System.Drawing.Size(290, 22);
            this.KetQua.TabIndex = 7;
            // 
            // Exit
            // 
            this.Exit.Location = new System.Drawing.Point(308, 381);
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(80, 39);
            this.Exit.TabIndex = 8;
            this.Exit.Text = "Thoát";
            this.Exit.UseVisualStyleBackColor = true;
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // BAI1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Exit);
            this.Controls.Add(this.KetQua);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.SumButton);
            this.Controls.Add(this.SoThuHai);
            this.Controls.Add(this.SoThuNhat);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "BAI1";
            this.Text = "BAI1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox SoThuNhat;
        private System.Windows.Forms.TextBox SoThuHai;
        private System.Windows.Forms.Button SumButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox KetQua;
        private System.Windows.Forms.Button Exit;
    }
}

