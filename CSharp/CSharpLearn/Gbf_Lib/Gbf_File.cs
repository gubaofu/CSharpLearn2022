using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn.Gbf_Lib
{
    class Gbf_File
    {
        private string m_strFilter =  "data files (*.csv)|*.csv|All files (*.*)|*.*";
        //m_strFilter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";

        public string Filter { get => m_strFilter; set => m_strFilter = value; }

        public bool WriteFileDialog(string msg)
        {
            string filePath = SaveFileDialogFun();
            if (filePath == "")
            {
                return false;
            }
            
            StreamWriter myStream;

            myStream = new StreamWriter(filePath);
            myStream.Write(msg);
            myStream.Flush();
            myStream.Close();
            return true;
        }

        public string SaveFileDialogFun()
        {
            string filePath = "";
            SaveFileDialog saveFile = new SaveFileDialog();

            saveFile.Filter = Filter;
            saveFile.RestoreDirectory = true;
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                filePath = saveFile.FileName;
            }
            return filePath;
        }

        public string OpenFileDialogFun()
        {
            string filePath = "";
            OpenFileDialog openFile = new OpenFileDialog();
            //openFile.InitialDirectory = "D:\\";
            openFile.Filter = Filter;
            openFile.RestoreDirectory = true;
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                filePath = openFile.FileName;
            }

            return filePath;
        }
    }
}
