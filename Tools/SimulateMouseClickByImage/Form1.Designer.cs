namespace SimulateMouseClickByImage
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
            pictureBox1 = new PictureBox();
            btnFileScan = new Button();
            txtFilePath = new TextBox();
            label3 = new Label();
            lblCursorPos = new Label();
            btnBegin = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(11, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(373, 205);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // btnFileScan
            // 
            btnFileScan.Location = new Point(337, 7);
            btnFileScan.Name = "btnFileScan";
            btnFileScan.Size = new Size(47, 23);
            btnFileScan.TabIndex = 18;
            btnFileScan.Text = "浏览";
            btnFileScan.UseVisualStyleBackColor = true;
            btnFileScan.Click += btnFileScan_Click;
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(72, 6);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.Size = new Size(263, 23);
            txtFilePath.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 9);
            label3.Name = "label3";
            label3.Size = new Size(56, 17);
            label3.TabIndex = 16;
            label3.Text = "目标图片";
            // 
            // lblCursorPos
            // 
            lblCursorPos.AutoSize = true;
            lblCursorPos.Dock = DockStyle.Bottom;
            lblCursorPos.Location = new Point(0, 277);
            lblCursorPos.Name = "lblCursorPos";
            lblCursorPos.Size = new Size(43, 17);
            lblCursorPos.TabIndex = 15;
            lblCursorPos.Text = "label3";
            // 
            // btnBegin
            // 
            btnBegin.Location = new Point(278, 245);
            btnBegin.Name = "btnBegin";
            btnBegin.Size = new Size(75, 23);
            btnBegin.TabIndex = 10;
            btnBegin.Text = "开始";
            btnBegin.UseVisualStyleBackColor = true;
            btnBegin.Click += btnBegin_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(395, 294);
            Controls.Add(pictureBox1);
            Controls.Add(btnFileScan);
            Controls.Add(txtFilePath);
            Controls.Add(label3);
            Controls.Add(lblCursorPos);
            Controls.Add(btnBegin);
            Name = "Form1";
            Text = "模拟鼠标点击";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnFileScan;
        private TextBox txtFilePath;
        private Label label3;
        private Label lblCursorPos;
        private Button btnBegin;
    }
}
