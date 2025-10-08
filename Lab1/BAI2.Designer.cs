namespace Lab1
{
    partial class BAI2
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
            this.SoThuNhat = new System.Windows.Forms.TextBox();
            this.SoThuHai = new System.Windows.Forms.TextBox();
            this.SoThuBa = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Min = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Max = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.Find = new System.Windows.Forms.Button();
            this.Delete = new System.Windows.Forms.Button();
            this.Exit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.89565F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Số thứ nhất:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 11.89565F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(367, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Số thứ hai:";
            // 
            // SoThuNhat
            // 
            this.SoThuNhat.Location = new System.Drawing.Point(151, 133);
            this.SoThuNhat.Name = "SoThuNhat";
            this.SoThuNhat.Size = new System.Drawing.Size(110, 22);
            this.SoThuNhat.TabIndex = 2;
            // 
            // SoThuHai
            // 
            this.SoThuHai.Location = new System.Drawing.Point(477, 133);
            this.SoThuHai.Name = "SoThuHai";
            this.SoThuHai.Size = new System.Drawing.Size(122, 22);
            this.SoThuHai.TabIndex = 3;
            // 
            // SoThuBa
            // 
            this.SoThuBa.Location = new System.Drawing.Point(783, 133);
            this.SoThuBa.Name = "SoThuBa";
            this.SoThuBa.Size = new System.Drawing.Size(118, 22);
            this.SoThuBa.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 11.89565F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(678, 129);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "Số thứ ba:";
            // 
            // Min
            // 
            this.Min.Location = new System.Drawing.Point(783, 341);
            this.Min.Name = "Min";
            this.Min.ReadOnly = true;
            this.Min.Size = new System.Drawing.Size(110, 22);
            this.Min.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 11.89565F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(660, 338);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 25);
            this.label4.TabIndex = 6;
            this.label4.Text = "Số nhỏ nhất:";
            // 
            // Max
            // 
            this.Max.Location = new System.Drawing.Point(151, 356);
            this.Max.Name = "Max";
            this.Max.ReadOnly = true;
            this.Max.Size = new System.Drawing.Size(110, 22);
            this.Max.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 11.89565F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(28, 353);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(115, 25);
            this.label5.TabIndex = 8;
            this.label5.Text = "Số lớn nhất:";
            // 
            // Find
            // 
            this.Find.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Find.Location = new System.Drawing.Point(108, 232);
            this.Find.Name = "Find";
            this.Find.Size = new System.Drawing.Size(153, 54);
            this.Find.TabIndex = 10;
            this.Find.Text = "Tìm";
            this.Find.UseVisualStyleBackColor = true;
            this.Find.Click += new System.EventHandler(this.Find_Click);
            // 
            // Delete
            // 
            this.Delete.Font = new System.Drawing.Font("Segoe UI", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Delete.Location = new System.Drawing.Point(400, 232);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(153, 54);
            this.Delete.TabIndex = 11;
            this.Delete.Text = "Xóa";
            this.Delete.UseVisualStyleBackColor = true;
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // Exit
            // 
            this.Exit.Font = new System.Drawing.Font("Segoe UI", 11.89565F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Exit.Location = new System.Drawing.Point(683, 232);
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(153, 54);
            this.Exit.TabIndex = 12;
            this.Exit.Text = "Thoát";
            this.Exit.UseVisualStyleBackColor = true;
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // BAI2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 455);
            this.Controls.Add(this.Exit);
            this.Controls.Add(this.Delete);
            this.Controls.Add(this.Find);
            this.Controls.Add(this.Max);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Min);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.SoThuBa);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.SoThuHai);
            this.Controls.Add(this.SoThuNhat);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "BAI2";
            this.Text = "BAI2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox SoThuNhat;
        private System.Windows.Forms.TextBox SoThuHai;
        private System.Windows.Forms.TextBox SoThuBa;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Min;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox Max;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button Find;
        private System.Windows.Forms.Button Delete;
        private System.Windows.Forms.Button Exit;
    }
}