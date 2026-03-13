namespace CSharpLearn
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.btnChildForm = new System.Windows.Forms.Button();
            this.txtKey = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMsg = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNumber = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnPrograssBar = new System.Windows.Forms.Button();
            this.btnLargeFile = new System.Windows.Forms.Button();
            this.btnSystem = new System.Windows.Forms.Button();
            this.btnFontAndColor = new System.Windows.Forms.Button();
            this.btnTracePoint = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnLabel = new System.Windows.Forms.Button();
            this.btnTextBox = new System.Windows.Forms.Button();
            this.btnRadioButton = new System.Windows.Forms.Button();
            this.btnListBox = new System.Windows.Forms.Button();
            this.btnListView = new System.Windows.Forms.Button();
            this.btnTabControl = new System.Windows.Forms.Button();
            this.btnMenu = new System.Windows.Forms.Button();
            this.btnMDI = new System.Windows.Forms.Button();
            this.btnUsrControl = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.btnDataGridView = new System.Windows.Forms.Button();
            this.btnGroupBox = new System.Windows.Forms.Button();
            this.btnFile = new System.Windows.Forms.Button();
            this.btnWndMsg = new System.Windows.Forms.Button();
            this.btnImage = new System.Windows.Forms.Button();
            this.btnSpark = new System.Windows.Forms.Button();
            this.btnThreadPool = new System.Windows.Forms.Button();
            this.btnCppDll = new System.Windows.Forms.Button();
            this.btnDraw = new System.Windows.Forms.Button();
            this.nudCount = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnTestForm = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(674, 296);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnChildForm
            // 
            this.btnChildForm.Location = new System.Drawing.Point(16, 181);
            this.btnChildForm.Name = "btnChildForm";
            this.btnChildForm.Size = new System.Drawing.Size(75, 23);
            this.btnChildForm.TabIndex = 1;
            this.btnChildForm.Text = "ChildForm";
            this.btnChildForm.UseVisualStyleBackColor = true;
            this.btnChildForm.Click += new System.EventHandler(this.btnChildForm_Click);
            // 
            // txtKey
            // 
            this.txtKey.Location = new System.Drawing.Point(16, 24);
            this.txtKey.Name = "txtKey";
            this.txtKey.Size = new System.Drawing.Size(101, 21);
            this.txtKey.TabIndex = 2;
            this.txtKey.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKey_KeyDown);
            this.txtKey.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtKey_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 12);
            this.label1.TabIndex = 3;
            this.label1.Text = "限制输入只浮点数";
            // 
            // txtMsg
            // 
            this.txtMsg.Location = new System.Drawing.Point(456, 19);
            this.txtMsg.Multiline = true;
            this.txtMsg.Name = "txtMsg";
            this.txtMsg.Size = new System.Drawing.Size(332, 157);
            this.txtMsg.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(466, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 5;
            this.label2.Text = "Msg：";
            // 
            // txtNumber
            // 
            this.txtNumber.Location = new System.Drawing.Point(16, 67);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.Size = new System.Drawing.Size(101, 21);
            this.txtNumber.TabIndex = 6;
            this.txtNumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNumber_KeyDown);
            this.txtNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 12);
            this.label3.TabIndex = 7;
            this.label3.Text = "只数字可复制粘贴";
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.Location = new System.Drawing.Point(16, 114);
            this.maskedTextBox1.Mask = "0000年90月90日 90时00分";
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.Size = new System.Drawing.Size(155, 21);
            this.maskedTextBox1.TabIndex = 8;
            this.maskedTextBox1.ValidatingType = typeof(System.DateTime);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 99);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(131, 12);
            this.label4.TabIndex = 9;
            this.label4.Text = "maskedTextBox特殊格式";
            // 
            // btnPrograssBar
            // 
            this.btnPrograssBar.Location = new System.Drawing.Point(16, 152);
            this.btnPrograssBar.Name = "btnPrograssBar";
            this.btnPrograssBar.Size = new System.Drawing.Size(89, 23);
            this.btnPrograssBar.TabIndex = 10;
            this.btnPrograssBar.Text = "PrograssBar";
            this.btnPrograssBar.UseVisualStyleBackColor = true;
            this.btnPrograssBar.Click += new System.EventHandler(this.btnPrograssBar_Click);
            // 
            // btnLargeFile
            // 
            this.btnLargeFile.Location = new System.Drawing.Point(16, 210);
            this.btnLargeFile.Name = "btnLargeFile";
            this.btnLargeFile.Size = new System.Drawing.Size(75, 23);
            this.btnLargeFile.TabIndex = 11;
            this.btnLargeFile.Text = "LargeFile";
            this.btnLargeFile.UseVisualStyleBackColor = true;
            this.btnLargeFile.Click += new System.EventHandler(this.btnLargeFile_Click);
            // 
            // btnSystem
            // 
            this.btnSystem.Location = new System.Drawing.Point(16, 239);
            this.btnSystem.Name = "btnSystem";
            this.btnSystem.Size = new System.Drawing.Size(75, 23);
            this.btnSystem.TabIndex = 12;
            this.btnSystem.Text = "System";
            this.btnSystem.UseVisualStyleBackColor = true;
            this.btnSystem.Click += new System.EventHandler(this.btnSystem_Click);
            // 
            // btnFontAndColor
            // 
            this.btnFontAndColor.Location = new System.Drawing.Point(16, 269);
            this.btnFontAndColor.Name = "btnFontAndColor";
            this.btnFontAndColor.Size = new System.Drawing.Size(75, 23);
            this.btnFontAndColor.TabIndex = 13;
            this.btnFontAndColor.Text = "字体和颜色";
            this.btnFontAndColor.UseVisualStyleBackColor = true;
            this.btnFontAndColor.Click += new System.EventHandler(this.btnFontAndColor_Click);
            // 
            // btnTracePoint
            // 
            this.btnTracePoint.Location = new System.Drawing.Point(16, 296);
            this.btnTracePoint.Name = "btnTracePoint";
            this.btnTracePoint.Size = new System.Drawing.Size(75, 23);
            this.btnTracePoint.TabIndex = 14;
            this.btnTracePoint.Text = "追踪点";
            this.btnTracePoint.UseVisualStyleBackColor = true;
            this.btnTracePoint.Click += new System.EventHandler(this.btnTracePoint_Click);
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(496, 296);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(75, 23);
            this.btnTest.TabIndex = 15;
            this.btnTest.Text = "Test";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // btnLabel
            // 
            this.btnLabel.Location = new System.Drawing.Point(16, 325);
            this.btnLabel.Name = "btnLabel";
            this.btnLabel.Size = new System.Drawing.Size(75, 23);
            this.btnLabel.TabIndex = 16;
            this.btnLabel.Text = "Label";
            this.btnLabel.UseVisualStyleBackColor = true;
            this.btnLabel.Click += new System.EventHandler(this.btnLabel_Click);
            // 
            // btnTextBox
            // 
            this.btnTextBox.Location = new System.Drawing.Point(16, 354);
            this.btnTextBox.Name = "btnTextBox";
            this.btnTextBox.Size = new System.Drawing.Size(75, 23);
            this.btnTextBox.TabIndex = 17;
            this.btnTextBox.Text = "TextBox";
            this.btnTextBox.UseVisualStyleBackColor = true;
            this.btnTextBox.Click += new System.EventHandler(this.btnTextBox_Click);
            // 
            // btnRadioButton
            // 
            this.btnRadioButton.Location = new System.Drawing.Point(16, 383);
            this.btnRadioButton.Name = "btnRadioButton";
            this.btnRadioButton.Size = new System.Drawing.Size(89, 23);
            this.btnRadioButton.TabIndex = 18;
            this.btnRadioButton.Text = "RadioButton";
            this.btnRadioButton.UseVisualStyleBackColor = true;
            this.btnRadioButton.Click += new System.EventHandler(this.btnRadioButton_Click);
            // 
            // btnListBox
            // 
            this.btnListBox.Location = new System.Drawing.Point(138, 138);
            this.btnListBox.Name = "btnListBox";
            this.btnListBox.Size = new System.Drawing.Size(75, 23);
            this.btnListBox.TabIndex = 19;
            this.btnListBox.Text = "ListBox";
            this.btnListBox.UseVisualStyleBackColor = true;
            this.btnListBox.Click += new System.EventHandler(this.btnListBox_Click);
            // 
            // btnListView
            // 
            this.btnListView.Location = new System.Drawing.Point(138, 167);
            this.btnListView.Name = "btnListView";
            this.btnListView.Size = new System.Drawing.Size(75, 23);
            this.btnListView.TabIndex = 20;
            this.btnListView.Text = "ListView";
            this.btnListView.UseVisualStyleBackColor = true;
            this.btnListView.Click += new System.EventHandler(this.btnListView_Click);
            // 
            // btnTabControl
            // 
            this.btnTabControl.Location = new System.Drawing.Point(138, 225);
            this.btnTabControl.Name = "btnTabControl";
            this.btnTabControl.Size = new System.Drawing.Size(75, 23);
            this.btnTabControl.TabIndex = 21;
            this.btnTabControl.Text = "TabControl";
            this.btnTabControl.UseVisualStyleBackColor = true;
            this.btnTabControl.Click += new System.EventHandler(this.btnTabControl_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.Location = new System.Drawing.Point(138, 254);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(75, 23);
            this.btnMenu.TabIndex = 22;
            this.btnMenu.Text = "Menu";
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnMDI
            // 
            this.btnMDI.Location = new System.Drawing.Point(138, 283);
            this.btnMDI.Name = "btnMDI";
            this.btnMDI.Size = new System.Drawing.Size(75, 23);
            this.btnMDI.TabIndex = 23;
            this.btnMDI.Text = "MDI多文档";
            this.btnMDI.UseVisualStyleBackColor = true;
            this.btnMDI.Click += new System.EventHandler(this.btnMDI_Click);
            // 
            // btnUsrControl
            // 
            this.btnUsrControl.Location = new System.Drawing.Point(138, 313);
            this.btnUsrControl.Name = "btnUsrControl";
            this.btnUsrControl.Size = new System.Drawing.Size(75, 23);
            this.btnUsrControl.TabIndex = 24;
            this.btnUsrControl.Text = "UsrControl";
            this.btnUsrControl.UseVisualStyleBackColor = true;
            this.btnUsrControl.Click += new System.EventHandler(this.btnUsrControl_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(136, 347);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 25;
            this.label5.Text = "版本更新";
            // 
            // btnDataGridView
            // 
            this.btnDataGridView.Location = new System.Drawing.Point(138, 196);
            this.btnDataGridView.Name = "btnDataGridView";
            this.btnDataGridView.Size = new System.Drawing.Size(91, 23);
            this.btnDataGridView.TabIndex = 26;
            this.btnDataGridView.Text = "DataGridView";
            this.btnDataGridView.UseVisualStyleBackColor = true;
            this.btnDataGridView.Click += new System.EventHandler(this.btnDataGridView_Click);
            // 
            // btnGroupBox
            // 
            this.btnGroupBox.Location = new System.Drawing.Point(138, 373);
            this.btnGroupBox.Name = "btnGroupBox";
            this.btnGroupBox.Size = new System.Drawing.Size(75, 23);
            this.btnGroupBox.TabIndex = 27;
            this.btnGroupBox.Text = "GroupBox";
            this.btnGroupBox.UseVisualStyleBackColor = true;
            this.btnGroupBox.Click += new System.EventHandler(this.btnGroupBox_Click);
            // 
            // btnFile
            // 
            this.btnFile.Location = new System.Drawing.Point(138, 403);
            this.btnFile.Name = "btnFile";
            this.btnFile.Size = new System.Drawing.Size(75, 23);
            this.btnFile.TabIndex = 28;
            this.btnFile.Text = "File";
            this.btnFile.UseVisualStyleBackColor = true;
            this.btnFile.Click += new System.EventHandler(this.btnFile_Click);
            // 
            // btnWndMsg
            // 
            this.btnWndMsg.Location = new System.Drawing.Point(260, 138);
            this.btnWndMsg.Name = "btnWndMsg";
            this.btnWndMsg.Size = new System.Drawing.Size(75, 23);
            this.btnWndMsg.TabIndex = 29;
            this.btnWndMsg.Text = "WndMsg";
            this.btnWndMsg.UseVisualStyleBackColor = true;
            this.btnWndMsg.Click += new System.EventHandler(this.btnWndMsg_Click);
            // 
            // btnImage
            // 
            this.btnImage.Location = new System.Drawing.Point(260, 167);
            this.btnImage.Name = "btnImage";
            this.btnImage.Size = new System.Drawing.Size(75, 23);
            this.btnImage.TabIndex = 30;
            this.btnImage.Text = "Image";
            this.btnImage.UseVisualStyleBackColor = true;
            this.btnImage.Click += new System.EventHandler(this.btnImage_Click);
            // 
            // btnSpark
            // 
            this.btnSpark.Location = new System.Drawing.Point(260, 196);
            this.btnSpark.Name = "btnSpark";
            this.btnSpark.Size = new System.Drawing.Size(75, 23);
            this.btnSpark.TabIndex = 31;
            this.btnSpark.Text = "背景闪烁";
            this.btnSpark.UseVisualStyleBackColor = true;
            this.btnSpark.Click += new System.EventHandler(this.btnSpark_Click);
            // 
            // btnThreadPool
            // 
            this.btnThreadPool.Location = new System.Drawing.Point(260, 239);
            this.btnThreadPool.Name = "btnThreadPool";
            this.btnThreadPool.Size = new System.Drawing.Size(75, 23);
            this.btnThreadPool.TabIndex = 32;
            this.btnThreadPool.Text = "ThreadPool";
            this.btnThreadPool.UseVisualStyleBackColor = true;
            this.btnThreadPool.Click += new System.EventHandler(this.btnThreadPool_Click);
            // 
            // btnCppDll
            // 
            this.btnCppDll.Location = new System.Drawing.Point(260, 283);
            this.btnCppDll.Name = "btnCppDll";
            this.btnCppDll.Size = new System.Drawing.Size(75, 23);
            this.btnCppDll.TabIndex = 33;
            this.btnCppDll.Text = "调用C++dll";
            this.btnCppDll.UseVisualStyleBackColor = true;
            this.btnCppDll.Click += new System.EventHandler(this.btnCppDll_Click);
            // 
            // btnDraw
            // 
            this.btnDraw.Location = new System.Drawing.Point(260, 325);
            this.btnDraw.Name = "btnDraw";
            this.btnDraw.Size = new System.Drawing.Size(75, 23);
            this.btnDraw.TabIndex = 34;
            this.btnDraw.Text = "Draw 画图";
            this.btnDraw.UseVisualStyleBackColor = true;
            this.btnDraw.Click += new System.EventHandler(this.btnDraw_Click);
            // 
            // nudCount
            // 
            this.nudCount.Location = new System.Drawing.Point(480, 228);
            this.nudCount.Name = "nudCount";
            this.nudCount.Size = new System.Drawing.Size(75, 21);
            this.nudCount.TabIndex = 35;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(480, 255);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 36;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnTestForm
            // 
            this.btnTestForm.Location = new System.Drawing.Point(496, 347);
            this.btnTestForm.Name = "btnTestForm";
            this.btnTestForm.Size = new System.Drawing.Size(75, 23);
            this.btnTestForm.TabIndex = 37;
            this.btnTestForm.Text = "Test Form";
            this.btnTestForm.UseVisualStyleBackColor = true;
            this.btnTestForm.Click += new System.EventHandler(this.btnTestForm_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnTestForm);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.nudCount);
            this.Controls.Add(this.btnDraw);
            this.Controls.Add(this.btnCppDll);
            this.Controls.Add(this.btnThreadPool);
            this.Controls.Add(this.btnSpark);
            this.Controls.Add(this.btnImage);
            this.Controls.Add(this.btnWndMsg);
            this.Controls.Add(this.btnFile);
            this.Controls.Add(this.btnGroupBox);
            this.Controls.Add(this.btnDataGridView);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnUsrControl);
            this.Controls.Add(this.btnMDI);
            this.Controls.Add(this.btnMenu);
            this.Controls.Add(this.btnTabControl);
            this.Controls.Add(this.btnListView);
            this.Controls.Add(this.btnListBox);
            this.Controls.Add(this.btnRadioButton);
            this.Controls.Add(this.btnTextBox);
            this.Controls.Add(this.btnLabel);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.btnTracePoint);
            this.Controls.Add(this.btnFontAndColor);
            this.Controls.Add(this.btnSystem);
            this.Controls.Add(this.btnLargeFile);
            this.Controls.Add(this.btnPrograssBar);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.maskedTextBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtNumber);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtMsg);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtKey);
            this.Controls.Add(this.btnChildForm);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "FormMain";
            this.Load += new System.EventHandler(this.FormMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnChildForm;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMsg;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNumber;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnPrograssBar;
        private System.Windows.Forms.Button btnLargeFile;
        private System.Windows.Forms.Button btnSystem;
        private System.Windows.Forms.Button btnFontAndColor;
        private System.Windows.Forms.Button btnTracePoint;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnLabel;
        private System.Windows.Forms.Button btnTextBox;
        private System.Windows.Forms.Button btnRadioButton;
        private System.Windows.Forms.Button btnListBox;
        private System.Windows.Forms.Button btnListView;
        private System.Windows.Forms.Button btnTabControl;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Button btnMDI;
        private System.Windows.Forms.Button btnUsrControl;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnDataGridView;
        private System.Windows.Forms.Button btnGroupBox;
        private System.Windows.Forms.Button btnFile;
        private System.Windows.Forms.Button btnWndMsg;
        private System.Windows.Forms.Button btnImage;
        private System.Windows.Forms.Button btnSpark;
        private System.Windows.Forms.Button btnThreadPool;
        private System.Windows.Forms.Button btnCppDll;
        private System.Windows.Forms.Button btnDraw;
        private System.Windows.Forms.NumericUpDown nudCount;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnTestForm;
    }
}

