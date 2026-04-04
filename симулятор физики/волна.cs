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
		public double Dz;
		public int SizeCell;
		public волна(Graphics gr, float x, float y, int SizeCell)
		{
			this.gr=gr;
			this.x=x;
			this.y=y;
			this.SizeCell=SizeCell;
			цвет = new Pen(Color.White);
		}
		public void Draw()
		{
			int r1 =Convert.ToInt32(z+127);
			if(r1<0)r1=0;
			if(r1>255)r1=255;
			int g1 =Convert.ToInt32(-z+127);
			if(g1<0)g1=0;
			if(g1>255)g1=255;
			int b1 =Convert.ToInt32(-z+127);
			if(b1<0)b1=0;
			if(b1>255)b1=255;
			int r2 =Convert.ToInt32(скоростьZ/2+127);
			if(r2<0)r2=0;
			if(r2>255)r2=255;
			int g2 =Convert.ToInt32(скоростьZ+127);
			if(g2<0)g2=0;
			if(g2>255)g2=255;
			int b2 =Convert.ToInt32(-скоростьZ+127);
			if(b2<0)b2=0;
			if(b2>255)b2=255;
			цвет.Color=Color.FromArgb(255,(5*r1+1*r2)/6,(1*g1+1*g2)/2,(1*b1+5*b2)/6);
			if(z>10000000||z<-10000000)z=0;
			gr.FillRectangle(цвет.Brush,x,y,SizeCell,SizeCell);
		}
		
		public void Движ()
		{
			z += Dz;
			z += скоростьZ;
			Draw();
		}
	}
}
