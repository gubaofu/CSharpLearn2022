namespace CSharpLearn
{
    partial class FormListView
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormListView));
            this.listView1 = new System.Windows.Forms.ListView();
            this.imageListSmall = new System.Windows.Forms.ImageList(this.components);
            this.imageListLarge = new System.Windows.Forms.ImageList(this.components);
            this.lblCurPath = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.radioBtnSamllIcon = new System.Windows.Forms.RadioButton();
            this.radioBtnList = new System.Windows.Forms.RadioButton();
            this.radioBtnTile = new System.Windows.Forms.RadioButton();
            this.radioBtnDetails = new System.Windows.Forms.RadioButton();
            this.radioBtnLargeIcon = new System.Windows.Forms.RadioButton();
            this.directoryTree = new System.Windows.Forms.TreeView();
            this.label1 = new System.Windows.Forms.Label();
            this.filesList = new System.Windows.Forms.ListView();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(14, 35);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(356, 265);
            this.listView1.TabIndex = 0;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.ItemActivate += new System.EventHandler(this.listView1_ItemActivate);
            // 
            // imageListSmall
            // 
            this.imageListSmall.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListSmall.ImageStream")));
            this.imageListSmall.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListSmall.Images.SetKeyName(0, "Folder 16x16.ICO");
            this.imageListSmall.Images.SetKeyName(1, "Text 16x16.ICO");
            // 
            // imageListLarge
            // 
            this.imageListLarge.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListLarge.ImageStream")));
            this.imageListLarge.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListLarge.Images.SetKeyName(0, "Folder32x32.ICO");
            this.imageListLarge.Images.SetKeyName(1, "Text 32x32.ICO");
            // 
            // lblCurPath
            // 
            this.lblCurPath.Location = new System.Drawing.Point(12, 20);
            this.lblCurPath.Name = "lblCurPath";
            this.lblCurPath.Size = new System.Drawing.Size(358, 12);
            this.lblCurPath.TabIndex = 1;
            this.lblCurPath.Text = "Current Path";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnBack);
            this.groupBox1.Controls.Add(this.radioBtnSamllIcon);
            this.groupBox1.Controls.Add(this.radioBtnList);
            this.groupBox1.Controls.Add(this.radioBtnTile);
            this.groupBox1.Controls.Add(this.radioBtnDetails);
            this.groupBox1.Controls.Add(this.radioBtnLargeIcon);
            this.groupBox1.Location = new System.Drawing.Point(386, 24);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(158, 237);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "View Mode";
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(18, 130);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // radioBtnSamllIcon
            // 
            this.radioBtnSamllIcon.AutoSize = true;
            this.radioBtnSamllIcon.Location = new System.Drawing.Point(18, 42);
            this.radioBtnSamllIcon.Name = "radioBtnSamllIcon";
            this.radioBtnSamllIcon.Size = new System.Drawing.Size(77, 16);
            this.radioBtnSamllIcon.TabIndex = 4;
            this.radioBtnSamllIcon.Text = "SmallIcon";
            this.radioBtnSamllIcon.UseVisualStyleBackColor = true;
            this.radioBtnSamllIcon.CheckedChanged += new System.EventHandler(this.radioBtnSamllIcon_CheckedChanged);
            // 
            // radioBtnList
            // 
            this.radioBtnList.AutoSize = true;
            this.radioBtnList.Location = new System.Drawing.Point(18, 64);
            this.radioBtnList.Name = "radioBtnList";
            this.radioBtnList.Size = new System.Drawing.Size(47, 16);
            this.radioBtnList.TabIndex = 3;
            this.radioBtnList.Text = "List";
            this.radioBtnList.UseVisualStyleBackColor = true;
            this.radioBtnList.CheckedChanged += new System.EventHandler(this.radioBtnList_CheckedChanged);
            // 
            // radioBtnTile
            // 
            this.radioBtnTile.AutoSize = true;
            this.radioBtnTile.Location = new System.Drawing.Point(18, 108);
            this.radioBtnTile.Name = "radioBtnTile";
            this.radioBtnTile.Size = new System.Drawing.Size(47, 16);
            this.radioBtnTile.TabIndex = 2;
            this.radioBtnTile.Text = "Tile";
            this.radioBtnTile.UseVisualStyleBackColor = true;
            this.radioBtnTile.CheckedChanged += new System.EventHandler(this.radioBtnTile_CheckedChanged);
            // 
            // radioBtnDetails
            // 
            this.radioBtnDetails.AutoSize = true;
            this.radioBtnDetails.Checked = true;
            this.radioBtnDetails.Location = new System.Drawing.Point(18, 86);
            this.radioBtnDetails.Name = "radioBtnDetails";
            this.radioBtnDetails.Size = new System.Drawing.Size(65, 16);
            this.radioBtnDetails.TabIndex = 1;
            this.radioBtnDetails.TabStop = true;
            this.radioBtnDetails.Text = "Details";
            this.radioBtnDetails.UseVisualStyleBackColor = true;
            this.radioBtnDetails.CheckedChanged += new System.EventHandler(this.radioBtnDetails_CheckedChanged);
            // 
            // radioBtnLargeIcon
            // 
            this.radioBtnLargeIcon.AutoSize = true;
            this.radioBtnLargeIcon.Location = new System.Drawing.Point(18, 20);
            this.radioBtnLargeIcon.Name = "radioBtnLargeIcon";
            this.radioBtnLargeIcon.Size = new System.Drawing.Size(77, 16);
            this.radioBtnLargeIcon.TabIndex = 0;
            this.radioBtnLargeIcon.Text = "LargeIcon";
            this.radioBtnLargeIcon.UseVisualStyleBackColor = true;
            this.radioBtnLargeIcon.CheckedChanged += new System.EventHandler(this.radioBtnLargeIcon_CheckedChanged);
            // 
            // directoryTree
            // 
            this.directoryTree.Location = new System.Drawing.Point(578, 24);
            this.directoryTree.Name = "directoryTree";
            this.directoryTree.Size = new System.Drawing.Size(260, 433);
            this.directoryTree.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(578, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 4;
            this.label1.Text = "TreeView";
            // 
            // filesList
            // 
            this.filesList.HideSelection = false;
            this.filesList.Location = new System.Drawing.Point(844, 24);
            this.filesList.Name = "filesList";
            this.filesList.Size = new System.Drawing.Size(324, 433);
            this.filesList.TabIndex = 5;
            this.filesList.UseCompatibleStateImageBehavior = false;
            // 
            // FormListView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 514);
            this.Controls.Add(this.filesList);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.directoryTree);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblCurPath);
            this.Controls.Add(this.listView1);
            this.Name = "FormListView";
            this.Text = "FormListView";
            this.Load += new System.EventHandler(this.FormListView_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ImageList imageListSmall;
        private System.Windows.Forms.ImageList imageListLarge;
        private System.Windows.Forms.Label lblCurPath;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.RadioButton radioBtnSamllIcon;
        private System.Windows.Forms.RadioButton radioBtnList;
        private System.Windows.Forms.RadioButton radioBtnTile;
        private System.Windows.Forms.RadioButton radioBtnDetails;
        private System.Windows.Forms.RadioButton radioBtnLargeIcon;
        private System.Windows.Forms.TreeView directoryTree;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView filesList;
    }
}