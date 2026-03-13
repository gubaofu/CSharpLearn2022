using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn.Gbf_Lib
{
	enum MoveTypeEnum
	{
		MoveCenter = 0,
		MoveLeft,
		MoveRight,
		MoveTop,
		MoveBottom,
		MoveLeftTop,
		MoveRightTop,
		MoveLeftBottom,
		MoveRightBottom
	};

	class SelectRect
	{
		#region private
		private double m_Edit_Region_1 = 0;
		private double m_Edit_Region_2 = 0;
		private double m_Edit_Region_3 = 0;
		private double m_Edit_Region_4 = 0;

		private Bitmap m_pImage;       //原始图像
		private Bitmap m_image;
		private bool m_bMove;       //移动调整矩形框
		private bool m_bMoveLeft = true, m_bMoveTop = true, m_bMoveRight = true, m_bMoveBottom = true; // 矩形框是否可以向左、上、右或者下移动。
		private const int m_cBorderWidth = 15;
		private MoveTypeEnum m_moveType;  // 矩形框变动类型 0整个移动 1234边移动 5678拐角移动
		private Point m_pStart;  //拖拽前位置，鼠标按下的起始点
		private int m_iLStart, m_iRStart, m_iTStart, m_iBStart;  //拖拽前位置
		private Rectangle m_rcStart;  //拖拽前位置
		private Rectangle m_rcOld;
		private Rectangle m_rcNew;
		private Rectangle rcBorderL, rcBorderR, rcBorderT, rcBorderB;  //矩形框上下左右边界区域
		private Rectangle rcBorderLT, rcBorderRT, rcBorderLB, rcBorderRB;  //矩形框拐角边界区域
		private Rectangle rcCenter;  //矩形框中心区域
		private bool bFlag = false;
		private bool m_bMouseDown = false;  //鼠标按下
		private double m_dSizeScale = 1; // 尺寸与显示图像比例
		private double m_dPixelSize; // 原始图像的一个像素尺寸，单位mm。
		private Rectangle m_rcValueImage;// 真实的图像区域,即图像在控件中的区域
		private string m_sFilePath;

		#endregion

		#region public
		float m_fImageW, m_fImageH; // 图片的尺寸，单位mm

		public SelectRect()
		{

		}

		void LoadImageData(Bitmap image)  // 加载图片
		{

		}
		void LoadImageData(string filePath) // 加载图片
		{

		}
		void DrawRect()  // 绘制选中区域

		{

		}
		void AdjustRegion(int flag, float value) // 调整选中区域
		{

		}

		void ResetSelectRect()  // 选中区域重置
		{

		}
		void SetSelectAllRect()  // 选中所有区域
		{

		}
		Rectangle GetSelectRectOld() // 获取选中区域坐标
		{
			return new Rectangle(0, 0, 0, 0);
		}
		void GetSelectRect(ref float x, ref float y, ref float w, ref float h) // 返回选中区域尺寸
		{

		}

		bool ImageCopy(Bitmap srcImage, Bitmap destImage, double xScale, double yScale, double wScale, double hScale)
		{
			return true;
		}
		bool ImageCopy(Bitmap srcImage, Bitmap destImage, Rectangle rect)
		{
			return true;
		}
		public void MouseDown(object sender, MouseEventArgs e)
		{
		}

		public void MouseMove(object sender, MouseEventArgs e)
		{

		}

		public void MouseUp(object sender, MouseEventArgs e)
		{

		}
		#endregion
	}
}
