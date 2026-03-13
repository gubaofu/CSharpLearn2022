namespace CSharpLearn
{
    partial class FormFileLarge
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
            this.btnCreateLargeFile = new System.Windows.Forms.Button();
            this.btnReadLargeFile = new System.Windows.Forms.Button();
            this.btnMomory = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCreateLargeFile
            // 
            this.btnCreateLargeFile.Location = new System.Drawing.Point(74, 69);
            this.btnCreateLargeFile.Name = "btnCreateLargeFile";
            this.btnCreateLargeFile.Size = new System.Drawing.Size(75, 23);
            this.btnCreateLargeFile.TabIndex = 0;
            this.btnCreateLargeFile.Text = "制作大文件";
            this.btnCreateLargeFile.UseVisualStyleBackColor = true;
            this.btnCreateLargeFile.Click += new System.EventHandler(this.btnCreateLargeFile_Click);
            // 
            // btnReadLargeFile
            // 
            this.btnReadLargeFile.Location = new System.Drawing.Point(74, 110);
            this.btnReadLargeFile.Name = "btnReadLargeFile";
            this.btnReadLargeFile.Size = new System.Drawing.Size(75, 23);
            this.btnReadLargeFile.TabIndex = 1;
            this.btnReadLargeFile.Text = "读大文件";
            this.btnReadLargeFile.UseVisualStyleBackColor = true;
            this.btnReadLargeFile.Click += new System.EventHandler(this.btnReadLargeFile_Click);
            // 
            // btnMomory
            // 
            this.btnMomory.Location = new System.Drawing.Point(74, 151);
            this.btnMomory.Name = "btnMomory";
            this.btnMomory.Size = new System.Drawing.Size(75, 23);
            this.btnMomory.TabIndex = 2;
            this.btnMomory.Text = "内存释放";
            this.btnMomory.UseVisualStyleBackColor = true;
            this.btnMomory.Click += new System.EventHandler(this.btnMomory_Click);
            // 
            // FormLargeFile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnMomory);
            this.Controls.Add(this.btnReadLargeFile);
            this.Controls.Add(this.btnCreateLargeFile);
            this.Name = "FormLargeFile";
            this.Text = "FormLargeFile";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCreateLargeFile;
        private System.Windows.Forms.Button btnReadLargeFile;
        private System.Windows.Forms.Button btnMomory;
    }
}