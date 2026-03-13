using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace CSharpLearn
{
    /*
ListView 和 ListBox 区别：
    都是用于显示项目列表的控件，但它们在功能、外观和使用场景上有显著区别。以下是两者的主要对比：

1. 功能复杂度
ListBox:
    简单直接：主要用于显示一个简单的文本项列表。
    核心功能：选择一个或多个项目（支持单选或多选）。
    数据绑定：可以轻松绑定到数据源（如数组、List、DataTable等），通过 DisplayMember 属性指定要显示的字段。
ListView:
    功能丰富：是一个更复杂的控件，提供了多种视图模式来展示数据。
    核心功能：
        多种视图：可切换为大图标、小图标、列表、详细信息（报表）等视图。
        多列显示：在“详细信息”视图下，可以像表格一样拥有多个列，显示结构化数据。
        图像支持：可以为每个项目关联图标（通过 ImageList 控件），使其更具视觉效果。
        分组：支持将项目分组显示。
        排序：内置对列进行排序的功能。

2. 数据显示方式
ListBox:
    只能显示纯文本。
    每个项目通常只对应一条记录的一个字段（或 ToString() 结果）。
    适合显示扁平化的、同质的项目列表，如城市名、文件名、选项等。
ListView:
    可以显示文本和图像。
    在“详细信息”视图下，可以显示多列数据（例如：姓名、年龄、部门），非常适合展示表格型数据。
    适合需要更多信息展示或更好视觉呈现的场景。
3. 用户交互
ListBox:
    主要交互是选择项目。
    支持单选 (SelectionMode.One) 或多选 (SelectionMode.MultiSimple / SelectionMode.MultiExtended)。
    交互方式相对单一。
ListView:
    除了选择，还支持：
    列标题点击排序。
    图标拖放操作。
    右键菜单上下文操作。
    更丰富的键盘导航。
    交互方式更多样，用户体验更接近资源管理器。

4. 性能与内存占用
ListBox:
结构简单，性能开销小，内存占用低。
对于大量纯文本项，性能表现良好。
ListView:
功能复杂，尤其是启用了图像、分组或虚拟模式时，内存和CPU开销更大。
在处理成千上万条数据时，可能需要启用 虚拟模式 (Virtual Mode) 来优化性能，只渲染可见项。

5. 使用场景总结
特性	        ListBox	                            ListView
主要用途	    简单的文本选择列表	                    复杂的数据展示，支持多列，支持图像
典型应用	    下拉选项、文件列表（仅文件名）、设置项	文件浏览器、任务管理器、产品目录、联系人列表
视图模式	    固定（垂直列表）	                    多种（图标、列表、详细信息等）
     */
    public partial class FormListView : Form
    {
        private List<string> folderPaths = new List<string>();  // 存放历史文件路径

        public FormListView()
        {
            InitializeComponent();

            listView1.LargeImageList = imageListLarge;  // ListView关联ImageList
            listView1.SmallImageList = imageListSmall;
            listView1.View = View.Details;
            CreateHeadersAndFillListView();

            string root = @"E:\";
            PaintListView(root);
            folderPaths.Add(root);
        }

        private void FormListView_Load(object sender, EventArgs e)
        {
            SetListView();


            // 参考 ：https://blog.csdn.net/eastmount/article/details/19453107

            ////实例化TreeNode类 TreeNode(string text,int imageIndex,int selectImageIndex)            
            //TreeNode rootNode = new TreeNode("我的电脑",
            //    IconIndexes.MyComputer, IconIndexes.MyComputer);  //载入显示 选择显示
            //rootNode.Tag = "我的电脑";                            //树节点数据
            //rootNode.Text = "我的电脑";                           //树节点标签内容
            //this.directoryTree.Nodes.Add(rootNode);               //树中添加根目录

            ////显示MyDocuments(我的文档)结点
            //var myDocuments = Environment.GetFolderPath           //获取计算机我的文档文件夹
            //    (Environment.SpecialFolder.MyDocuments);
            //TreeNode DocNode = new TreeNode(myDocuments);
            //DocNode.Tag = "我的文档";                            //设置结点名称
            //DocNode.Text = "我的文档";
            //DocNode.ImageIndex = IconIndexes.MyDocuments;         //设置获取结点显示图片
            //DocNode.SelectedImageIndex = IconIndexes.MyDocuments; //设置选择显示图片
            //rootNode.Nodes.Add(DocNode);                          //rootNode目录下加载节点
            //DocNode.Nodes.Add("");

            ////循环遍历计算机所有逻辑驱动器名称(盘符)
            //foreach (string drive in Environment.GetLogicalDrives())
            //{
            //    //实例化DriveInfo对象 命名空间System.IO
            //    var dir = new DriveInfo(drive);
            //    switch (dir.DriveType)           //判断驱动器类型
            //    {
            //        case DriveType.Fixed:        //仅取固定磁盘盘符 Removable-U盘 
            //            {
            //                //Split仅获取盘符字母
            //                TreeNode tNode = new TreeNode(dir.Name.Split(':')[0]);
            //                tNode.Name = dir.Name;
            //                tNode.Tag = tNode.Name;
            //                tNode.ImageIndex = IconIndexes.FixedDrive;         //获取结点显示图片
            //                tNode.SelectedImageIndex = IconIndexes.FixedDrive; //选择显示图片
            //                directoryTree.Nodes.Add(tNode);                    //加载驱动节点
            //                tNode.Nodes.Add("");
            //            }
            //            break;
            //    }
            //}
            //rootNode.Expand();
        }

        /// <summary>
        /// 自定义函数设置ListView控件初始属性
        /// </summary>
        private void SetListView()
        {
            //行和列是否显示网格线
            this.filesList.GridLines = false;
            //显示方式(注意View是Details详细显示)
            this.filesList.View = View.Details;
            //是否可编辑
            this.filesList.LabelEdit = true;
            //没有足够的空间显示时,是否添加滚动条
            this.filesList.Scrollable = true;
            //对表头进行设置
            this.filesList.HeaderStyle = ColumnHeaderStyle.Clickable;
            //是否可以选择行
            this.filesList.FullRowSelect = true;

            //设置listView列标题头 宽度为9/13 2/13 2/13 
            //其中设置标题头自动适应宽度,-1根据内容设置宽度,-2根据标题设置宽度
            this.filesList.Columns.Add("名称", 9 * filesList.Width / 13);
            this.filesList.Columns.Add("大小", 2 * filesList.Width / 13);
            this.filesList.Columns.Add("类型", 2 * filesList.Width / 13);
        }


        private void CreateHeadersAndFillListView()
        {
            ColumnHeader colHead;

            colHead = new ColumnHeader();
            colHead.Text = "FileName";
            listView1.Columns.Add(colHead);

            colHead = new ColumnHeader();
            colHead.Text = "Size";
            listView1.Columns.Add(colHead);

            colHead = new ColumnHeader();
            colHead.Text = "Date";
            listView1.Columns.Add(colHead);
        }

        private void PaintListView(string root)
        {
            try
            {
                ListViewItem viewItem;
                ListViewItem.ListViewSubItem viewSubItem;

                if (String.IsNullOrEmpty(root))
                {
                    return;
                }

                DirectoryInfo dirInfo = new DirectoryInfo(root);
                DirectoryInfo[] dirInfoArr = dirInfo.GetDirectories();
                FileInfo[] fileInfoArr = dirInfo.GetFiles();

                lblCurPath.Text = root;

                listView1.Items.Clear();
                listView1.BeginUpdate(); // 停止页面更新，防止界面闪烁卡顿。
                foreach (var item in dirInfoArr)
                {
                    viewItem = new ListViewItem();
                    viewItem.Text = item.Name;
                    viewItem.ImageIndex = 0;
                    viewItem.Tag = item.FullName;

                    viewSubItem = new ListViewItem.ListViewSubItem();
                    viewSubItem.Text = "";
                    viewItem.SubItems.Add(viewSubItem);

                    viewSubItem = new ListViewItem.ListViewSubItem();
                    viewSubItem.Text = item.LastAccessTime.ToString();
                    viewItem.SubItems.Add(viewSubItem);

                    listView1.Items.Add(viewItem);
                }

                foreach (var item in fileInfoArr)
                {
                    viewItem = new ListViewItem();
                    viewItem.Text = item.Name;
                    viewItem.ImageIndex = 1;
                    viewItem.Tag = item.FullName;

                    viewSubItem = new ListViewItem.ListViewSubItem();
                    viewSubItem.Text = item.Length.ToString();
                    viewItem.SubItems.Add(viewSubItem);

                    viewSubItem = new ListViewItem.ListViewSubItem();
                    viewSubItem.Text = item.LastAccessTime.ToString();
                    viewItem.SubItems.Add(viewSubItem);

                    listView1.Items.Add(viewItem);
                }

                listView1.EndUpdate();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void listView1_ItemActivate(object sender, EventArgs e)
        {
            ListView lw = (ListView)sender;
            ListViewItem viewItem = lw.SelectedItems[0];
            string filePath =viewItem.Tag as string;
            if (viewItem.ImageIndex == 0)
            {// 文件夹
                PaintListView(filePath);
                folderPaths.Add(filePath);
            }
            else
            {// 文件
                try
                {
                    System.Diagnostics.Process.Start(filePath); // 默认程序打开文件
                }
                catch (Exception)
                {

                    return;
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (folderPaths.Count > 1)
            {
               folderPaths.RemoveAt(folderPaths.Count - 1);
                string filePath = folderPaths[folderPaths.Count -1];
               PaintListView(filePath);
            }
            else
            {
                string filePath = folderPaths[0];
                PaintListView(filePath);
            }
        }

        private void radioBtnLargeIcon_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            if (rdb.Checked)
            {
                listView1.View = View.LargeIcon;
            }
        }

        private void radioBtnSamllIcon_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            if (rdb.Checked)
            {
                listView1.View = View.SmallIcon;
            }
        }

        private void radioBtnList_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            if (rdb.Checked)
            {
                listView1.View = View.List;
            }
        }

        private void radioBtnDetails_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            if (rdb.Checked)
            {
                listView1.View = View.Details;
            }
        }

        private void radioBtnTile_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            if (rdb.Checked)
            {
                listView1.View = View.Tile;
            }
        }

    }
}
