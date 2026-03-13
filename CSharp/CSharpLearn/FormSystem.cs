using CSharpLearn.Gbf_Lib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CSharpLearn
{
    public partial class FormSystem : Form
    {
        public FormSystem()
        {
            InitializeComponent();
        }

        private void FormSystem_Load(object sender, EventArgs e)
        {

        }
        
        private void btnReadSystemInf_Click(object sender, EventArgs e)
        {
            ReadMomery();
        }

        private void btnCPUUse_Click(object sender, EventArgs e)
        {
            ReadCPUUse();
        }

        private void ReadMomery()
        {
            string msg = "";

            long total =Gbf_System.GetTotalPhysicalMemory();
            long free =Gbf_System.GetAvailablePhysicalMemory();
            long used = total - free;

            msg += string.Format("Total memory: {0} bytes, {1} GB.", total, Gbf_System.ToFileFormat(total, FileSizeUnit.GB).ToString("0.00")) + Environment.NewLine;
            msg += string.Format("Used memory: {0} bytes, {1} GB.", used, Gbf_System.ToFileFormat(used, FileSizeUnit.GB).ToString("0.00")) + Environment.NewLine;
            msg +=string.Format("Free memory: {0} bytes, {1} GB.", free, Gbf_System.ToFileFormat(free, FileSizeUnit.GB).ToString("0.00")) + Environment.NewLine;
            txtMsg.Text = msg;
        }

        private void ReadSystemInf1()
        {
        }

        private void ReadSystemInf2()
        {
            // 获取系统中每个进程的信息
            // 每个进程都有独占的内存量，总和就是已用内存

            long total = 0;

            this.listView1.View = View.Details;
            this.listView1.Columns.Add("Processes", 100, HorizontalAlignment.Left);
            this.listView1.Columns.Add("Memory used", 100, HorizontalAlignment.Left);
            this.listView1.Columns.Add("进程优先级", 100, HorizontalAlignment.Left);

            Process[] processes = Process.GetProcesses();
            Process instance;

            total = 0;
            for (int i = 0; i < processes.Length; i++)
            {
                instance = processes[i];
                ListViewItem tempItem = new ListViewItem();
                tempItem.Text = instance.ProcessName;
                tempItem.SubItems.Add(instance.PrivateMemorySize64.ToString());
                tempItem.SubItems.Add(instance.BasePriority.ToString());
                this.listView1.Items.Add(tempItem);

                total += instance.PrivateMemorySize64;
            }
            txtMsg.Text = "已用内存：" + total +" 字节" + String.Format("{0:f2}GB", (double)total / 1024/1024/1024);
        }

        

        private void ReadCPUUse()
        {
            float value = Gbf_System.GetCPUUse();
            string msg = "CPU使用率：" + value.ToString("0.0") + "%";
            txtMsg.Text = msg;
        }

    }
}
