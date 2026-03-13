using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn
{
    public partial class FormFile : Form
    {
        // File System Watcher object.
        private FileSystemWatcher watcher;
        private delegate void UpdateWatchTextDelegate(string newText);

        public FormFile()
        {
            InitializeComponent();


            this.watcher = new FileSystemWatcher();
            this.watcher.Created += new FileSystemEventHandler(this.OnCreate);
            this.watcher.Deleted += new FileSystemEventHandler(this.OnDelete);
            this.watcher.Renamed += new RenamedEventHandler(this.OnRenamed);
            this.watcher.Changed += new FileSystemEventHandler(this.OnChanged);

        }


        // Utility method to update watch text.
        public void UpdateWatchText(string newText)
        {
            lblWatchMsg.Text = newText;
        }

        string _logDir = Environment.CurrentDirectory + @"\FileLogs";
        public void LogMsg(string msg)
        {
            DirectoryInfo aDir = new DirectoryInfo(_logDir);
            if (!aDir.Exists)
                aDir.Create();

            StreamWriter sw = new StreamWriter(_logDir + "/Log.txt", true);
            sw.WriteLine(msg);
            sw.Close();
        }

        // Define the event handlers.
        public void OnChanged(object source, FileSystemEventArgs e)
        {
            try
            {
                LogMsg(string.Format("File: {0} {1}", e.FullPath,
                             e.ChangeType.ToString()));

                this.BeginInvoke(new UpdateWatchTextDelegate(UpdateWatchText),
                   "Wrote change event to log");
            }
            catch (IOException)
            {
                this.BeginInvoke(new UpdateWatchTextDelegate(UpdateWatchText),
                   "Error Writing to log");
            }
        }

        public void OnRenamed(object source, RenamedEventArgs e)
        {
            try
            {
                LogMsg(string.Format("File renamed from {0} to {1}", e.OldName,
                             e.FullPath));

                this.BeginInvoke(new UpdateWatchTextDelegate(UpdateWatchText),
                   "Wrote renamed event to log");
            }
            catch (IOException)
            {
                this.BeginInvoke(new UpdateWatchTextDelegate(UpdateWatchText),
                   "Error Writing to log");
            }
        }

        public void OnDelete(object source, FileSystemEventArgs e)
        {
            try
            {
                LogMsg(string.Format("File: {0} Deleted", e.FullPath));

                this.BeginInvoke(new UpdateWatchTextDelegate(UpdateWatchText),
                   "Wrote delete event to log");
            }
            catch (IOException)
            {
                this.BeginInvoke(new UpdateWatchTextDelegate(UpdateWatchText),
                   "Error Writing to log");
            }
        }

        public void OnCreate(object source, FileSystemEventArgs e)
        {
            try
            {
                LogMsg(string.Format("File: {0} Created", e.FullPath));

                this.BeginInvoke(new UpdateWatchTextDelegate(UpdateWatchText),
                   "Wrote create event to log");
            }
            catch (IOException)
            {
                this.BeginInvoke(new UpdateWatchTextDelegate(UpdateWatchText),
                   "Error Writing to log");
            }
        }


        // 导入文件
        private void btnImport_Click(object sender, EventArgs e)
        {
            string msg;
            OpenFileDialog openfile = new OpenFileDialog();//定义新的文件打开位置控件

            openfile.Title = "导入文件";
            openfile.Filter = "Data Files(*.prn,*.prt)|*.prn;*.prt";//设置文件后缀的过滤  All files(*.*)|*.*
            openfile.FilterIndex = 1;
            openfile.DefaultExt = ".prt";
            openfile.Multiselect = false;
            openfile.CheckFileExists = true;
            openfile.InitialDirectory = Environment.CurrentDirectory; // 默认文件夹

            if (openfile.ShowDialog() == DialogResult.OK)//如果有选择打开文件
            {
               msg = openfile.FileName;
            }
        }

        // 导出文件
        private void btnExport_Click(object sender, EventArgs e)
        {
            string msg;
            SaveFileDialog saveFile = new SaveFileDialog();//定义新的文件打开位置控件

            saveFile.Title = "保存文件";
            saveFile.Filter = "Data Files(*.prn,*.prt)|*.prn;*.prt";//设置文件后缀的过滤  All files(*.*)|*.*
            saveFile.FilterIndex = 1;
            saveFile.FileName = "defaultName";// 默认文件名
            saveFile.DefaultExt = ".prt"; // 默认后缀
            saveFile.InitialDirectory = Environment.CurrentDirectory; // 默认文件夹

            if (saveFile.ShowDialog() == DialogResult.OK)//如果有选择打开文件
            {
                msg = saveFile.FileName;
            }
        }

        private void btnFileWatch_Click(object sender, EventArgs e)
        {
            watcher.Path = txtFilePath.Text;
            // 文件筛选器，只监控指定的文件
            //watcher.Filter = Path.GetFileName(txtFilePath.Text);
            watcher.Filter = "*.txt"; // 监控所有txt文件
            // 监控哪些属性变化
            watcher.NotifyFilter = NotifyFilters.LastWrite |
               NotifyFilters.FileName | NotifyFilters.Size;
            lblWatchMsg.Text = "Watching " + txtFilePath.Text;
            // Begin watching.
            watcher.EnableRaisingEvents = true; // 开始监控
        }

        private void FormFile_Load(object sender, EventArgs e)
        {
            btnFileWatch.Enabled = false;
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            // 只能选择文件
            //OpenFileDialog openFileDialog = new OpenFileDialog();
            //openFileDialog.Filter = "All Files|*.*";
            //if (openFileDialog.ShowDialog() == DialogResult.OK)
            //{
            //    txtFilePath.Text = openFileDialog.FileName;
            //    btnFileWatch.Enabled = true;
            //}

            // 选择文件夹
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                // （可选）设置对话框的标题
                folderDialog.Description = "请选择一个文件夹";

                // （可选）设置起始路径
                folderDialog.RootFolder = Environment.SpecialFolder.MyComputer;
                // 或者设置具体的起始路径
                // folderDialog.SelectedPath = @"C:\";

                // 显示对话框并获取用户的选择结果
                DialogResult result = folderDialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    // 用户点击了“确定”
                   txtFilePath.Text = folderDialog.SelectedPath;
                    btnFileWatch.Enabled =  true;
                }
            }
        }
    }
}
