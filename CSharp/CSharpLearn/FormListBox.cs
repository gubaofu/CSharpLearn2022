using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// 参考
/*
版权声明：本文为CSDN博主「shifenglv」的原创文章，遵循CC 4.0 BY-SA版权协议，转载请附上原文出处链接及本声明。
原文链接：https://blog.csdn.net/qq_28249373/article/details/74905884
 */

namespace CSharpLearn
{
    public partial class FormListBox : Form
    {
        public FormListBox()
        {
            InitializeComponent();
        }

        private void FormListBox_Load(object sender, EventArgs e)
        {
            Init_CheckedListBox();
        }

        /* CheckedListBox 示例
         */
        private void Init_CheckedListBox()
        {
            //（1）CheckOnClick属性
            // CheckOnClick属性是布尔类型的值，如果为True，那么单击条目就能将条目勾选；如果为false，则要双击条目才能将其勾选。
            checkedListBox1.CheckOnClick = false;

            //（2）ColumnWidth属性
            // ColumnWitdh属性是整型数据，表示多列条目各列的列宽。该属性只有在MultiColumn属性（允许多列显示）设置为true时才有意义。
            checkedListBox1.ColumnWidth = 50;

            // （3）MultiColumn属性
            // MultiColumn属性是布尔类型的值，指示是否开启多列显示条目。该属性是配合ColumnWidth属性一起使用。
            checkedListBox1.MultiColumn = true;

            // （4）SelectMode属性
            // 该属性指示列表将是单选还是多选，这里的“选”表示选中而不是“勾选”，选中后条目会高亮，但条目左边的小方框不会勾选。
            // 在CheckedLIstBox控件中，不支持多项选择，该属性只有两个值是有效的，分别是None和One。
            // None表示条目不能被选中，左边的小方框也不能被勾选；One表示只有一个条目可以被选中（但勾选可以选多项）。
            checkedListBox1.SelectionMode = SelectionMode.One;

            //（5）Sorted属性
            // 该属性是布尔累心的值，如果为true，则条目会根据字母进行排序，如果为false，则不进行排序。
            checkedListBox1.Sorted = true;

            // （7）Items属性
            //获取列表中条目的集合，通过下标获取指定条目。
            object item = checkedListBox1.Items[0];

            //（8）SelectedItem属性和SelectedItems属性
            //SelectedItem属性作用是获取选中的条目，而SelectedItems属性是一个数组，保存着被选中的条目的集合，可通过下标来获取条目。用法如下：

            object item2 = checkedListBox1.SelectedItem;
            for (int i = 0; i < checkedListBox1.SelectedItems.Count; i++)
            {
                object item3 = checkedListBox1.SelectedItems[i];
            }
            checkedListBox1.Items.Add(item);


            // 方法 ===================================================================
            /*
             * Add方法
            该方法用于动态添加条目。用法如下：
             */
            checkedListBox1.Items.Add("条目1");//参数可以是一个字符串或者是一个条目
            checkedListBox1.Items.Add("条目2", true);///第二个参数是布尔类型的，指示是否让条目被勾选

            // GetItemChecked方法
            // 该方法返回第i项条目是否被勾选（不是选中），如果是则返回true,否则为false。参数是条目的索引值。其用法如下：
            // SetItemChecked方法
            // 设置第i项条目是否被选中，参数有两个，第一个是索引，第二个是布尔值。第二个参数如果选true，则将第i项设置为勾选，否则设置为不勾选。其用法如下：
            for (int i = 0; i <checkedListBox1.Items.Count; i++)
            {
                bool isChecked = checkedListBox1.GetItemChecked(i);
                checkedListBox1.SetItemChecked(i, true);
            }
        }


        private void btnMove_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.CheckedItems.Count >0)
            {
                listBox1.Items.Clear();
                foreach (string item in checkedListBox1.CheckedItems)
                {
                    listBox1.Items.Add(item);
                }

                // 重置选中状态
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    checkedListBox1.SetItemChecked(i,   false);
                }
            }
        }


        private void btnTest_Click(object sender, EventArgs e)
        {
            Test_Traverse();
        }
        
        void Test_Traverse()
        {
            bool bChecked = false;
            string msg = "";

            msg = "items_all: ";
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                msg += checkedListBox1.Items[i].ToString() + ", ";
            }

            msg = "items_checked: ";
            for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
            {
                msg += checkedListBox1.CheckedItems[i].ToString() + ", ";
            }

            msg = "items_all_check: ";
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                bool isChecked = checkedListBox1.GetItemChecked(i);
                msg += "I-"+ i + "=" + isChecked.ToString() + ", ";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string msg = "";
            msg = "Item-" + checkedListBox1.Items.Count;
            checkedListBox1.Items.Add(msg);
        }
    }
}
