using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace симулятор_физики
{
	public class волна
	{
		public Graphics gr;
		public Pen color;
		public float x;
		public float y;
		public double z;
		public double speedZ;
		public double Dz;
		public double k;
		public int type;
		public int SizeCell;
		int cellmode;
		public волна(Graphics gr, float x, float y, int SizeCell)
		{
			k = 1;
			type = 0;
			this.gr=gr;
			this.x=x;
			this.y=y;
			this.SizeCell=SizeCell;
			color = new Pen(Color.White);
			cellmode = 0;
		}
		public void Draw(bool mode)
		{
			if (mode)
			{
				if (type == 0)
				{
					int r1 = 0;
					int g1 = 0;
					int b1 = 0;
					int r2 = 0;
					int g2 = 0;
					int b2 = 0;
					if (k >= 0.25)
					{
						r1 = Convert.ToInt32((z + 127) / (Math.Log10(k) + 1)); if (r1 < 0) r1 = 0; if (r1 > 255) r1 = 255;
						g1 = Convert.ToInt32((-z + 127) / (Math.Log10(k) + 1)); if (g1 < 0) g1 = 0; if (g1 > 255) g1 = 255;
						b1 = Convert.ToInt32((-z + 127) / (Math.Log10(k) + 1)); if (b1 < 0) b1 = 0; if (b1 > 255) b1 = 255;
						r2 = Convert.ToInt32((speedZ / 2 + 127) / (Math.Log10(k) + 1)); if (r2 < 0) r2 = 0; if (r2 > 255) r2 = 255;
						g2 = Convert.ToInt32((speedZ + 127) / (Math.Log10(k) + 1)); if (g2 < 0) g2 = 0; if (g2 > 255) g2 = 255;
						b2 = Convert.ToInt32((-speedZ + 127) / (Math.Log10(k) + 1)); if (b2 < 0) b2 = 0; if (b2 > 255) b2 = 255;
					}
					color.Color = Color.FromArgb(255, (5 * r1 + 1 * r2) / 6, (1 * g1 + 1 * g2) / 2, (1 * b1 + 5 * b2) / 6);
				}
				if (type == 1)
				{
					color.Color = Color.FromArgb(255, 255, 255, 255);
				}
				if (type == 2)
				{
					color.Color = Color.FromArgb(255, 0, 0, 0);
				}
				if (type == 3)
				{
					color.Color = Color.FromArgb(255, 255, 255, 0);
				}
			}
			else
			{
				if (type == 0)
				{
					//int w = Convert.ToInt32(Math.Pow((z/11*8 * z/11*8 + speedZ*2 * speedZ*2),0.5)); if (w < 0) w = 0; if (w > 255) w = 255;
					if (k >= 0.25)
					{
						double w = Math.Pow((z * z + speedZ * speedZ), 0.5);
						int w1 = Convert.ToInt32(w - 100 * Math.Log10(k)); if (w1 < 0) w1 = 0; if (w1 > 255) w1 = 255;
						int w2 = Convert.ToInt32(w + 100 * Math.Log10(k)); if (w2 < 0) w2 = 0; if (w2 > 255) w2 = 255;
						if (cellmode > 0) color.Color = Color.FromArgb(255, 255, 0, 0);
						else color.Color = Color.FromArgb(255, w1, w1, w2);
					}
					else color.Color = Color.FromArgb(255, 255, 0, 0);
				}
				if (type == 1)
				{
					color.Color = Color.FromArgb(255, 255, 0, 0);
				}
				if (type == 2)
				{
					color.Color = Color.FromArgb(255, 0, 0, 255);
				}
				if (type == 3)
				{
					color.Color = Color.FromArgb(255, 0, 255, 0);
				}
			}
			//if (z > 10000000 || z < -10000000) cellmode = 10;
			//else if (cellmode > 0) cellmode -= 1;
			//if (z > 10000000 || z < -10000000) z = 0;
			gr.FillRectangle(color.Brush, x, y, SizeCell, SizeCell);
		}
		
		public void Move(bool mode)
		{
			if (type != 1)
			{
				//z += Dz;
				z += speedZ;
			}
			Draw(mode);
		}
	}
}
