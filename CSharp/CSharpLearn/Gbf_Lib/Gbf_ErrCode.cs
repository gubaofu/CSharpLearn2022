using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn.Gbf_Lib
{
    public enum ErrCode
    {
        Ok = 0,
        // 数据
        ErrParameter,   // 参数错误
        ErrData,        // 数据内容错误
        ErrDataFormat,  // 数据格式错误
        ObjectNull,
        ErrNewObject,
        ErrNewMemory,
        ErrNoData,

        // 文件
        ErrFileNone,
        ErrFileCreate,
        ErrFileOpen,
        ErrFileRead,
        ErrFileWrite,
        ErrFileFormat,
        ErrFileInconsistent, // 文件内容不一致
        ErrFileTooLarge, // 文件太大

        // 自检错误
        ErrMainBrdUsb = 100,
        ErrMainBrdOpticalFiber,
        ErrMainBrdLVDS,

        // Usb
        ErrUsbWrite = 200,
        ErrUsbRead,

        // 运动
        ErrMoveLimitSensor = 300, // 限位触发
        ErrMoveLimitSensorOrgX,
        ErrMoveLimitSensorPX,
        ErrMoveLimitSensorOrgY,
        ErrMoveLimitSensorPY,
        ErrMoveLimitSensorZTop,
        ErrMoveLimitSensorZBot,

        Fail = 999
    }

    class ErrCodeHandling
    {
        private static Dictionary<ErrCode, string> m_errMsgDic = new Dictionary<ErrCode, string>();

        // 静态构造函数：在第一次使用此类之前自动调用
        static ErrCodeHandling()
        {
            foreach (ErrCode err in Enum.GetValues(typeof(ErrCode)))
            {
                m_errMsgDic.Add(err, $"Tip_{err}");
            }
        }

        public static void Handling(ErrCode errCode)
        {
            string errMsg;
            if (m_errMsgDic.ContainsKey(errCode))
            {
                errMsg = m_errMsgDic[errCode];
            }
            else
            {
                errMsg = $"Tip_Err{errCode}";
            }
            MessageBox.Show(Gbf_MultiLanguage.GetText(errMsg));
        }

        public static void ShowMessageBox(string text, string caption, MessageBoxIcon icon)
        {
            MessageBox.Show(text, caption,
                            MessageBoxButtons.OK,
                            icon,
                            MessageBoxDefaultButton.Button1,
                            MessageBoxOptions.DefaultDesktopOnly);
        }
    }
}
