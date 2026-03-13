using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    class Gbf_Encryption
    {
        private string sCodeDic = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";
        private string sKey = "DongChuanGubaofu";
        private int iLoop = 15;
        const int codeLen = 20;

        private byte[] GetCodeBufFromString(string str)
        {
            int pos = 0;
            if (str.Length != codeLen)
            {
                return null;
            }

            byte[] buf = new byte[codeLen];

            for (int i = 0; i < codeLen; i++)
            {
                pos = sCodeDic.IndexOf(str[i]);
                if (pos < 0)
                {
                    return null;
                }
                buf[i] = (byte)pos;

            }
            return buf;
        }

        private byte[] GetNewKey(string key, int clientId, int boardId)
        {
            if (key.Length < 1)
            {
                return null;
            }

            byte[] keyNew = new byte[codeLen];
            byte[] buf = new byte[6];
            // clientId取1个字节足够，用2个字符表示
            // 和boardId异或，使值显示不相同
            clientId = clientId ^ boardId;
            buf[0] = (byte)(clientId % sCodeDic.Length);
            buf[1] = (byte)(clientId / sCodeDic.Length);

            // clientId取3个字节足够，用4个字符表示
            for (int i = 0; i < 4; i++)
            {
                buf[2 + i] = (byte)(boardId % sCodeDic.Length);
                boardId /= sCodeDic.Length;
            }

            for (int i = 0; i < codeLen; i++)
            {
                keyNew[i] = (byte)(key[i % key.Length] ^ buf[i % buf.Length]);
            }

            return keyNew;
        }

        private void EncryptData(byte[] buf, ref int bufLen, byte[] key, int loopNum)
        {
            byte[] bufNew = new byte[codeLen];
            byte[] bufTemp = new byte[codeLen];
            int moveStep = 0; //  移位长度

            if (bufLen != codeLen || key.Length != codeLen)
            {//原文长度要等于codeLen，否则数据会丢失；要有密钥
                bufLen = 0;
                return;
            }

            for (int i = 0; i < codeLen; i++)
            {
                bufNew[i] = buf[i % bufLen];
            }

            loopNum = loopNum / 2 * 2 + 1; // 循环次数限定为奇数
            for (int i = 0; i < codeLen; i++)
            {
                moveStep += key[i];
            }

            for (int j = 0; j < loopNum; j++)
            {
                // 移位
                moveStep = moveStep + j;
                int step = moveStep % codeLen;
                if (step == 0) step = 1;
                for (int i = 0; i < codeLen; i++)
                {
                    bufTemp[(i + step) % codeLen] = bufNew[i];
                }
                for (int i = 0; i < codeLen; i++)
                {
                    bufNew[i] = bufTemp[i];
                }
                // 交换
                for (int i = 0; i < codeLen / 2; i+= 4)
                {
                    byte temp = bufNew[i];
                    bufNew[i] = bufNew[i + 9];
                    bufNew[i + 9] = temp;
                }
                // 异或
                for (int i = 0; i < codeLen; i++)
                {
                    //  因为有字符集限制，字符集为30个左右，所以只异或最低位的4位。
                    bufNew[i] = (byte)(bufNew[i] ^ ((key[i] +j)  & 0x0F));
                }
            }

            for (int i = 0; i < codeLen; i++)
            {
                buf[i] = bufNew[i];
            }
            bufLen = codeLen;
        }

        private void DecryptData(byte[] buf, ref int bufLen, byte[] key, int loopNum)
        {
            byte[] bufNew = new byte[codeLen];
            byte[] bufTemp = new byte[codeLen];
            int moveStep = 0; //  移位长度

            if (bufLen != codeLen || key.Length != codeLen)
            {
                bufLen = 0;
                return;
            }

            for (int i = 0; i < codeLen; i++)
            {
                bufNew[i] = buf[i % bufLen];
            }

            loopNum = loopNum / 2 * 2 + 1; // 循环次数限定为奇数
            for (int i = 0; i < codeLen; i++)
            {
                moveStep += key[i];
            }
            for (int i = 0; i < loopNum; i++)
            {
                moveStep = moveStep + i;
            }

            for (int j = loopNum - 1; j >= 0; j--)
            {
                // 异或
                for (int i = 0; i < codeLen; i++)
                {
                    //  因为有字符集限制，字符集为30个左右，所以只异或最低位的4位。
                    bufNew[i] = (byte)(bufNew[i] ^ ((key[i] + j) & 0x0F));
                }

                // 交换
                for (int i = 0; i < codeLen / 2; i += 4)
                {
                    byte temp = bufNew[i];
                    bufNew[i] = bufNew[i + 9];
                    bufNew[i + 9] = temp;
                }

                // 移位
                int step = moveStep % codeLen;
                if (step == 0) step = 1;

                moveStep = moveStep - j;

                for (int i = 0; i < codeLen; i++)
                {
                    bufTemp[(codeLen + i - step) % codeLen] = bufNew[i];
                }
                for (int i = 0; i < codeLen; i++)
                {
                    bufNew[i] = bufTemp[i];
                }
            }

            for (int i = 0; i < codeLen; i++)
            {
                buf[i] = bufNew[i];
            }
            bufLen = codeLen;
        }

        private byte[] GetNewBuf(int clientId, int boardId, int timeLen)
        {
            byte[] buf = new byte[10];
            byte[] bufNew = new byte[codeLen];
            Random rd = new Random((int)DateTime.Now.Ticks + clientId + boardId + timeLen);
            int temp = 0;

            // clientId取1个字节足够，用2个字符表示
            // 和boardId异或，使值显示不相同
            clientId = clientId ^ boardId;
            buf[0] = (byte)(clientId % sCodeDic.Length);
            buf[1] = (byte)(clientId / sCodeDic.Length);

            // timeLen取3个字节足够，用4个字符表示
            // 时间放中间防止修改
            for (int i = 0; i < 4; i++)
            {
                buf[2 + i] = (byte)(timeLen % sCodeDic.Length);
                timeLen /= sCodeDic.Length;
            }
            // clientId取3个字节足够，用4个字符表示
            for (int i = 0; i < 4; i++)
            {
                buf[6 + i] = (byte)(boardId % sCodeDic.Length);
                boardId /= sCodeDic.Length;
            }

            // 添加随机数
            for (int i = 0; i < 10; i++)
            {
                bufNew[i * 2] = (byte)(rd.Next() % sCodeDic.Length); // 偶数随机数
                bufNew[i * 2 + 1] = buf[i];  // 奇数有效值
            }

            // bufNew[10]位做校验位，防止修改
            temp = 0;
            for (int i = 0; i < codeLen; i++)
            {
                if (i == 10)
                {
                    continue;
                }
                temp += bufNew[i];
            }
            bufNew[10] = (byte)(temp % sCodeDic.Length);
            
            return bufNew;
        }

        public string GetRegistCode(int clientId, int boardId, int timeLen)
        {
            string msg = "";
            byte[] bufNew;
            int bufNewLen;
            byte[] keyNew;

            try
            {
                bufNew = GetNewBuf(clientId, boardId ,timeLen);
                bufNewLen = bufNew.Length;
                keyNew = GetNewKey(sKey, clientId, boardId);

                EncryptData(bufNew, ref bufNewLen, keyNew, iLoop);
                if (bufNewLen == 0)
                {
                    return "";
                }

                for (int i = 0; i < bufNewLen; i++)
                {
                    msg += sCodeDic[bufNew[i]];
                }

                return msg;
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        
        public bool CheckRegistCode(string registCode, int clientId, int boardId, int timeLen)
        {
            byte[] buf = new byte[20];
            int bufLen = 20;
            byte[] keyNew;
            byte[] dataBuf = new byte[10];
            int temp = 0;


            buf = GetCodeBufFromString(registCode);
            if (buf == null)
            {
                return false;
            }

            keyNew = GetNewKey(sKey, clientId, boardId);
            DecryptData(buf, ref bufLen, keyNew, iLoop);

            // 校验码
            temp = 0;
            for (int i = 0; i < codeLen; i++)
            {
                if (i == 10)
                {
                    continue;
                }
                temp += buf[i];
            }
            temp = temp % sCodeDic.Length;
            if (buf[10] != temp)
            {
                return false;
            }

            for (int i = 0; i < 10; i++)
            {
                dataBuf[i] = buf[i * 2 + 1];
            }
            // boardId
            temp = 0;
            for (int i = 0; i < 4; i++)
            {
                temp = temp * sCodeDic.Length + dataBuf[9 - i];
            }
            if (temp != boardId)
            {
                return false;
            }
            // clientId
            temp = dataBuf[0] + dataBuf[1] * sCodeDic.Length;
            temp = temp ^ boardId;
            if (temp != clientId)
            {
                return false;
            }
            // timeLen
            temp = 0;
            for (int i = 0; i < 4; i++)
            {
                temp = temp * sCodeDic.Length + dataBuf[5 - i];
            }
            if (timeLen > temp)
            {
                return false;
            }

            return true;
        }
    }
}
