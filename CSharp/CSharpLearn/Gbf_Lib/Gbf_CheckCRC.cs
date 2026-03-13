using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    class Gbf_CheckCRC
    {
        public const UInt32 crcInitialValue = 0XFFFFFFFF;
        public static UInt32 GetCrc32(byte[] buf, int start, int len)
        {
            return GetCrc32(buf, start, len, crcInitialValue);
        }
        public static UInt32 GetCrc32(byte[] buf, int start, int len, UInt32 initialValue)
        {
            UInt32 crcValue = initialValue;// 余数 初始值
            byte BUF_REG;

            for (int cnt = start; cnt < len; cnt++)
            {
                BUF_REG = buf[cnt];
                for (int i = 0; i < 8; i++)
                {
                    if ((crcValue & 0X00000001) != 0)
                    {
                        crcValue >>= 1;
                        if ((BUF_REG & 0x01) != 0) crcValue += 0X80000000;
                        crcValue ^= 0XEDB88320;
                    }
                    else
                    {
                        crcValue >>= 1;
                        if ((BUF_REG & 0x01) != 0) crcValue += 0X80000000;
                    }

                    BUF_REG >>= 1;
                }
            }
            return crcValue;
        }

    }

}
