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
		int SizeCell = 10;
		bool pause = false;
		bool сетка = false;
		List<волна> список = new List<волна>();
		public MainForm2()
		{
			InitializeComponent();
			InitializeComponent2();
			fon = new Pen(Color.FromArgb(255,0,0,0));
			bitmap = new Bitmap(pictureBox1.Width,pictureBox1.Height);
			gr = Graphics.FromImage(bitmap);
			gr.Clear(fon.Color);
			pictureBox1.Image = bitmap;
			Add();
			timer1.Start();
			timer2.Start();
		}
		void Timer1Tick(object sender, EventArgs e)
		{
			for(int i = 0 ; i < pictureBox1.Height ; i += SizeCell)
			{
				for(int j = 0 ; j < pictureBox1.Width ; j += SizeCell)
				{
					int n = j/SizeCell + (pictureBox1.Width + (SizeCell-1)/2)/SizeCell * i/SizeCell;
					int w = n - pictureBox1.Width/SizeCell;
					if(w < 0)w+=(pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell);
					int a = n - 1;
					if(a < 0)a+=(pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell);
					if((список[a].x - список[n].x) > 2*SizeCell)
					{
						a+=pictureBox1.Width/SizeCell;
						if(a > (pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell))a-=(pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell);
					}
					int s = n + pictureBox1.Width/SizeCell;
					if(s > (pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell)-1)s-=(pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell);
					int d = n + 1;
					if(d > (pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell)-1)d-=(pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell);
					if((список[n].x - список[d].x) > 2*SizeCell)
					{
						d-=pictureBox1.Width/SizeCell;
						if(d < 0)d+=(pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell);
					}
					список[n].скоростьZ += (список[w].z-список[n].z)/10;
					список[n].скоростьZ += (список[a].z-список[n].z)/10;
					список[n].скоростьZ += (список[s].z-список[n].z)/10;
					список[n].скоростьZ += (список[d].z-список[n].z)/10;
					список[n].Dz = (список[w].z-список[n].z)/100;
					список[n].Dz += (список[a].z-список[n].z)/100;
					список[n].Dz += (список[s].z-список[n].z)/100;
					список[n].Dz += (список[d].z-список[n].z)/100;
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
			Сдвиг();
			int n = 0;
			for(int i = 0 ; i < pictureBox1.Height ; i += SizeCell)
			{
				for(int j = 0 ; j < pictureBox1.Width ; j += SizeCell)
				{
					список.Add(new волна(gr,j,i,SizeCell));
					n++;
				}
			}
			label1.Text ="Колличество Клеток: "+n;
			foreach(волна ч1 in список)
			{
				if(сетка)ч1.SizeCell = SizeCell - 1;
				else ч1.SizeCell = SizeCell;
			}
		}
		void PictureBox1MouseClick(object sender, MouseEventArgs e)
		{
			if(e.Button == System.Windows.Forms.MouseButtons.Left)
			{
				int n = Convert.ToInt32(Convert.ToDouble(e.X-e.X%SizeCell)/SizeCell) + pictureBox1.Width/SizeCell * Convert.ToInt32(Convert.ToDouble(e.Y-e.Y%SizeCell)/SizeCell);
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
		void Button3Click(object sender, EventArgs e)
		{
			сетка = !сетка;
			foreach(волна ч1 in список)
			{
				if(сетка)ч1.SizeCell = SizeCell - 1;
				else ч1.SizeCell = SizeCell;
			}
			gr.Clear(fon.Color);
		}
	}
}
