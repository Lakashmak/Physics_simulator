/*
 * Создано в SharpDevelop.
 * Пользователь: Лаврентий
 * Дата: 19.04.2020
 * Время: 22:47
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
	/// Description of MainForm2.
	/// </summary>
	public partial class MainForm2 : Form
	{
		Graphics gr;
		Bitmap bitmap;
		Pen fon;
		int ii = 8;
		List<волна> список = new List<волна>();
		public MainForm2()
		{
			InitializeComponent();
			fon = new Pen(Color.FromArgb(255,255,255,255));
			bitmap = new Bitmap(pictureBox1.Width,pictureBox1.Height);
			gr = Graphics.FromImage(bitmap);
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			pictureBox1.Image = bitmap;
			timer1.Start();
			Добавление();
		}
		void Timer1Tick(object sender, EventArgs e)
		{
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			for(int i = 0 ; i < pictureBox1.Height ; i=i+ii)
			{
				for(int j = 0 ; j < pictureBox1.Width ; j=j+ii)
				{
					int n = j/ii + pictureBox1.Width/ii * i/ii;
					int w = n - pictureBox1.Width/ii-1;
					if(w < 0)w+=pictureBox1.Width/ii*pictureBox1.Height/ii;
					int a = n - 1;
					if(a < 0)a+=pictureBox1.Width/ii*pictureBox1.Height/ii;
					int s = n + pictureBox1.Width/ii+1;
					if(s > pictureBox1.Width/ii*pictureBox1.Height/ii-1)s-=pictureBox1.Width/ii*pictureBox1.Height/ii;
					int d = n + 1;
					if(d > pictureBox1.Width/ii*pictureBox1.Height/ii-1)d-=pictureBox1.Width/ii*pictureBox1.Height/ii;
					список[n].скоростьZ += (список[w].z-список[n].z)/10;
					список[n].скоростьZ += (список[a].z-список[n].z)/10;
					список[n].скоростьZ += (список[s].z-список[n].z)/10;
					список[n].скоростьZ += (список[d].z-список[n].z)/10;
					список[n].z += (список[w].z-список[n].z)/100;
					список[n].z += (список[a].z-список[n].z)/100;
					список[n].z += (список[s].z-список[n].z)/100;
					список[n].z += (список[d].z-список[n].z)/100;
				}
			}
			foreach(волна ч1 in список)
			{
				ч1.Движ();
			}
			pictureBox1.Image = bitmap;
			
		}
		
		void Добавление()
		{
			for(int i = 0 ; i < pictureBox1.Height ; i=i+ii)
			{
				for(int j = 0 ; j < pictureBox1.Width ; j=j+ii)
				{
					список.Add(new волна(gr,j,i));
				}
			}
		}
		void PictureBox1MouseClick(object sender, MouseEventArgs e)
		{
			if(e.Button == System.Windows.Forms.MouseButtons.Left)
			{
				int n = Convert.ToInt32(Convert.ToDouble(e.X)/ii-1+e.Y/ii) + pictureBox1.Width/ii * Convert.ToInt32(Convert.ToDouble(e.Y)/ii);
				список[n].z=2550;
			}
		}
	}
}
