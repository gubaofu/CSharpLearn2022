using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn
{
    /* .NET WinForms 的事件机制，同步阻塞；
     * ✅ 所以记住一句话：“设置控件属性 → 触发事件 → 事件处理完 → 回到下一行”
     */
    public partial class FormEventHandle : Form
    {
        public FormEventHandle()
        {
            InitializeComponent();
        }

        private void FormEventHandle_Load(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            Console.WriteLine("2. ValueChanged 事件被触发！");

            // 模拟一些耗时操作
            System.Threading.Thread.Sleep(1000);

            Console.WriteLine("3. ValueChanged 事件处理完成");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Console.WriteLine("1. 开始设置 Value");

            numericUpDown1.Value += 1;

            Console.WriteLine("4. 设置 Value 完成，继续执行");
        }
    }
}
