/*
 * Создано в SharpDevelop.
 * Пользователь: Лаврентий
 * Дата: 20.04.2020
 * Время: 16:01
 * 
 * Для изменения этого шаблона используйте меню "Инструменты | Параметры | Кодирование | Стандартные заголовки".
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace симулятор_физики
{
	/// <summary>
	/// Description of волна.
	/// </summary>
	public class волна
	{
		public Graphics gr;
		public Pen color;
		public float x;
		public float y;
		public double z;
		public double speedZ;
		public double Dz;
		public int SizeCell;
		int cellmode;
		public волна(Graphics gr, float x, float y, int SizeCell)
		{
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
				int r1 = Convert.ToInt32(z + 127); if (r1 < 0) r1 = 0; if (r1 > 255) r1 = 255;
				int g1 = Convert.ToInt32(-z + 127); if (g1 < 0) g1 = 0; if (g1 > 255) g1 = 255;
				int b1 = Convert.ToInt32(-z + 127); if (b1 < 0) b1 = 0; if (b1 > 255) b1 = 255;
				int r2 = Convert.ToInt32(speedZ / 2 + 127); if (r2 < 0) r2 = 0; if (r2 > 255) r2 = 255;
				int g2 = Convert.ToInt32(speedZ + 127); if (g2 < 0) g2 = 0; if (g2 > 255) g2 = 255;
				int b2 = Convert.ToInt32(-speedZ + 127); if (b2 < 0) b2 = 0; if (b2 > 255) b2 = 255;
				color.Color = Color.FromArgb(255, (5 * r1 + 1 * r2) / 6, (1 * g1 + 1 * g2) / 2, (1 * b1 + 5 * b2) / 6);
			}
            else
            {
				int w = Convert.ToInt32(Math.Pow((z/11*8 * z/11*8 + speedZ*2 * speedZ*2),0.5)); if (w < 0) w = 0; if (w > 255) w = 255;
				if (cellmode > 0) color.Color = Color.FromArgb(255, 255, 0, 0);
				else color.Color = Color.FromArgb(255, w, w, w);
			}
			if (z > 10000000 || z < -10000000) cellmode = 10;
			else if (cellmode > 0) cellmode -= 1;
			if (z > 10000000 || z < -10000000) z = 0;
			gr.FillRectangle(color.Brush, x, y, SizeCell, SizeCell);
		}
		
		public void Move(bool mode)
		{
			z += Dz;
			z += speedZ;
			Draw(mode);
		}
	}
}
