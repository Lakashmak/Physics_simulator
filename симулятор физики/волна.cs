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
		public Pen цвет;
		public float x;
		public float y;
		public double z;
		public double скоростьZ;
		public волна(Graphics gr, float x, float y)
		{
			this.gr=gr;
			this.x=x;
			this.y=y;
			цвет = new Pen(Color.White);
		}
		public void Draw()
		{
			gr.FillRectangle(цвет.Brush,x,y,10,10);
		}
		
		public void Движ()
		{
			z+=скоростьZ;
			int r =Convert.ToInt32(z+255);
			if(r<0)r=0;
			if(r>255)r=255;
			int g =Convert.ToInt32(-z+255);
			if(g<0)g=0;
			if(g>255)g=255;
			int b =Convert.ToInt32(-z+255);
			if(b<0)b=0;
			if(b>255)b=255;
			цвет.Color=Color.FromArgb(255,r,g,b);
			if(z>10000000||z<-10000000)z=0;
			Draw();
		}
	}
}
