using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CSharpLearn.PublicModel;

namespace CSharpLearn
{
    public partial class FormDataGridView : Form
    {
        public FormDataGridView()
        {
            InitializeComponent();
        }

        private void FormDataGridView_Load(object sender, EventArgs e)
        {

        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            // 表格属性
            dataGridView1.AllowDrop = true;
            dataGridView1.AllowUserToAddRows = true; 
            dataGridView1.AllowUserToDeleteRows = true;
            dataGridView1.AllowUserToResizeRows = true;
            dataGridView1.AllowUserToResizeColumns = true;
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.ReadOnly = false;
            var currRow = dataGridView1.CurrentRow;
            var currCell = dataGridView1.CurrentCell;

            // 列属性
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("c1", "head1");
            dataGridView1.Columns.Add("c2", "head2");
            dataGridView1.Columns.Add("c3", "head3");
            dataGridView1.Columns.Add("c4", "head4");

            dataGridView1.Columns[0].Width = 100; // 列宽
            dataGridView1.Columns[0].ReadOnly = true; // 只读，不可修改
            dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable; // 不可排序

            // 行属性
            int index = this.dataGridView1.Rows.Add();
            dataGridView1.Rows[index].Height = 30;
            int iRow = dataGridView1.Rows[index].Index; // 行号
            dataGridView1.Rows[index].ReadOnly = true;
            dataGridView1.Rows[index].Resizable = DataGridViewTriState.True;
            dataGridView1.Rows[index].HeaderCell.Value = index.ToString();

            // 单元格属性
            // HeaderCell.Value 必须要字符串类型才能显示，整数类型不显示
            dataGridView1.Rows[index].Cells[0].Value = "编号 "+ index;
            dataGridView1.Rows[index].Cells[0].Style.BackColor = Color.LightGreen; // 背景色
            dataGridView1.Rows[index].Cells[1].Value = "姓名";
            dataGridView1.Rows[index].Cells[2].Value = "年龄";

            for (int i = 0; i < 5; i++)
            {
                this.dataGridView1.Rows.Add();
            }

        }

        void SetTable(int rows, int cols)
        {
            dataGridView1.Columns.Clear();
            for (int i = 0; i < cols; i++)
            {
                DataGridViewCheckBoxColumn col = new DataGridViewCheckBoxColumn();
                col.HeaderText = (i + 1).ToString();
                col.Width = 20;
                dataGridView1.Columns.Add(col);
            }

            dataGridView1.RowCount = rows;
            for (int i = 0; i < rows; i++)
            {
                dataGridView1.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void btnChkBox_Click(object sender, EventArgs e)
        {
            SetTable(4, 4);
        }


        List<Student> students = new List<Student>();

        private void btnInit_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 10; i++)
            {
                students.Add(new Student(i + 1, "zhang" + (i + 1), "Nan", 10, "4年级"));
            }
            dataGridView2.DataSource = students;
        }
        
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            foreach (var item in students)
            {
                item.Age += 1;
            }
            dataGridView2.Invalidate();
        }

    }
}
