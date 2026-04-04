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
		Pen background;
		int SizeCell = 10;
		bool pause = false; //пауза
		bool grid = false; //отображение сетки
		bool mode = true; //режим отображения
		bool clickMode = false; //режим нажатия
		List<волна> list = new List<волна>();

		public MainForm2()
		{
			InitializeComponent();
			InitializeComponent2();
			background = new Pen(Color.FromArgb(255,0,0,0));
			bitmap = new Bitmap(pictureBox1.Width,pictureBox1.Height);
			gr = Graphics.FromImage(bitmap);
			gr.Clear(background.Color);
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
					if((list[a].x - list[n].x) > 2*SizeCell)
					{
						a+=pictureBox1.Width/SizeCell;
						if(a > (pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell))a-=(pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell);
					}
					int s = n + pictureBox1.Width/SizeCell;
					if(s > (pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell)-1)s-=(pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell);
					int d = n + 1;
					if(d > (pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell)-1)d-=(pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell);
					if((list[n].x - list[d].x) > 2*SizeCell)
					{
						d-=pictureBox1.Width/SizeCell;
						if(d < 0)d+=(pictureBox1.Width/SizeCell)*(pictureBox1.Height/SizeCell);
					}
					int k = 4;
					if (list[w].k >= 0.25 && list[n].k >= 0.25) list[n].speedZ += (list[w].z - list[n].z) / (list[w].k + list[n].k) / k;
					if (list[a].k >= 0.25 && list[n].k >= 0.25) list[n].speedZ += (list[a].z - list[n].z) / (list[a].k + list[n].k) / k;
					if (list[s].k >= 0.25 && list[n].k >= 0.25) list[n].speedZ += (list[s].z - list[n].z) / (list[s].k + list[n].k) / k;
					if (list[d].k >= 0.25 && list[n].k >= 0.25) list[n].speedZ += (list[d].z - list[n].z) / (list[d].k + list[n].k) / k;
					list[n].Dz = (list[w].z-list[n].z)/100;
					list[n].Dz += (list[a].z-list[n].z)/100;
					list[n].Dz += (list[s].z-list[n].z)/100;
					list[n].Dz += (list[d].z-list[n].z)/100;
				}
			}
			foreach(волна w in list) w.Move(mode);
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
					list.Add(new волна(gr,j,i,SizeCell));
					n++;
				}
			}
			label1.Text ="Колличество Клеток: "+n;
			foreach(волна w in list)
			{
				if(grid) w.SizeCell = SizeCell - 1;
				else w.SizeCell = SizeCell;
			}
		}

		void PictureBox1MouseClick(object sender, MouseEventArgs e)
		{
			if(e.Button == System.Windows.Forms.MouseButtons.Left)
			{
				int n = Convert.ToInt32(Convert.ToDouble(e.X - e.X % SizeCell) / SizeCell) + pictureBox1.Width / SizeCell * Convert.ToInt32(Convert.ToDouble(e.Y - e.Y % SizeCell) / SizeCell);
				if (!clickMode)
				{
					list[n].z = 2550 * Convert.ToDouble(textBox2.Text);
					list[n].speedZ = 2550 * Convert.ToDouble(textBox3.Text);
					list[n].k = Convert.ToDouble(textBox4.Text);
				}
				else
				{
					list[n].z += 2550 * Convert.ToDouble(textBox2.Text);
					list[n].speedZ += 2550 * Convert.ToDouble(textBox3.Text);
					if (Convert.ToDouble(textBox4.Text) >= 0) list[n].k += Convert.ToDouble(textBox4.Text);
				}
			}
		}
		private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
		{
			if (e.Button == System.Windows.Forms.MouseButtons.Left)
			{
				int n = Convert.ToInt32(Convert.ToDouble(e.X - e.X % SizeCell) / SizeCell) + pictureBox1.Width / SizeCell * Convert.ToInt32(Convert.ToDouble(e.Y - e.Y % SizeCell) / SizeCell);
				if (!clickMode)
				{
					list[n].z = 2550 * Convert.ToDouble(textBox2.Text);
					list[n].speedZ = 2550 * Convert.ToDouble(textBox3.Text);
					list[n].k = Convert.ToDouble(textBox4.Text);
				}
				else
				{
					list[n].z += 2550 * Convert.ToDouble(textBox2.Text);
					list[n].speedZ += 2550 * Convert.ToDouble(textBox3.Text);
					if (Convert.ToDouble(textBox4.Text) >= 0) list[n].k += Convert.ToDouble(textBox4.Text);
				}
			}
		}

		void Button1Click(object sender, EventArgs e)
		{
			SizeCell = Convert.ToInt32(textBox1.Text);
			list.Clear();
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
			foreach(волна w in list) w.Draw(mode);
			pictureBox1.Image = bitmap;
		}
		void Button3Click(object sender, EventArgs e)
		{
			grid = !grid;
			foreach(волна w in list)
			{
				if(grid) w.SizeCell = SizeCell - 1;
				else w.SizeCell = SizeCell;
			}
			gr.Clear(background.Color);
		}

        private void button4_Click(object sender, EventArgs e)
        {
			mode = !mode;
			if (mode) background.Color = Color.FromArgb(255, 0, 0, 0);
			else background.Color = Color.FromArgb(255, 127, 127, 127);
			foreach (волна w in list)
			{
				if (grid) w.SizeCell = SizeCell - 1;
				else w.SizeCell = SizeCell;
			}
			gr.Clear(background.Color);
		}

        private void button5_Click(object sender, EventArgs e)
        {
			clickMode = !clickMode;
			if (clickMode) button5.Text = "добавить";
			else button5.Text = "присвоить";
		}

        private void button6_Click(object sender, EventArgs e)
        {
			foreach (волна w in list) w.speedZ *= -1;
		}
    }
}
