namespace Lab1
{
    partial class BAI5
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
            this.NumA = new System.Windows.Forms.TextBox();
            this.NumB = new System.Windows.Forms.TextBox();
            this.ChucNang = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.KetQua = new System.Windows.Forms.TextBox();
            this.Tinh = new System.Windows.Forms.Button();
            this.Delete = new System.Windows.Forms.Button();
            this.Exit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nhập A:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(420, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nhập B:";
            // 
            // NumA
            // 
            this.NumA.Location = new System.Drawing.Point(97, 67);
            this.NumA.Name = "NumA";
            this.NumA.Size = new System.Drawing.Size(167, 22);
            this.NumA.TabIndex = 2;
            // 
            // NumB
            // 
            this.NumB.Location = new System.Drawing.Point(505, 70);
            this.NumB.Name = "NumB";
            this.NumB.Size = new System.Drawing.Size(167, 22);
            this.NumB.TabIndex = 3;
            // 
            // ChucNang
            // 
            this.ChucNang.FormattingEnabled = true;
            this.ChucNang.Items.AddRange(new object[] {
            "Bảng cửu chương",
            "Tính toán giá trị"});
            this.ChucNang.Location = new System.Drawing.Point(263, 156);
            this.ChucNang.Name = "ChucNang";
            this.ChucNang.Size = new System.Drawing.Size(182, 24);
            this.ChucNang.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(13, 283);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 24);
            this.label3.TabIndex = 5;
            this.label3.Text = "Kết quả:";
            // 
            // KetQua
            // 
            this.KetQua.Location = new System.Drawing.Point(16, 310);
            this.KetQua.Multiline = true;
            this.KetQua.Name = "KetQua";
            this.KetQua.ReadOnly = true;
            this.KetQua.Size = new System.Drawing.Size(449, 388);
            this.KetQua.TabIndex = 6;
            // 
            // Tinh
            // 
            this.Tinh.Location = new System.Drawing.Point(97, 206);
            this.Tinh.Name = "Tinh";
            this.Tinh.Size = new System.Drawing.Size(111, 61);
            this.Tinh.TabIndex = 7;
            this.Tinh.Text = "Tính toán giá trị";
            this.Tinh.UseVisualStyleBackColor = true;
            this.Tinh.Click += new System.EventHandler(this.Tinh_Click);
            // 
            // Delete
            // 
            this.Delete.Location = new System.Drawing.Point(295, 206);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(111, 61);
            this.Delete.TabIndex = 8;
            this.Delete.Text = "Xóa";
            this.Delete.UseVisualStyleBackColor = true;
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // Exit
            // 
            this.Exit.Location = new System.Drawing.Point(505, 206);
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(111, 61);
            this.Exit.TabIndex = 9;
            this.Exit.Text = "Thoát";
            this.Exit.UseVisualStyleBackColor = true;
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // BAI5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 710);
            this.Controls.Add(this.Exit);
            this.Controls.Add(this.Delete);
            this.Controls.Add(this.Tinh);
            this.Controls.Add(this.KetQua);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ChucNang);
            this.Controls.Add(this.NumB);
            this.Controls.Add(this.NumA);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "BAI5";
            this.Text = "BAI5";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox NumA;
        private System.Windows.Forms.TextBox NumB;
        private System.Windows.Forms.ComboBox ChucNang;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox KetQua;
        private System.Windows.Forms.Button Tinh;
        private System.Windows.Forms.Button Delete;
        private System.Windows.Forms.Button Exit;
    }
}