using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpLearn
{
    public class ClassData
    {
        public int num =100;
        // 数据帧长度
        
        const int lenFrame = 16 * 1024; // 帧长度
        const int lenHead = 8;          // 帧头长度
        const int lenCheck = 4;         // 校验区长度
                                        //const int lenControl = lenFrame - lenHead - lenCheck;    // 控制区长度
                                        // 参数
        public UInt16 numIndex = 0;   // 帧编号
        public UInt16 fromWhere = 0;  // 0XFFFF：此帧由接口返回，0X0000：此帧由处理器返回
        public UInt16 curDownFrameIndex = 0;  // 当前下行帧序号
        public UInt16 lastOkFrameIndex = 0; // 上一个正确的下行帧编号
        public int errCode = 0;    // 错误码
        public bool bError = false;
        public bool bErrFrameHead = false;
        public bool bErrFrameIndex = false;
        public bool bErrHeadFrameFcs = false;
        public bool bErrDataLen = false;
        public bool bErrDataFcs = false;

        public bool bMainBoardUsb = false;
        public bool bMainBoardOpticalFiber_1 = false;
        public bool bMainBoardOpticalFiber_2 = false;
        public bool bMainBoardLVDS_1 = false;
        public bool bMainBoardLVDS_2 = false;
        public bool bMainBoardRS485 = false;
        public bool bSubBoard_1_OpticalFiber_1 = false;
        public bool bSubBoard_1_OpticalFiber_2 = false;
        public bool bSubBoard_2_OpticalFiber_1 = false;
        public bool bSubBoard_2_OpticalFiber_2 = false;

        public bool[] bSubBoard_1_LVDSs = new bool[16];
        public bool[] bSubBoard_2_LVDSs = new bool[16];

        public byte feedbackMoveConfig = 0;
        public byte feedbackMoveCtrl = 0;
        public byte feedbackPrintConfig = 0;
        public byte feedbackPrintCtrl = 0;
        public byte feedbackIoCtrl = 0;
        public byte[] feedbackSpeedCurvesX = new byte[6];
        public byte[] feedbackSpeedCurvesY = new byte[6];
        public byte[] feedbackSpeedCurvesZ = new byte[6];
        
        // 禁止外部构造，通过工厂函数创建
        private ClassData()
        {
        }

        // 工厂函数，创建实例
        public static ClassData CreateFrame(int num)
        {
            ClassData frame = new ClassData();
            frame.numIndex = 123;
            return frame;
        }
    }
}
