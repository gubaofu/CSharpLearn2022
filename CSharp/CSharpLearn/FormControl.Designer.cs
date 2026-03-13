namespace CSharpLearn
{
    partial class FormControl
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
            this.btnProofMultiClick = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnProofMultiClick
            // 
            this.btnProofMultiClick.Location = new System.Drawing.Point(55, 63);
            this.btnProofMultiClick.Name = "btnProofMultiClick";
            this.btnProofMultiClick.Size = new System.Drawing.Size(75, 23);
            this.btnProofMultiClick.TabIndex = 0;
            this.btnProofMultiClick.Text = "防重复点击";
            this.btnProofMultiClick.UseVisualStyleBackColor = true;
            this.btnProofMultiClick.Click += new System.EventHandler(this.btnProofMultiClick_Click);
            // 
            // FormControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnProofMultiClick);
            this.Name = "FormControl";
            this.Text = "FormControl";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnProofMultiClick;
    }
}