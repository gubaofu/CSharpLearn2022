namespace CSharpLearn
{
    partial class FormProgressBar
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
            this.pgbBlocks = new System.Windows.Forms.ProgressBar();
            this.pgbContinuous = new System.Windows.Forms.ProgressBar();
            this.pgbMarquee = new System.Windows.Forms.ProgressBar();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // pgbBlocks
            // 
            this.pgbBlocks.Location = new System.Drawing.Point(33, 35);
            this.pgbBlocks.Name = "pgbBlocks";
            this.pgbBlocks.Size = new System.Drawing.Size(166, 23);
            this.pgbBlocks.TabIndex = 0;
            this.pgbBlocks.Click += new System.EventHandler(this.progressBar1_Click);
            // 
            // pgbContinuous
            // 
            this.pgbContinuous.Location = new System.Drawing.Point(33, 74);
            this.pgbContinuous.Name = "pgbContinuous";
            this.pgbContinuous.Size = new System.Drawing.Size(166, 23);
            this.pgbContinuous.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.pgbContinuous.TabIndex = 0;
            this.pgbContinuous.Click += new System.EventHandler(this.progressBar1_Click);
            // 
            // pgbMarquee
            // 
            this.pgbMarquee.Location = new System.Drawing.Point(33, 112);
            this.pgbMarquee.Name = "pgbMarquee";
            this.pgbMarquee.Size = new System.Drawing.Size(166, 23);
            this.pgbMarquee.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.pgbMarquee.TabIndex = 0;
            this.pgbMarquee.Click += new System.EventHandler(this.progressBar1_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(219, 112);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "开/关滚动";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormProgressBar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pgbMarquee);
            this.Controls.Add(this.pgbContinuous);
            this.Controls.Add(this.pgbBlocks);
            this.Name = "FormProgressBar";
            this.Text = "FormProgressBar";
            this.Load += new System.EventHandler(this.FormProgressBar_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ProgressBar pgbBlocks;
        private System.Windows.Forms.ProgressBar pgbContinuous;
        private System.Windows.Forms.ProgressBar pgbMarquee;
        private System.Windows.Forms.Button button1;
    }
}