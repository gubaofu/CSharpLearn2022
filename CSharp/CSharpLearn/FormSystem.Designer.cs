namespace CSharpLearn
{
    partial class FormSystem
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
            this.btnReadSystemInf = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.txtMsg = new System.Windows.Forms.TextBox();
            this.btnCPUUse = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnReadSystemInf
            // 
            this.btnReadSystemInf.Location = new System.Drawing.Point(12, 246);
            this.btnReadSystemInf.Name = "btnReadSystemInf";
            this.btnReadSystemInf.Size = new System.Drawing.Size(106, 23);
            this.btnReadSystemInf.TabIndex = 0;
            this.btnReadSystemInf.Text = "读系统内存信息";
            this.btnReadSystemInf.UseVisualStyleBackColor = true;
            this.btnReadSystemInf.Click += new System.EventHandler(this.btnReadSystemInf_Click);
            // 
            // listView1
            // 
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 12);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(642, 159);
            this.listView1.TabIndex = 1;
            this.listView1.UseCompatibleStateImageBehavior = false;
            // 
            // txtMsg
            // 
            this.txtMsg.Location = new System.Drawing.Point(12, 177);
            this.txtMsg.Multiline = true;
            this.txtMsg.Name = "txtMsg";
            this.txtMsg.Size = new System.Drawing.Size(342, 63);
            this.txtMsg.TabIndex = 2;
            // 
            // btnCPUUse
            // 
            this.btnCPUUse.Location = new System.Drawing.Point(12, 275);
            this.btnCPUUse.Name = "btnCPUUse";
            this.btnCPUUse.Size = new System.Drawing.Size(75, 23);
            this.btnCPUUse.TabIndex = 3;
            this.btnCPUUse.Text = "读CPU使用率";
            this.btnCPUUse.UseVisualStyleBackColor = true;
            this.btnCPUUse.Click += new System.EventHandler(this.btnCPUUse_Click);
            // 
            // FormSystem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCPUUse);
            this.Controls.Add(this.txtMsg);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.btnReadSystemInf);
            this.Name = "FormSystem";
            this.Text = "FormSystem";
            this.Load += new System.EventHandler(this.FormSystem_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReadSystemInf;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.TextBox txtMsg;
        private System.Windows.Forms.Button btnCPUUse;
    }
}