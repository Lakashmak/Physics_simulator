using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace симулятор_физики
{
	public partial class MainForm2 : Form
	{
		Graphics gr;
		Bitmap bitmap;
		Pen fon;
		int SizeCell = 8;
		bool pause = false;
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
			timer2.Start();
			Add();
		}
		void Timer1Tick(object sender, EventArgs e)
		{
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			for(int i = 0 ; i < pictureBox1.Height ; i=i+SizeCell)
			{
				for(int j = 0 ; j < pictureBox1.Width ; j=j+SizeCell)
				{
					int n = j/SizeCell + pictureBox1.Width/SizeCell * i/SizeCell;
					int w = n - pictureBox1.Width/SizeCell-1;
					if(w < 0)w+=pictureBox1.Width/SizeCell*pictureBox1.Height/SizeCell;
					int a = n - 1;
					if(a < 0)a+=pictureBox1.Width/SizeCell*pictureBox1.Height/SizeCell;
					int s = n + pictureBox1.Width/SizeCell+1;
					if(s > pictureBox1.Width/SizeCell*pictureBox1.Height/SizeCell-1)s-=pictureBox1.Width/SizeCell*pictureBox1.Height/SizeCell;
					int d = n + 1;
					if(d > pictureBox1.Width/SizeCell*pictureBox1.Height/SizeCell-1)d-=pictureBox1.Width/SizeCell*pictureBox1.Height/SizeCell;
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
		
		void Add()
		{
			int n = 0;
			for(int i = 0 ; i <= pictureBox1.Height ; i=i+SizeCell)
			{
				for(int j = 0 ; j <= pictureBox1.Width ; j=j+SizeCell)
				{
					список.Add(new волна(gr,j,i,SizeCell));
					n++;
				}
			}
			label1.Text ="Колличество Клеток: "+n;
		}
		void PictureBox1MouseClick(object sender, MouseEventArgs e)
		{
			if(e.Button == System.Windows.Forms.MouseButtons.Left)
			{
				int n = Convert.ToInt32(Convert.ToDouble(e.X)/SizeCell-1+e.Y/SizeCell) + pictureBox1.Width/SizeCell * Convert.ToInt32(Convert.ToDouble(e.Y)/SizeCell);
				список[n].z=2550 * Convert.ToDouble(textBox2.Text);
				список[n].скоростьZ=2550 * Convert.ToDouble(textBox3.Text);
			}
		}
		void Button1Click(object sender, EventArgs e)
		{
			SizeCell = Convert.ToInt32(textBox1.Text);
			список.Clear();
			Add();
		}
		void Button2Click(object sender, EventArgs e)
		{
			pause = !pause;
			if(pause)
			{
				timer1.Stop();
				button2.Text = "запустить";
			}
			else 
			{
				timer1.Start();
				button2.Text = "пауза";
			}
		}
		void Timer2Tick(object sender, EventArgs e)
		{
			foreach(волна ч1 in список)
			{
				ч1.Draw();
			}
			pictureBox1.Image = bitmap;
		}
	}
}
