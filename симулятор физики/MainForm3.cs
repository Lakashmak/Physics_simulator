using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace симулятор_физики
{
	public partial class MainForm3 : Form
	{
		Graphics gr;
		Graphics gr2;
		Bitmap bitmap;
		Bitmap bitmap2;
		//List<Particle> particles = new List<Particle>();       //массив частиц
		List<Particle> particles = new List<Particle>(); //массив частиц
		List<Particle> padd = new List<Particle>();      //массив добавляемых частиц
		List<Particle> clusters = new List<Particle>();  //массив выделений скоплений
		//List<Particle> imaginaryM = new List<Particle>(); //массив минимых частиц гравитационного поля
		//List<Particle> imaginaryC = new List<Particle>(); //массив минимых частиц электромагнитного поля
		double maxSpeed = 10;                           //максимальная скорось частиц
		double acceleration = 1;                        //ускорение по направлению движения
		double timeAccel = 1;                           //ускорение течения времяни
		int minParticles = 0;                           //минимум частиц
		int directionTime1 = 1;                         //направление времени в текущем кадре
		int directionTime2 = 1;                         //направление времени в предидущем кадре
		double frame = 0;                               //номер кадра
		int frameRewind = 0;                            //кадр на который нужно перемотать
		bool fixedness = false;                         //режим спавна "закреплённые"
		bool mergerPossibility = true;                  //объединяемость частиц
		bool relеase = false;                           //выделяемость
		bool throughputCharge = false;                  //обмен зарядом между Particleми
		bool randomness = false;                        //режим спавна "рандомные"
		bool springiness = false;                       //режим спавна "урпугая"
		bool speedLight = false;                        //режим спавна "световая"
		bool pause = false;                             //пауза
		//bool edges = false;                             //режим краёв
		//bool fields = false;                            //отоброжение полей
		bool rewind = false;                            //перемотка
		bool repulsion = true;                          //отталкивание
		bool gravity = true;                            //гравитация
		bool electromagnetism = true;                   //электромагнетизм
		bool cooling = true;							//остывание
		int mode = 0;                                   //режим нажатия
		int a = 0;
		Random rnd = new Random();
		Pen fon;

		//добавление глобальных переменных
		//Random rnd;    //рандом
		//Graphics gr;   //инструменты для рисования
		Pen pen;       //инструменты для рисования
		//Bitmap bitmap; //инструменты для рисования
		
		int	   Lx, Ly, //кординаты нажития на экран
			   eX, eY; //предидущие кординаты курсора
		double dx, dy; //изменение кординат нажития на экран
		double x, y,        //положения камеры
			   k,           //масштаб
			   sk,          //предел мастаба (нужно для плавного масштабирования)
			   sx, sy,      //пределы положения камеры (нужно для отображения данных)
			   r,           //радиус курсора
			   dv;          //коэфициент изменения скорости добавляемой частицы
		double mul = 1;     //коэффициент силы притяжения
		double exp = -2;    //степень зависимости от расстояния
		//bool pause = false;            //наличие паузы
		bool Button2ClicEvent = false; //нажатие на кнопку паузы (нужно что-бы не возникало ошибок)
		bool menu = false;             //открытость настроек
		bool trackingMode = false;     //режим отслеживания скоплений
		bool addMode = false;          //режим добавления
		int ColorMode = 0;			   //цветовой режим
		bool RndColorMode = false;     //разность цветов частиц добавляемого скопления
		bool VilocityMode = true;      //скоростной режим спавна
		bool trackingVisible = true;   //отображение выделений
		Point button03Loc;	//кординаты кнопки "удалить"

		//запуск программы
		public MainForm3()
		{
			InitializeComponent();
			fon = new Pen(Color.FromArgb(2, 0, 0, 0));
			bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
			bitmap2 = new Bitmap(pictureBox1.Width, pictureBox1.Height);
			gr = Graphics.FromImage(bitmap);
			gr2 = Graphics.FromImage(bitmap2);
			gr2.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			gr.DrawImage(bitmap2, 0, 0);
			pictureBox1.Image = bitmap;
			timer2.Start();
			DefIns();

			this.MouseWheel += new MouseEventHandler(this.Form1_MouseWhel); //событие вращения колёсика мыши
			button03Loc = new Point(this.Width - button03.Left - button03.Width, button03.Top);  //кординаты кнопки "удалить"
			x = 0;  //выставление начальных значений
			y = 0;  //выставление начальных значений
			k = 1;  //выставление начальных значений
			sk = 1; //выставление начальных значений
			r = 15; //выставление начальных значений
			dv = 1; //выставление начальных значений
			rnd = new Random();                                         //создание экземпляров
			bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height); //создание экземпляров
			pen = new Pen(Color.FromArgb(127, 0, 255));                 //создание экземпляров
			gr = Graphics.FromImage(bitmap);                            //создание экземпляров
			gr.Clear(Color.White);      //заливка фона
			pictureBox1.Image = bitmap; //заливка фона
			timer1.Start(); //запуск таймеров
			timer2.Start(); //запуск таймеров
			label01.Parent = pictureBox1;          //добавление прозрачности надписям
			label01.BackColor = Color.Transparent; //добавление прозрачности надписям
			label02.Parent = pictureBox1;          //добавление прозрачности надписям
			label02.BackColor = Color.Transparent; //добавление прозрачности надписям
			label03.Parent = pictureBox1;          //добавление прозрачности надписям
			label03.BackColor = Color.Transparent; //добавление прозрачности надписям
		} //MainForm()

//управление -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		void MainFormLoad(object sender, EventArgs e)
		{
			button03Loc = new Point(this.Width - button03.Left - button03.Width, button03.Top);
			Controls.Remove(this.button03); //удаление кнопки "удалить"
		} //MainFormLoad()

		//события
		void MainFormSizeChanged(object sender, EventArgs e) //изменение размера окна
		{
			pictureBox1.Width = this.Width - 508;
			if (pictureBox1.Width > 0 && pictureBox1.Height > 0)
			{
				bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
				gr = Graphics.FromImage(bitmap);
			}
		} //MainFormSizeChanged() изменение размера окна

		void Form1_MouseWhel(object sender, MouseEventArgs e) //вращение колёсика мыши
		{
			bool GroupBox_MouseWhel = false;
			try { foreach (GroupBox obj in Controls) if (sender.Equals(obj))
			{
				GroupBox_MouseWhel = true;
				int maxTop = obj.Controls[0].Top, minTop = obj.Controls[0].Top;
				for (int i = 0; i < obj.Controls.Count; i++)
				{
					if (obj.Controls[i].Top + obj.Controls[i].Height > maxTop) maxTop = obj.Controls[i].Top + obj.Controls[i].Height;
					if (obj.Controls[i].Top < minTop) minTop = obj.Controls[i].Top;
				}
				for (int i = 0; i < obj.Controls.Count; i++)
				{
					if (e.Delta > 0) { if ((minTop <= 10 && !obj.Equals(groupBox4)) || (minTop <= 20 && obj.Equals(groupBox4))) obj.Controls[i].Top += 10; }
					else if (maxTop >= obj.Height) obj.Controls[i].Top -= 10;
				}
			}} catch { }
			int Delta = e.Delta;
			if (GroupBox_MouseWhel) Delta = -Delta;

			if (label02.Visible && e.Location.X > label02.Location.X && e.Location.X < label02.Location.X + label02.Width && e.Location.Y > label02.Location.Y && e.Location.Y < label02.Location.Y + label02.Height)
			{ //изменение скорости времени
				if (Delta > 0)
				{
					mul *= 1.35;
					foreach (Particle p in particles) { p.vX *= Math.Sqrt(1.35); p.vY *= Math.Sqrt(1.35); }
				}
				else
				{
					mul /= 1.35;
					foreach (Particle p in particles) { p.vX /= Math.Sqrt(1.35); p.vY /= Math.Sqrt(1.35); }
				}
			}
			else if (padd.Count != 0) //изменение скорости изменения скорости добавляемой частицы или скопления
			{
				if (Delta > 0) dv *= 1.35;
				else if (dv > 0.0001) dv /= 1.35;
				Draw();
			}
			else if (menu && addMode) //изменение размера курсора
			{
				if (Delta > 0) r *= 1.35;
				else if (r > 0.0001) r /= 1.35;
				Draw();
			}
			else //изменение мастаба
			{
				if (Delta < 0) sk *= 1.35;
				else if (sk > 0.0001) sk /= 1.35;
				Draw();
			}
		} //Form1_MouseWhel() вращение колёсика мыши

		//нажатие кнопки мыши
		void label1_MouseDown(object sender, MouseEventArgs e) { PictureBox1MouseDown(sender, e); }
		void PictureBox1MouseDown(object sender, MouseEventArgs e)
		{
			if (!textBox01.Visible)
			{
				if (e.Button == System.Windows.Forms.MouseButtons.Left)
				{
					Lx = e.Location.X;
					Ly = e.Location.Y;
					dx = e.Location.X;
					dy = e.Location.Y;
					eX = e.Location.X;
					eY = e.Location.Y;
					pen.Color = Color.FromArgb(rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256));
					if (mode == 0) padd.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, Convert.ToDouble(textBox15.Text), Convert.ToDouble(textBox1.Text), Convert.ToDouble(textBox2.Text), Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
					if (addMode)
					{
						for (int i = Convert.ToInt32(textBox02.Text); i > 1 && mode == 0; i--)
						{
							if (RndColorMode) pen.Color = Color.FromArgb(rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256));
							double lx = (Lx - pictureBox1.Width / 2) * k + x;
							double ly = (Ly - pictureBox1.Height / 2) * k + y;
							double px = rnd.Next(1000 * Convert.ToInt32((lx - r)), 1000 * Convert.ToInt32((lx + r)) + 1) / 1000;
							double py = rnd.Next(1000 * Convert.ToInt32((ly - r)), 1000 * Convert.ToInt32((ly + r)) + 1) / 1000;
							double R = Math.Pow((lx - px) * (lx - px) + (ly - py) * (ly - py), 0.5);
							int j = 0;
							while (R >= r && j < 1000)
							{
								px = rnd.Next(1000 * Convert.ToInt32(lx - r), 1000 * Convert.ToInt32(lx + r) + 1) / 1000;
								py = rnd.Next(1000 * Convert.ToInt32(ly - r), 1000 * Convert.ToInt32(ly + r) + 1) / 1000;
								R = Math.Pow((lx - px) * (lx - px) + (ly - py) * (ly - py), 0.5);
								j++;
							}
							padd.Add(new Particle(px, py, 0, 0, 10, 10, Convert.ToDouble(textBox15.Text), Convert.ToDouble(textBox1.Text), Convert.ToDouble(textBox2.Text), Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
						}
					}
				}
				if (e.Button == System.Windows.Forms.MouseButtons.Right)
				{
					Lx = e.Location.X;
					Ly = e.Location.Y;
					bool a = true;
					foreach (Particle q in padd) a = false;
					if (a) foreach (Particle p in particles) p.tracking = false;
					if (a) clusters.Clear();
					padd.Clear();
					//button03Loc = new Point(this.Width - button03.Left - button03.Width, button03.Top);
					Controls.Remove(this.button03);
				}
			}
		} //MouseDown() нажатие кнопки мыши

		//отпускание кнопки мыши
		void label1_MouseUp(object sender, MouseEventArgs e) { PictureBox1MouseClick(sender, e); }
		//void pictureBox1_MouseUp(object sender, MouseEventArgs e) { PictureBox1MouseClick(sender, e); }
		void PictureBox1MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == System.Windows.Forms.MouseButtons.Left)// || e.Button == System.Windows.Forms.MouseButtons.Right || e.Button == System.Windows.Forms.MouseButtons.Middle)
			{
				//if (mode == 0) Add(e.Location);
				if (mode == 1) Del(e.Location);
				if (mode == 2) Per(e.Location);
				if (!textBox01.Visible && mode == 0) Add2(e.Location);
			}
			if (e.Button == System.Windows.Forms.MouseButtons.Middle && !textBox01.Visible)
			{
				bool i = true;
				//if (e.Button == System.Windows.Forms.MouseButtons.Left && mode == 0) Add2(e.Location);
				if (!trackingMode && !addMode) foreach (Particle p in particles)
				{
					double xx = (Convert.ToDouble(e.Location.X - pictureBox1.Width / 2) * k + x),
					yy = (Convert.ToDouble(e.Location.Y - pictureBox1.Height / 2) * k + y);
					double R = Math.Sqrt((p.x - xx) * (p.x - xx) + (p.y - yy) * (p.y - yy));
					double sl = (p.width + p.height) / 2;
					if (R <= sl + 3 * k)
					{
						p.tracking = !p.tracking;
						if (i)
						{
							button03.Left = this.Width - button03Loc.X - button03.Width;
							button03.Top = button03Loc.Y;
							Controls.Add(this.button03);
							Controls.SetChildIndex(button03, 0);
						}
						i = false;
					}
				}
				if (!trackingMode && addMode) foreach (Particle p in particles)
				{
					double xx = (Convert.ToDouble(e.Location.X - pictureBox1.Width / 2) * k + x),
					yy = (Convert.ToDouble(e.Location.Y - pictureBox1.Height / 2) * k + y);
					double R = Math.Sqrt((p.x - xx) * (p.x - xx) + (p.y - yy) * (p.y - yy));
					if (R < r)
					{
						p.tracking = !p.tracking;
						if (i)
						{
							button03.Left = this.Width - button03Loc.X - button03.Width;
							button03.Top = button03Loc.Y;
							Controls.Add(this.button03);
							Controls.SetChildIndex(button03, 0);
						}
						i = false;
					}
				}
				if (trackingMode)
				{
					double xx = (Convert.ToDouble(e.Location.X - pictureBox1.Width / 2) * k + x),
					yy = (Convert.ToDouble(e.Location.Y - pictureBox1.Height / 2) * k + y);
					double vX = 0, vY = 0;
					double ax = 0, ay = 0, b = 0;
					foreach (Particle p2 in particles)
					{
						double R = Math.Sqrt((xx - p2.x) * (xx - p2.x) + (yy - p2.y) * (yy - p2.y));
						if (R != 0)
						{
							ax += (p2.vX * p2.mass) / R / R;
							ay += (p2.vY * p2.mass) / R / R;
							b += 1 / R / R;
						}
					}
					if (b != 0) vX = ax / b / Math.Sqrt(mul);
					if (b != 0) vY = ay / b / Math.Sqrt(mul);
					pen.Color = Color.FromArgb(rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256));
					Particle cluster = new Particle(xx, yy, vX, vY, 30, 30, 0, 1, 0, Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen);
					//((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, Ro, Мо, Зо, Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
					clusters.Add(cluster);

				}
			}
			if (textBox01.Visible)
			{
				foreach (Particle p in particles) { p.vX *= Convert.ToDouble(textBox01.Text) / Math.Pow(mul, 0.5); p.vY *= Convert.ToDouble(textBox01.Text) / Math.Pow(mul, 0.5); }
				mul = Convert.ToDouble(textBox01.Text) * Convert.ToDouble(textBox01.Text);
				textBox01.Visible = false;
			}
		} //MouseUp() отпускание кнопки мыши

		//движение мыши
		void label1_MouseMove(object sender, MouseEventArgs e) { PictureBox1MouseMove(sender, e); }
		void PictureBox1MouseMove(object sender, MouseEventArgs e) // перетаскивание
		{
			//if (mode == 2) if (e.Button == System.Windows.Forms.MouseButtons.Left) Per(e.Location);

			//label1.Text = "" + e.Location;
			if (!textBox01.Visible)
			{
				if (padd.Count != 0 && VilocityMode)
				{
					dx += (e.Location.X - eX) * dv;
					dy += (e.Location.Y - eY) * dv;
					eX = e.Location.X;
					eY = e.Location.Y;
				}
				else if ((VilocityMode && mode != 2) || e.Button != System.Windows.Forms.MouseButtons.Left)
				{
					dx = e.Location.X;
					dy = e.Location.Y;
				}
				else
				{
					dx = e.Location.X;
					dy = e.Location.Y;
					if (mode == 2) Per(e.Location);
					Lx = e.Location.X;
					Ly = e.Location.Y;
					foreach (Particle p in padd)
					{
						p.x = (Lx - pictureBox1.Width / 2) * k + x;
						p.y = (Ly - pictureBox1.Height / 2) * k + y;
					}
				}
				if (e.Button == System.Windows.Forms.MouseButtons.Right || Convert.ToInt32(e.Button) == 3145728 || Convert.ToInt32(e.Button) == 6291456 || Convert.ToInt32(e.Button) == 7340032)
				{
					x += (Lx - dx) * k;
					y += (Ly - dy) * k;
					Lx = (int)dx;
					Ly = (int)dy;
				}
			}
		} //MouseMove() движение мыши

		private void GroupBoxMouseMove(object sender, MouseEventArgs e)
        {
			try { foreach (GroupBox obj in Controls) if (sender.Equals(obj))
			{
				if (e.Y > obj.Height - 5) obj.Cursor = Cursors.SizeNS;
				else obj.Cursor = Cursors.Default;
				if (e.Button == System.Windows.Forms.MouseButtons.Left)
				{
					if (dx > 0)
					{
						Lx = MousePosition.X;
						Ly = MousePosition.Y;
						if (0 < Lx - eX - 8 - this.Location.X && Lx - eX - 8 - this.Location.X < this.Width - obj.Width)
									obj.Left = Lx - eX - 8 - this.Location.X;
						if (0 < Ly - eY - 31 - this.Location.Y && Ly - eY - 31 - this.Location.Y < this.Height - obj.Height) 
									obj.Top = Ly - eY - 31 - this.Location.Y;
						if (obj.Left < 0) obj.Left = 0;
						if (obj.Top < 0) obj.Top = 0;
						if (obj.Left > this.Width - obj.Width) obj.Left = this.Width - obj.Width;
						if (obj.Top > this.Height - obj.Height) obj.Top = this.Height - obj.Height;
					}
					else
					{
						int maxTop = obj.Controls[0].Top;
						for (int i = 0; i < obj.Controls.Count; i++)
							if (obj.Controls[i].Top + obj.Controls[i].Height > maxTop) maxTop = obj.Controls[i].Top + obj.Controls[i].Height;
						Lx = MousePosition.X;
						Ly = MousePosition.Y;
						obj.Height = Convert.ToInt32(dy) + Ly - eY - 31 - this.Location.Y - obj.Location.Y;
						if (obj.Height < 20) obj.Height = 20;
						if (obj.Height > maxTop + 20) obj.Height = maxTop + 10;
					}
				}
			}} catch { }
		}

		private void GroupBoxMouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == System.Windows.Forms.MouseButtons.Left)
			{
				Lx = MousePosition.X;
				Ly = MousePosition.Y;
				eX = e.X;
				eY = e.Y;
				try { foreach (GroupBox obj in Controls) if (sender.Equals(obj))
				{
					dx = obj.Height - 5 - e.Y;
					dy = obj.Height;
				}} catch { }
			}
		}

//таймеры -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		void Timer1Tick(object sender, EventArgs e) //таймер с паузой
		{
			if (timeAccel > 1) for (int i = 1; i < Convert.ToInt32(timeAccel); i++) Расчёт(); Расчёт();
			//pictureBox1.Image = bitmap;
			Вычис();
			/*
			for (bool i = true; i;) //расчёт поглащений
			{
				i = false;
				foreach (Particle p1 in particles)
				{
					foreach (Particle p2 in particles)
						if (p1 != p2)
						{
							double R = Math.Sqrt((p1.x - p2.x) * (p1.x - p2.x) + (p1.y - p2.y) * (p1.y - p2.y));
							double V = Math.Sqrt((p1.vX - p2.vX) * (p1.vX - p2.vX) + (p1.vY - p2.vY) * (p1.vY - p2.vY));
							if (R < 0.01 && V < 0.1)
							{
								p1.x = (p1.x + p2.x) / 2;
								p1.y = (p1.y + p2.y) / 2;
								p1.vX = (p1.vX * p1.mass + p2.vX * p2.mass) / (p1.mass + p2.mass);
								p1.vX = (p1.vY * p1.mass + p2.vY * p2.mass) / (p1.mass + p2.mass);
								p1.color.Color = Color.FromArgb(Convert.ToInt32((p1.color.Color.R * p1.mass + p2.color.Color.R * p2.mass) / (p1.mass + p2.mass)),
																Convert.ToInt32((p1.color.Color.G * p1.mass + p2.color.Color.G * p2.mass) / (p1.mass + p2.mass)),
																Convert.ToInt32((p1.color.Color.B * p1.mass + p2.color.Color.B * p2.mass) / (p1.mass + p2.mass)));
								p1.tracking = p1.tracking || p2.tracking;
								p1.width = Math.Sqrt(p1.width * p1.width + p2.width * p2.width);
								p1.height = Math.Sqrt(p1.height * p1.height + p2.height * p2.height);
								p1.mass += p2.mass;
								i = true;
								particles.Remove(p2);
								break;
							}
						}
					if (i) break;
				}
			} //расчёт поглащений
			foreach (Particle p1 in particles) foreach (Particle p2 in particles) //расчёт взаимодействий
				{
					double R = Math.Sqrt((p1.x - p2.x) * (p1.x - p2.x) + (p1.y - p2.y) * (p1.y - p2.y)); //расстояние
					double sl = (p1.width + p1.height + p2.width + p2.height) / 4;                   //средний размер
					if (R != 0 && p1 != p2)// && R > l) //расчёт гравитации
					{
						double а = mul * p2.mass * (Math.Pow(R, exp)) / (2048 * Math.Pow(R, exp - 2) + 1);
						double ax = а * ((p2.x - p1.x) / R);
						double ay = а * ((p2.y - p1.y) / R);
						p1.vX += ax;
						p1.vY += ay;
					}
					if (R != 0 && p1 != p2)// && R > sl) //расчёт кубического отталкивания
					{
						double а = -16 * mul * p2.mass * Math.Pow(R, exp - 1) / (2048 * Math.Pow(R, exp - 2) + 1);
						double ax = а * ((p2.x - p1.x) / R);
						double ay = а * ((p2.y - p1.y) / R);
						p1.vX += ax;
						p1.vY += ay;
					}
					/* //переключатель кода
					if(p1 != p2 && R < sl)
					{
						double svx = (p1.svX + p2.svX)/2;
						double svy = (p1.svY + p2.svY)/2;
						p1.vX = ((sl - R)*svx + (R) * p1.svX)/sl;
						p1.vY = ((sl - R)*svy + (R) * p1.svY)/sl;
					}
					/*///*
/*					if (R < 2 * sl && p1 != p2 && R < sl && R != 0 && p1.vX != 0 && p2.vX != 0 && p1.vY != 0 && p2.vY != 0) //расчёт остывания
					{
						double svx1 = p1.vX * (2 * R * R + 1 + p2.vX * p2.mass / p1.vX / p1.mass) / (2 * R * R + 2);
						double svx2 = p2.vX * (2 * R * R + 1 + p1.vX * p1.mass / p2.vX / p2.mass) / (2 * R * R + 2);
						double svy1 = p1.vY * (2 * R * R + 1 + p2.vY * p2.mass / p1.vY / p1.mass) / (2 * R * R + 2);
						double svy2 = p2.vY * (2 * R * R + 1 + p1.vY * p1.mass / p2.vY / p2.mass) / (2 * R * R + 2);
						p1.vX += mul * (svx1 - p1.vX) / (2048 * Math.Pow(R, exp - 2) + 1) * 0.01;
						p1.vY += mul * (svy1 - p1.vY) / (2048 * Math.Pow(R, exp - 2) + 1) * 0.01;
						p2.vX += mul * (svx2 - p2.vX) / (2048 * Math.Pow(R, exp - 2) + 1) * 0.01;
						p2.vY += mul * (svy2 - p2.vY) / (2048 * Math.Pow(R, exp - 2) + 1) * 0.01;
					}//*/
/*				} //расчёт взаимодействий
			foreach (Particle p in particles) p.Move(maxSpeed, acceleration); */
		} //Timer1Tick() расчёт движений 

		void Timer2Tick(object sender, EventArgs e) //таймер без паузы
		{
			{
				int i = 0;
				for (int i1 = 0; i1 < 1; i1++)
				{
					//if (fields) gr2.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
					//if (fields) gr.DrawImage(bitmap2, 0, 0);
					//else gr.Clear(Color.FromArgb(fon.Color.R, fon.Color.G, fon.Color.B));
					/*
					foreach (Particle p1 in particles)
					{
						foreach (Particle p2 in imaginaryM) //расчёт прорисовки гравитационного поля
						{
							int x = rnd.Next(0, pictureBox1.Width);
							int y = rnd.Next(0, pictureBox1.Height);
							for (int i3 = 9, x1 = 0, y1 = 0; i3 > 0; i3--)
							{
								double R = Math.Pow(Math.Pow((p1.x - p2.x + x1), 2) + Math.Pow((p1.y - p2.y + y1), 2), 1.0 / 2.0);
								if (R != 0 && gravity)
								{
									double a = (p1.mass) / Math.Pow(R, 2);
									double ax = a * ((p1.x - p2.x + x1) / R);
									double ay = a * ((p1.y - p2.y + y1) / R);
									p2.vX += ax * 10000;
									p2.vY += ay * 10000;
								}
								if (!edges)
								{
									break;
								}
								if (i3 == 9) { x1 = -pictureBox1.Width; y1 = -pictureBox1.Height; }
								if (i3 == 8) { x1 = 0; y1 = -pictureBox1.Height; }
								if (i3 == 7) { x1 = pictureBox1.Width; y1 = -pictureBox1.Height; }
								if (i3 == 6) { x1 = -pictureBox1.Width; y1 = 0; }
								if (i3 == 5) { x1 = pictureBox1.Width; y1 = 0; }
								if (i3 == 4) { x1 = -pictureBox1.Width; y1 = pictureBox1.Height; }
								if (i3 == 3) { x1 = 0; y1 = pictureBox1.Height; }
								if (i3 == 2) { x1 = pictureBox1.Width; y1 = pictureBox1.Height; }
								if (R < 15)
								{
									p2.x = x;
									p2.y = y;
									p2.x1 = x;
									p2.y1 = y;
									p2.vX = 0;
									p2.vY = 0;
								}
							}
						}
						foreach (Particle p2 in imaginaryC) //расчёт прорисовки электрического поля
						{
							int x = rnd.Next(0, pictureBox1.Width);
							int y = rnd.Next(0, pictureBox1.Height);
							for (int i3 = 9, x1 = 0, y1 = 0; i3 > 0; i3--)
							{
								double R = Math.Pow(Math.Pow((p1.x - p2.x + x1), 2) + Math.Pow((p1.y - p2.y + y1), 2), 1.0 / 2.0);
								if (R != 0 && electromagnetism)
								{
									double a = -1 * (p1.charge * p2.charge) / Math.Pow(R, 2) / p2.mass;
									double ax = a * ((p1.x - p2.x + x1) / R);
									double ay = a * ((p1.y - p2.y + y1) / R);
									p2.vX += ax * 5000;
									p2.vY += ay * 5000;
								}
								if (!edges)
								{
									break;
								}
								if (i3 == 9) { x1 = -pictureBox1.Width; y1 = -pictureBox1.Height; }
								if (i3 == 8) { x1 = 0; y1 = -pictureBox1.Height; }
								if (i3 == 7) { x1 = pictureBox1.Width; y1 = -pictureBox1.Height; }
								if (i3 == 6) { x1 = -pictureBox1.Width; y1 = 0; }
								if (i3 == 5) { x1 = pictureBox1.Width; y1 = 0; }
								if (i3 == 4) { x1 = -pictureBox1.Width; y1 = pictureBox1.Height; }
								if (i3 == 3) { x1 = 0; y1 = pictureBox1.Height; }
								if (i3 == 2) { x1 = pictureBox1.Width; y1 = pictureBox1.Height; }
								if (R < 15)
								{
									p2.x = x;
									p2.y = y;
									p2.x1 = x;
									p2.y1 = y;
									p2.vX = 0;
									p2.vY = 0;
								}
							}
						}
					}
					foreach (Particle p1 in imaginaryM) //телепортация гравифонов
					{
						p1.Move(maxSpeed, acceleration);
						if (true)//p1.x < 5 || p1.x > pictureBox1.Width - 5 || p1.y < 5 || p1.y > pictureBox1.Height - 5 || p1.d == 2)
						{
							int x = rnd.Next(0, pictureBox1.Width);
							int y = rnd.Next(0, pictureBox1.Height);
							p1.x = x;
							p1.y = y;
							p1.x1 = x;
							p1.y1 = y;
							p1.vX = 0;
							p1.vY = 0;
						}

					}
					foreach (Particle p1 in imaginaryC) //телепортация фотэлонов
					{
						p1.Move(maxSpeed, acceleration);
						if (true)//p1.x < 5 || p1.x > pictureBox1.Width - 5 || p1.y < 5 || p1.y > pictureBox1.Height - 5 || p1.d == 2)
						{
							int x = rnd.Next(0, pictureBox1.Width);
							int y = rnd.Next(0, pictureBox1.Height);
							p1.x = x;
							p1.y = y;
							p1.x1 = x;
							p1.y1 = y;
							p1.vX = 0;
							p1.vY = 0;
						}

					}//*/
					foreach (Particle p1 in particles) //автодобовление частиц
					{
						i++;
					}
					if (i < minParticles)
					{
						if (randomness) //если рандомные
						{
							int i8 = rnd.Next(0, 10);
							if (i8 == 0) //автообнуление
							{
								double Ro = 0;
								double Мо = 0;
								double Зо = 0;
								foreach (Particle p1 in particles)
								{
									Ro -= p1.repulsion;
									Мо -= p1.mass;
									Зо -= p1.charge;
								}
								int x = rnd.Next(0, pictureBox1.Width);
								int y = rnd.Next(0, pictureBox1.Height);
								particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, Ro, Мо, Зо, Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
								
							}
							if (i8 != 0)
							{
								int x = rnd.Next(0, pictureBox1.Width);
								int y = rnd.Next(0, pictureBox1.Height);
								particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, rnd.Next(-1, 2) * 10, rnd.Next(-1, 2) * 10, rnd.Next(-1, 2) * 10, Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
							}
						}
						if (!randomness) //если определённые
						{
							int x = rnd.Next(0, pictureBox1.Width);
							int y = rnd.Next(0, pictureBox1.Height);
							particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, Convert.ToDouble(textBox15.Text), Convert.ToDouble(textBox1.Text), Convert.ToDouble(textBox2.Text), Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
						}
					}
					foreach (Particle p1 in particles) //прорисовка
					{
						p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode);
					}
					//pictureBox1.Image = bitmap;
					Вычис();
				}
			}

			k = Math.Pow(sk * Math.Pow(k, 9.0), 0.1); //плавное изменение мастаба
			double x2 = x, y2 = y; //дубликаты кординат камеры
			double locX = 0, locY = 0, locVX = 0, locVY = 0, locX2 = 0, locY2 = 0, locVX2 = 0, locVY2 = 0, locM = 0;
			int n = 0;
			foreach (Particle p in particles) if (p.tracking) //расчёт импульса и массы выделеных частиц
			{
				locX += p.x * Math.Abs(p.mass); if (p.mass == 0) locX2 += p.x;
				locY += p.y * Math.Abs(p.mass); if (p.mass == 0) locY2 += p.y;
				locVX += p.vX * Math.Abs(p.mass); if (p.mass == 0) locVX2 += p.vX;
				locVY += p.vY * Math.Abs(p.mass); if (p.mass == 0) locVY2 += p.vY;
				locM += Math.Abs(p.mass);
				n++;
			}
			foreach (Particle c in clusters) //расчёт импульса и массы выделеных скоплений
			{
				locX += c.x * Math.Abs(c.mass); if (c.mass == 0) locX2 += c.x;
				locY += c.y * Math.Abs(c.mass);	if (c.mass == 0) locY2 += c.y;
				locVX += c.vX * Math.Abs(c.mass); if (c.mass == 0) locVX2 += c.vX;
				locVY += c.vY * Math.Abs(c.mass); if (c.mass == 0) locVY2 += c.vY;
				locM += Math.Abs(c.mass);
				n++;
			}
			if (n != 0) //обновление кординат камеры
			{
				if (locM != 0) { locX /= locM; locY /= locM; locVX /= locM; locVY /= locM; }
				else { locX = locX2/n; locY = locY2/n; locVX = locVX2/n; locVY = locVY2/n; }
				double Vec = Math.Pow(Math.Pow(locVX, 2) + Math.Pow(locVY, 2), 1.0 / 2.0);
				double V = 0;
				if (Vec != 0)
				{
					V = (Vec * maxSpeed) / (Vec + maxSpeed);
					locVX = locVX / Vec;
					locVY = locVY / Vec;
				}
				sx = locX; sy = locY;
				if (!pause)
				{
					x = (sx + (x + V * locVX * timeAccel) * 9) / 10;
					y = (sy + (y + V * locVY * timeAccel) * 9) / 10;
				}
				else
				{
					x = (sx + x * 9) / 10;
					y = (sy + y * 9) / 10;
				}
			}
			foreach (Particle p in padd) //обновление положения добавляемых частиц
			{
				p.x += x - x2;
				p.y += y - y2;
			}
			//*
			foreach (Particle c in clusters) foreach (Particle p in particles) //расчёт движения кластеров
				{
					double R = Math.Sqrt((c.x - p.x) * (c.x - p.x) + (c.y - p.y) * (c.y - p.y));
					double sl = (p.width + p.height) / 2;
					//*
					if (c != p && R != 0 && c.vX != 0 && p.vX != 0 && c.vY != 0 && p.vY != 0)
					{
						double svx1 = c.vX * (2 * R * R + 1 + p.vX / c.vX) / (2 * R * R + 2);
						double svy1 = c.vY * (2 * R * R + 1 + p.vY / c.vY) / (2 * R * R + 2);
						c.vX = svx1;
						c.vY = svy1;
						double sx1 = c.x * (2 * R * R + 1 + p.x / c.x) / (2 * R * R + 2);
						double sy1 = c.y * (2 * R * R + 1 + p.y / c.y) / (2 * R * R + 2);
						c.x = sx1;
						c.y = sy1;
					}//*/
					if (c != p && R > sl)
					{
						double а = mul * Math.Pow(R, exp);
						double ax = а * ((p.x - c.x) / R);
						double ay = а * ((p.y - c.y) / R);
						c.vX += ax;
						c.vY += ay;
						//*
						if (R < sl)
						{
							double svx = (c.vX + p.vX) / 2;
							double svy = (c.vY + p.vY) / 2;
							c.vX = ((sl - R / 2) * svx + (R / 2) * c.vX) / sl;
							c.vY = ((sl - R / 2) * svy + (R / 2) * c.vY) / sl;
						}//*/
					}
				}//*/
			for (bool i = true; i;) //объединение выделений кластеров
			{
				i = false;
				foreach (Particle c1 in clusters)
				{
					foreach (Particle c2 in clusters)
					{
						double R = Math.Sqrt((c1.x - c2.x) * (c1.x - c2.x) + (c1.y - c2.y) * (c1.y - c2.y));
						if (R <= 5 && c1 != c2)
						{
							c1.x = (c1.x + c2.x) / 2;
							c1.y = (c1.y + c2.y) / 2;
							c1.vX = (c1.vX * c1.mass + c2.vX * c2.mass) / (c1.mass + c2.mass);
							c1.vX = (c1.vY * c1.mass + c2.vY * c2.mass) / (c1.mass + c2.mass);
							c1.mass += c2.mass;
							clusters.Remove(c2);
							i = true;
							break;
						}
					}
					if (i) break;
				}
			}
			if (!pause) foreach (Particle c in clusters) c.Move(maxSpeed, acceleration, mul);
			Draw();
			Calculation();
			if (Button2ClicEvent) Button2ClickF();
		} //Timer2Tick() расчёт отрисовки

//функции -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		void Расчёт()
		{
			int a1 = a;
			foreach (Particle p1 in particles)
			{
				p1.vX *= directionTime2 * directionTime1;
				p1.vY *= directionTime2 * directionTime1;
			}
			directionTime2 = directionTime1;
			frame += mul * directionTime2;
			foreach (Particle p1 in particles) //расчёт взаимодействий
			{
				foreach (Particle p2 in particles)
				{
					for (int i3 = 9, x = 0, y = 0; i3 > 0; i3--)
					{
						double R = Math.Pow(Math.Pow((p1.x - p2.x + x), 2) + Math.Pow((p1.y - p2.y + y), 2), 1.0 / 2.0);
						if (R != 0)
						{
							if (gravity) //гравитация
							{
								double а = mul * (p1.mass) * Math.Pow(R, exp);
								double ax = а * ((p1.x - p2.x + x) / R);
								double ay = а * ((p1.y - p2.y + y) / R);
								p2.vX += ax;
								p2.vY += ay;
							}
							if (electromagnetism && p1.mass != 0 && p2.mass != 0) //электромагнитизм
							{
								double а = -1 * mul * (p1.charge * p2.charge) * Math.Pow(R, exp) / p2.mass;
								double ax = а * ((p1.x - p2.x + x) / R);
								double ay = а * ((p1.y - p2.y + y) / R);
								p2.vX += ax;
								p2.vY += ay;
							}
							//R < 27.5 && 
							if (repulsion && p1.mass != 0 && p2.mass != 0) //отталкивание
							{
								double а = -16 * mul * (p1.repulsion * p2.repulsion) * Math.Pow(R, exp - 1) / p2.mass;
								double ax = а * ((p1.x - p2.x + x) / R);
								double ay = а * ((p1.y - p2.y + y) / R);
								p2.vX += ax;
								p2.vY += ay;
							}
						}
						/*if (!edges)*/ break;
						/*if (i3 == 9) { x = -pictureBox1.Width; y = -pictureBox1.Height; }
						if (i3 == 8) { x = 0; y = -pictureBox1.Height; }
						if (i3 == 7) { x = pictureBox1.Width; y = -pictureBox1.Height; }
						if (i3 == 6) { x = -pictureBox1.Width; y = 0; }
						if (i3 == 5) { x = pictureBox1.Width; y = 0; }
						if (i3 == 4) { x = -pictureBox1.Width; y = pictureBox1.Height; }
						if (i3 == 3) { x = 0; y = pictureBox1.Height; }
						if (i3 == 2) { x = pictureBox1.Width; y = pictureBox1.Height; }*/
					}
				}
			}
			/*
			for (int i4 = 0; i4 != 1; i4++) //проверка на края
			{
				foreach (Particle p1 in particles)
				{
					double Vec = Math.Pow(Math.Pow(p1.vX, 2) + Math.Pow(p1.vY, 2), 1.0 / 2.0);
					if (!edges)
					{
						if (p1.x < 5 || p1.x > pictureBox1.Width - 5) p1.vX *= -1;
						if (p1.y < 5 || p1.y > pictureBox1.Height - 5) p1.vY *= -1;
						if (p1.x < 5) p1.x = 6;
						if (p1.x > pictureBox1.Width - 5) p1.x = pictureBox1.Width - 6;
						if (p1.y < 5) p1.y = 6;
						if (p1.y > pictureBox1.Height - 5) p1.y = pictureBox1.Height - 6;
					}
					if (edges)
					{
						if (p1.x < 0) p1.x = pictureBox1.Width;
						if (p1.x > pictureBox1.Width) p1.x = 0;
						if (p1.y < 0) p1.y = pictureBox1.Height;
						if (p1.y > pictureBox1.Height) p1.y = 0;
					}
					if (relеase && Вычис() <= 100) //выделение света
					{
						if (Vec > maxSpeed && !p1.speedLight)
						{
							if (Vec != 0)
							{
								double Vx = p1.vX / Vec;
								double Vy = p1.vY / Vec;
								double Vmx = Vx * maxSpeed;
								double Vmy = Vy * maxSpeed;
								particles.Add(new Particle((p1.x + 5 * Vx), (p1.y + 5 * Vy), Vmx, Vmy, 10, 10, 0, 0, p1.time, 10, 0, false, true, directionTime1, pen));
								i4--;
								break;
							}
						}
					}
				}
				foreach (Particle p1 in particles) //расчёт световых частиц
				{
					double Vec = Math.Pow(Math.Pow(p1.vX, 2) + Math.Pow(p1.vY, 2), 1.0 / 2.0);
					if (p1.speedLight)
					{
						if (Vec != 0)
						{
							p1.energy -= Vec - maxSpeed;
							p1.vX = p1.vX / (Vec) * maxSpeed;
							p1.vY = p1.vY / (Vec) * maxSpeed;
						}
					}
				}
			}*/
			int i = 0;
			foreach (Particle p1 in particles) //время вышло
			{
				if (p1.time <= 0)
				{
					particles.RemoveAt(i);
					break;
				}
				i++;
			}
			int i1 = 0;
			int i2 = 0;
			for (int i3 = 0; i3 == 0; i3++, i1 = 0, i2 = 0) //расчёт столкновений
			{
				foreach (Particle p1 in particles)
				{
					foreach (Particle p2 in particles)
					{
						for (int i4 = 5, x = 0, y = 0; i4 > 0; i4--)
						{
							double R = Math.Pow(Math.Pow((p1.x - p2.x + x), 2) + Math.Pow((p1.y - p2.y + y), 2), 1.0 / 2.0);
							if (R != 0 && R < 27.5 && p1.mass != 0 && p2.mass != 0)
							{
								if (cooling && R < 27.5 && (p1.vX * p1.vY * p2.vX * p2.vY) != 0) //остывание
								{
									if (directionTime1 == 1)
									{
										double ckrX1 = p1.vX * (2 * R * R + 1 + p2.vX * p2.mass / p1.vX / p1.mass) / (2 * R * R + 2);
										double ckrX2 = p2.vX * (2 * R * R + 1 + p1.vX * p1.mass / p2.vX / p2.mass) / (2 * R * R + 2);
										double ckrY1 = p1.vY * (2 * R * R + 1 + p2.vY * p2.mass / p1.vY / p1.mass) / (2 * R * R + 2);
										double ckrY2 = p2.vY * (2 * R * R + 1 + p1.vY * p1.mass / p2.vY / p2.mass) / (2 * R * R + 2);
										p2.vX = ckrX2;
										p2.vY = ckrY2;
										p1.vX = ckrX1;
										p1.vY = ckrY1;
									}
									if (directionTime1 == -1)
									{
										double ckrX1 = p1.vX * (2 * R * R + 2 - p2.vX * p2.mass / p1.vX / p1.mass) / (2 * R * R + 1);
										double ckrX2 = p2.vX * (2 * R * R + 2 - p1.vX * p1.mass / p2.vX / p2.mass) / (2 * R * R + 1);
										double ckrY1 = p1.vY * (2 * R * R + 2 - p2.vY * p2.mass / p1.vY / p1.mass) / (2 * R * R + 1);
										double ckrY2 = p2.vY * (2 * R * R + 2 - p1.vY * p1.mass / p2.vY / p2.mass) / (2 * R * R + 1);
										p2.vX = ckrX2;
										p2.vY = ckrY2;
										p1.vX = ckrX1;
										p1.vY = ckrY1;
									}
								}
							}
							if (R < 10 && i1 != i2)//упругое столкновкние
							{
								if (p1.springiness && p2.springiness)
								{
									if (p1.mass != 0 || p2.mass != 0) //расчёт импульсов
									{
										p1.vX = (p1.vX * p1.mass + p2.vX * p2.mass) / (p1.mass + p2.mass);
										p1.vY = (p1.vY * p1.mass + p2.vY * p2.mass) / (p1.mass + p2.mass);
										p2.vX = p1.vX;
										p2.vY = p1.vY;
									}
									if (p1.mass == 0 && p2.mass == 0)
									{
										p1.vX = (p1.vX + p2.vX) / 2;
										p1.vY = (p1.vY + p2.vY) / 2;
										p2.vX = p1.vX;
										p2.vY = p1.vY;
									}
									double Rx = (p1.x - p2.x + x) / R; //нахождение положения
									double Ry = (p1.y - p2.y + y) / R;
									double xC = (p1.x + p2.x + x) / 2;
									double yC = (p1.y + p2.y + y) / 2;
									p1.x = xC + 5 * Rx - x;
									p1.y = yC + 5 * Ry - y;
									p2.x = xC - 5 * Rx;
									p2.y = yC - 5 * Ry;
								}
								if (throughputCharge) //передача заряда
								{
									p1.charge = (p1.charge + p2.charge) / 2;
									p2.charge = p1.charge;
									p1.ColorDef();
									p2.ColorDef();
								}
							}
							/*if (!edges)*/ break;
							/*if (i4 == 5) x = pictureBox1.Width;
							if (i4 == 4) x = -pictureBox1.Width;
							if (i4 == 3)
							{
								x = 0;
								y = pictureBox1.Height;
							}
							if (i4 == 2) y = -pictureBox1.Height;*/
						}
						i2++;
					}
					i1++;
					i2 = 0;
				}
				i1 = 0;
				i2 = 0;
				if (mergerPossibility) //расчёт поглощений
				{
					foreach (Particle p1 in particles)
					{
						foreach (Particle p2 in particles)
						{
							double R = Math.Pow(Math.Pow((p1.x - p2.x), 2) + Math.Pow((p1.y - p2.y), 2), 1.0 / 2.0);
							double Vec = Math.Pow(Math.Pow(p1.vX, 2) + Math.Pow(p1.vY, 2), 1.0 / 2.0);
							double Vx = p1.vX / Vec;
							double Vy = p1.vY / Vec;
							double Vec2 = Math.Pow(Math.Pow(p2.vX, 2) + Math.Pow(p2.vY, 2), 1.0 / 2.0);
							double Vx2 = p2.vX / Vec2;
							double Vy2 = p2.vY / Vec2;
							if (R < (Math.Pow(Math.Pow(p1.diameter - p2.diameter, 2), 0.5) + 3.5) && i1 != i2 && p1.diameter == 10 && p2.diameter == 10)
							{
								if (!p1.speedLight || !p2.speedLight)
								{
									if (!p1.speedLight && !p2.speedLight)
									{
										if ((p1.mass + p2.mass) != 0)
										{
											int Red   = Convert.ToInt32((p1.color.Color.R * p1.mass + p2.color.Color.R * p2.mass) / (p1.mass + p2.mass)); if (Red   > 255) Red   = 255; if (Red   < 0) Red   = 0;
											int Green = Convert.ToInt32((p1.color.Color.G * p1.mass + p2.color.Color.G * p2.mass) / (p1.mass + p2.mass)); if (Green > 255) Green = 255; if (Green < 0) Green = 0;
											int Blue  = Convert.ToInt32((p1.color.Color.B * p1.mass + p2.color.Color.B * p2.mass) / (p1.mass + p2.mass)); if (Blue  > 255) Blue  = 255; if (Blue  < 0) Blue  = 0;
											p1.color.Color = Color.FromArgb(Red, Green, Blue);
											p1.vX = (p1.vX * p1.mass + p2.vX * p2.mass) / (p1.mass + p2.mass);
											p1.vY = (p1.vY * p1.mass + p2.vY * p2.mass) / (p1.mass + p2.mass);
											p2.color = p1.color;
											p2.vX = p1.vX;
											p2.vY = p1.vY;
										}
										if ((p1.mass + p2.mass) == 0)
										{
											p1.color.Color = Color.FromArgb(Convert.ToInt32((p1.color.Color.R + p2.color.Color.R) / 2),
																			Convert.ToInt32((p1.color.Color.G + p2.color.Color.G) / 2),
																			Convert.ToInt32((p1.color.Color.B + p2.color.Color.B) / 2));
											p1.vX = (p1.vX + p2.vX) / 2;
											p1.vY = (p1.vY + p2.vY) / 2;
											p2.color = p1.color;
											p2.vX = p1.vX;
											p2.vY = p1.vY;
										}
										if (p1.mass >= p2.mass) particles.Add(new Particle((p1.x + p2.x) / 2, (p1.y + p2.y) / 2, p1.vX, p1.vY, 10, 10, p1.repulsion + p2.repulsion, p1.mass + p2.mass, p1.charge + p2.charge, (p1.time + p2.time) / 2, 10, p1.springiness, false, directionTime1, p1.color));
										if (p1.mass < p2.mass) particles.Add(new Particle((p1.x + p2.x) / 2, (p1.y + p2.y) / 2, p1.vX, p1.vY, 10, 10, p1.repulsion + p2.repulsion, p1.mass + p2.mass, p1.charge + p2.charge, (p1.time + p2.time) / 2, 10, p2.springiness, false, directionTime1, p1.color));
									}
									if (p1.speedLight) particles.Add(new Particle((p1.x + p2.x) / 2, (p1.y + p2.y) / 2, (p1.energy * Vx + p2.vX) / 2, (p1.energy * Vy + p2.vY) / 2, 10, 10, p1.repulsion + p2.repulsion, p1.mass + p2.mass, p1.charge + p2.charge, (p1.time + p2.time) / 2, 10, p2.springiness, p2.speedLight, directionTime1, p1.color));
									if (p2.speedLight) particles.Add(new Particle((p1.x + p2.x) / 2, (p1.y + p2.y) / 2, (p1.vX + p2.energy * Vx2) / 2, (p1.vY + p2.energy * Vy2) / 2, 10, 10, p1.repulsion + p2.repulsion, p1.mass + p2.mass, p1.charge + p2.charge, (p1.time + p2.time) / 2, 10, p1.springiness, p1.speedLight, directionTime1, p1.color));
									i3--;
									break;
								}
							}
							i2++;
						}
						if (i3 == -1) break;
						i1++;
						i2 = 0;
					}
				}
				if (i3 == -1)
				{
					particles.RemoveAt(i2);
					particles.RemoveAt(i1);
				}
			}
			foreach (Particle p1 in particles) p1.Move(maxSpeed, acceleration, mul); //прорисовка
			if (rewind && frame == frameRewind)
			{
				pause = true;
				button8.Text = "запустить";
				button02.Text = "запустить";
				directionTime1 = -directionTime1;
				if (directionTime1 == -1) button20.Text = "время назад";
				if (directionTime1 ==  1) button20.Text = "время вперёд";
				timer1.Stop();
			}
			if (directionTime1 == 1 && rewind && frameRewind < frame && a1 == 0)
			{
				if (frame - frameRewind < mul * timeAccel) frame = frameRewind;
				directionTime1 = -1;
				button20.Text = "время назад";
				timeAccel = 1;
				textBox14.Text = "" + 1;
				timer1.Interval = 1;
			}
			if (directionTime1 == -1 && rewind && frameRewind > frame && a1 == 0)
			{
				if (frameRewind - frame < mul * timeAccel) frame = frameRewind;
				directionTime1 = 1;
				button20.Text = "время вперёд";
				timeAccel = 1;
				textBox14.Text = "" + 1;
				timer1.Interval = 1;
			}
			if (a == a1) a = 0;
		}

		void Per(PointF pos) //перетаскивание частицы
		{
			if (!addMode)
			{
				double R1 = -1;
				double R2 = 0;
				int i = 0;
				int a = -1;
				foreach (Particle p1 in particles)
				{
					R2 = Math.Pow(Math.Pow((p1.x - ((Lx - pictureBox1.Width / 2) * k + x)), 2) + Math.Pow((p1.y - ((Ly - pictureBox1.Height / 2) * k + y)), 2), 1.0 / 2.0);
					if (R1 > R2 || R1 == -1)
					{
						R1 = R2;
						a = i;
					}
					i++;
				}
				if (a != -1)
				{
					particles[a].x -= (Lx - dx) * k;
					particles[a].y -= (Ly - dy) * k;
					dx = Lx;
					dy = Ly;
				}
			}
			else
            {
				foreach (Particle p1 in particles)
				{
					double R = Math.Pow(Math.Pow((p1.x - ((Lx - pictureBox1.Width / 2) * k + x)), 2) + Math.Pow((p1.y - ((Ly - pictureBox1.Height / 2) * k + y)), 2), 1.0 / 2.0);
					if (R < r)
					{
						p1.x -= (Lx - dx) * k;
						p1.y -= (Ly - dy) * k;
					}
				}
			}
			/*Lx = e.Location.X;
					Ly = e.Location.Y;
					dx = e.Location.X;
					dy = e.Location.Y;
					foreach (Particle p in padd)
					{
						p.x = (Lx - pictureBox1.Width / 2) * k + x;
						p.y = (Ly - pictureBox1.Height / 2) * k + y;
					}*/
			//gr.DrawImage(bitmap2,0,0);
			foreach (Particle p1 in particles) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode); //прорисовка
			//pictureBox1.Image = bitmap;
		}

		void Del(PointF pos) //удаление частицы
		{
			if (!addMode)
			{
				double R1 = -1;
				double R2 = 0;
				int i = 0;
				int a = -1;
				foreach (Particle p1 in particles)
				{
					R2 = Math.Pow(Math.Pow((p1.x - ((Lx - pictureBox1.Width / 2) * k + x)), 2) + Math.Pow((p1.y - ((Ly - pictureBox1.Height / 2) * k + y)), 2), 1.0 / 2.0);
					if (R1 > R2 || R1 == -1)
					{
						R1 = R2;
						a = i;
					}
					i++;
				}
				if (a != -1) particles.RemoveAt(a);
				
			}
			else
			{
				bool end = false;
				while (!end)
				{
					end = true;
					foreach (Particle p1 in particles)
					{
						double R = Math.Pow(Math.Pow((p1.x - ((Lx - pictureBox1.Width / 2) * k + x)), 2) + Math.Pow((p1.y - ((Ly - pictureBox1.Height / 2) * k + y)), 2), 1.0 / 2.0);
						if (R < r)
						{
							end = false;
							particles.Remove(p1);
							break;
						}
					}
				}
			}
			gr.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			foreach (Particle p1 in particles) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode); //прорисовка
			pictureBox1.Image = bitmap;
			Вычис();
		}

		int Вычис() //вычесление общих данных 
		{
			double Мо = 0; //иницеализация
			double Мср = 0;
			double Мax = 0;
			double Мin = 0;
			double Мпо = 0;
			double Мот = 0;
			double Зо = 0;
			double Зср = 0;
			double Зпо = 0;
			double Зот = 0;
			double Зmax = 0;
			double Зmin = 0;
			double Rо = 0;
			double Rср = 0;
			double Rпо = 0;
			double Rот = 0;
			double Rmax = 0;
			double Rmin = 0;
			double Pсм = 0;
			double V = 0;
			double P = 0;
			double Po = 0;
			double Px = 0;
			double Py = 0;
			double Pmax = 0;
			double Pmin = -1;
			int i = 0;
			foreach (Particle p1 in particles) //расчёт
			{
				V = Math.Pow(Math.Pow(p1.vX, 2) + Math.Pow(p1.vY, 2), 1.0 / 2.0);
				P = V * p1.mass;
				Pсм += P;
				Px += p1.vX * p1.mass;
				Py += p1.vY * p1.mass;
				Мо += p1.mass;
				Зо += p1.charge;
				Rо += p1.repulsion;
				if (p1.repulsion > Rпо || i == 0) Rmax = p1.repulsion;
				if (p1.repulsion < Rот || i == 0) Rmin = p1.repulsion;
				if (p1.charge > Зпо || i == 0) Зmax = p1.charge;
				if (p1.charge < Зот || i == 0) Зmin = p1.charge;
				if (p1.mass > Мax || i == 0) Мax = p1.mass;
				if (p1.mass < Мin || i == 0) Мin = p1.mass;
				if (p1.repulsion > 0) Rпо += p1.repulsion;
				if (p1.repulsion < 0) Rот += p1.repulsion;
				if (p1.charge > 0) Зпо += p1.charge;
				if (p1.charge < 0) Зот += p1.charge;
				if (p1.mass > 0) Мпо += p1.mass;
				if (p1.mass < 0) Мот += p1.mass;
				if (P > Pmax) Pmax = P;
				if (P < Pmin || Pmin == -1) Pmin = P;
				i++;
			}
			Po = Math.Pow(Math.Pow(Px, 2) + Math.Pow(Py, 2), 1.0 / 2.0);
			label12.Text = "частиц: " + i; //вывод
			if (i == 0) i = 1;
			if (Pmin == -1) Pmin = 0;
			Мср = Мо / i;
			Зср = Зо / i;
			Rср = Rо / i;
			label15.Text = "время: " + frame;
			label10.Text = "МАССА\nобщая: " + Мо + "\nсредняя: " + Мср + "\nмаксимальная: " + Мax + "\nминимальная: " + Мin + "\nположительная: " + Мпо + "\nотрицательная: " + Мот;
			label11.Text = "ЗАРЯД\nобщий: " + Зо + "\nсредний: " + Зср + "\nмаксимальный: " + Зmax + "\nминимальный: " + Зmin + "\nположительный: " + Зпо + "\nотрицательный: " + Зот;
			label13.Text = "ИМПУЛЬС\nобщий: " + Po + "\nсумма модулей: " + Pсм + "\nсреднее модулей: " + Pсм / i + "\nмаксимальный: " + Pmax + "\nминимальный: " + Pmin;
			label5.Text = "ОТТАЛКИВАНИЕ\nобщее: " + Rо + "\nсреднее: " + Rср + "\nмаксимальное: " + Rmax + "\nминимальное: " + Rmin + "\nположительное: " + Rпо + "\nотрицательное: " + Rот;
			return i;
		}

		//void AddImag() //заполнение полей
		//{
		//	for (int a = 100; a > 0; a--)
		//	{
		//		int x = rnd.Next(0, pictureBox1.Width);
		//		int y = rnd.Next(0, pictureBox1.Height);
		//		imaginaryC.Add(new Particle(x, y, 0, 0, 5, 5, 1, 1, 2 * (rnd.Next(0, 2) - 0.5), 0, 5, false, false, directionTime1, pen));
		//		x = rnd.Next(0, pictureBox1.Width);
		//		y = rnd.Next(0, pictureBox1.Height);
		//		imaginaryM.Add(new Particle(x, y, 0, 0, 5, 5, 1, 1, 0, 0, 5, false, false, directionTime1, pen));
		//	}
		//}

		void DefIns() //автозамена текста на элементах управления
		{
			textBox3.Text = maxSpeed + "";
			textBox12.Text = acceleration + "";
			textBox14.Text = timeAccel + "";
			textBox11.Text = minParticles + "";
			if (directionTime1 == 1) button20.Text = "время вперёд"; else button20.Text = "время назад";
			label15.Text = "кадр: " + frame;
			textBox13.Text = frameRewind + "";
			if (fixedness) button3.Text = "закреплена"; else button3.Text = "не закреплена";
			if (mergerPossibility) button6.Text = "объединять"; else button6.Text = "не объединять";
			if (relеase) button7.Text = "выделять"; else button7.Text = "не выделять";
			if (throughputCharge) button9.Text = "передавать заряд"; else button9.Text = "хранить заряд";
			if (randomness) button14.Text = "рандомные"; else button14.Text = "определённые";
			if (springiness) button16.Text = "упругая"; else button16.Text = "не упругая";
			if (speedLight) button17.Text = "световая"; else button17.Text = "не световая";
			if (pause) button8.Text = "запустить";
			else
			{
				button8.Text = "пауза";
				timer1.Start();
			}
			//if (edges) button15.Text = "края: пропускать"; else button15.Text = "края: отражать";
			//if (fields) AddImag();
			if (repulsion) button26.Text = "оттал-вание: вкл"; else button26.Text = "оттал-ние: выкл";
			if (gravity) button24.Text = "гравитация: вкл"; else button24.Text = "грав-ация: выкл";
			if (electromagnetism) button25.Text = "элект-тизм: вкл"; else button25.Text = "элек-тизм: выкл";
			if (mode == 1) button4.Text = "удаление";
			if (mode == 2) button4.Text = "перемещение";
			if (mode == 0) button4.Text = "добавление";
		}

		void Button2ClickF() //функция переключения паузы
		{
			Button2ClicEvent = false;
			rewind = false;
			pause = !pause;
			if (pause)
			{
				button02.Text = "запустить";
				button8.Text = "запустить";
				timer1.Stop();
			}
			else
			{
				button02.Text = "пауза";
				button8.Text = "пауза";
				timer1.Start();
			}
		} //Button2ClickF() //функция переключения паузы

		void Calculation() //вывод данных
		{
			double vX = 0, vY = 0, n = 0, n2 = 0, m = 0, m2 = 0, ch = 0, re = 0, t = 0;
			foreach (Particle p in particles) if (p.tracking)
			{
				vX += p.vX * p.mass;
				vY += p.vY * p.mass;
				m += p.mass;
				ch += p.charge;
				re += p.repulsion;
				t += p.time;
				n++;
			}
			foreach (Particle c in clusters)
			{
				vX += c.vX * c.mass;
				vY += c.vY * c.mass;
				m += c.mass;
				ch += c.charge;
				re += c.repulsion;
				t += c.time;
				n++;
			}
			if (n != 0) t /= n;
			foreach (Particle p in particles) n2++;
			foreach (Particle p in particles) m2 += p.mass;
			if (n == 0) label01.Text = "x: " + x + "\ny: " + y + "\nмасштаб: " + sk /*+ "\nвсего частиц: " + n2 + "\nвсего массы: " + m2*/;
			else label01.Text = "x: " + sx + "\ny: " + sy + "\nмасштаб: " + sk + /*"\nвсего частиц: " + n2 + "\nвсего массы: " + m2 +*/ "\nвыделено: " + n + "\nимпульс по x: " + vX + "\nимпульс по y: " + vY + "\nотталкивание: " + re + "\nмасса: " + m + "\nзаряд: " + ch + "\nвремени осталось: " + t;
			label02.Text = "скорость времени: " + Math.Sqrt(mul);
		} //Calculation() //вывод данных

		void Draw() //отрисовка
		{
			//if (fields) gr2.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			//if (fields) gr.DrawImage(bitmap2, 0, 0);
			/*else*/ gr.Clear(Color.FromArgb(fon.Color.R, fon.Color.G, fon.Color.B));
			//foreach (Particle p1 in imaginaryM) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode);
			//foreach (Particle p1 in imaginaryC) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode);
			//pen.Color = Color.FromArgb(64,0,0,0);
			//gr.FillRectangle(pen.Brush,0,0,pictureBox1.Width,pictureBox1.Height); 
			//gr.Clear(Color.FromArgb(0, 0, 0)); //очистка фона
			if (ColorMode == 2) Color_calculation(); //расчёт цвета в температурном режиме отображения
			foreach (Particle p in particles) p.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode); //отрисовка частиц
			if (trackingVisible) foreach (Particle p in particles) if (p.tracking) //отрисовка выделений частиц
			{
				pen.Color = Color.FromArgb(0, 0, 255); //цвет обводки
				gr.DrawEllipse(pen, Convert.ToInt32((p.x - p.width / 2 - x) / k + pictureBox1.Width / 2), Convert.ToInt32((p.y - p.height / 2 - y) / k + pictureBox1.Height / 2), Convert.ToInt32(p.width / k + 1.5), Convert.ToInt32(p.height / k + 1.5));
			}
			if (trackingVisible) foreach (Particle c in clusters) //отрисовка выделений скоплений
			{
				pen.Color = Color.FromArgb(255, 0, 0); //цвет обводки
				gr.DrawEllipse(pen, Convert.ToInt32((c.x - c.width / 2 - x) / k + pictureBox1.Width / 2), Convert.ToInt32((c.y - c.height / 2 - y) / k + pictureBox1.Height / 2), Convert.ToInt32(c.width / k + 1.5), Convert.ToInt32(c.height / k + 1.5));
			}
			int n = 0; //колличество добавляемых частиц
			foreach (Particle p in padd) //отрисовка добавляемых частиц
			{
				//p.x = (Lx-pictureBox1.Width/2)*k+x;
				//p.y = (Ly-pictureBox1.Height/2)*k+y;
				p.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode);
				n++;
			}
			double vX1 = 0, vY1 = 0, n2 = 0; //импульсы и масса выделеных частиц
			foreach (Particle p in particles) if (p.tracking) //подсчёт скоростей выделеных частиц
			{
				vX1 += p.vX * p.mass;
				vY1 += p.vY * p.mass;
				n2 += p.mass;
			}
			foreach (Particle c in clusters) //подсчёт скоростей выделеных скоплений
			{
				vX1 += c.vX * c.mass;
				vY1 += c.vY * c.mass;
				n2 += c.mass;
			}
			if (n2 != 0)
			{
				vX1 /= n2;
				vY1 /= n2;
			}
			//расчёт траекторий
			if (n != 0 && VilocityMode) for (double i = 0, x1 = padd[0].x, y1 = padd[0].y, x2 = x1, y2 = y1, vX = Convert.ToDouble(Lx - dx) / 25.0 * k + vX1, vY = Convert.ToDouble(Ly - dy) / 25.0 * k + vY1; i < 256; i++)
				{
					double V = Math.Sqrt(vX * vX + vY * vY);
					x2 = x1;
					y2 = y1;
					for (int i1 = 0; i1 < 10; i1++)
					{
						foreach (Particle p2 in particles)
						{
							double R = Math.Sqrt((x1 - p2.x) * (x1 - p2.x) + (y1 - p2.y) * (y1 - p2.y));
							double sl = (padd[0].width + padd[0].height + p2.width + p2.height) / 4;
							/*
							if(padd[0] != p2 && R > sl)
							{
								double а = mul * Math.Pow(R,exp);
								double ax = а * ((p2.x - x1) / R);
								double ay = а * ((p2.y - y1) / R);
								vX += ax;
								vY += ay;
							}
							/*/
							if (gravity && R != 0)// && R > l) //гравитация
							{
								double а = mul * p2.mass * Math.Pow(R, exp) /*/ (2048 * Math.Pow(R, exp - 2) + 1)*/;
								double ax = а * ((p2.x - x1) / R);
								double ay = а * ((p2.y - y1) / R);
								vX += ax;
								vY += ay;
							}
							if (electromagnetism && padd[0].mass != 0 && R != 0) //электромагнитизм
							{
								double а = -1 * mul * (padd[0].charge * p2.charge) * Math.Pow(R, exp) / padd[0].mass;
								double ax = а * ((p2.x - x1) / R);
								double ay = а * ((p2.y - y1) / R);
								vX += ax;
								vY += ay;
							}
							if (repulsion && padd[0].mass != 0 && R != 0)// && R > sl) //отталкивание
							{
								double а = -16 * mul * (padd[0].repulsion * p2.repulsion) * Math.Pow(R, exp - 1) / padd[0].mass;/// (2048 * Math.Pow(R, exp - 2) + 1);
								double ax = а * ((p2.x - x1) / R);
								double ay = а * ((p2.y - y1) / R);
								vX += ax;
								vY += ay;
							}
							if (cooling && R < 27.5 && (R * vX * vY * p2.vX * p2.vY * padd[0].mass) != 0) //остывание
							{
								if (directionTime1 == 1)
								{
									double ckrX1 = vX * (2 * R * R + 1 + p2.vX * p2.mass / vX / padd[0].mass) / (2 * R * R + 2);
									//double ckrX2 = p2.vX * (2 * R * R + 1 + vX * padd[0].mass / p2.vX / p2.mass) / (2 * R * R + 2);
									double ckrY1 = vY * (2 * R * R + 1 + p2.vY * p2.mass / vY / padd[0].mass) / (2 * R * R + 2);
									//double ckrY2 = p2.vY * (2 * R * R + 1 + vY * padd[0].mass / p2.vY / p2.mass) / (2 * R * R + 2);
									vX += mul * (ckrX1 - vX);
									vY += mul * (ckrY1 - vY);
								}
								if (directionTime1 == -1)
								{
									double ckrX1 = vX * (2 * R * R + 2 - p2.vX * p2.mass / vX / padd[0].mass) / (2 * R * R + 1);
									//double ckrX2 = p2.vX * (2 * R * R + 2 - vX * padd[0].mass / p2.vX / p2.mass) / (2 * R * R + 1);
									double ckrY1 = vY * (2 * R * R + 2 - p2.vY * p2.mass / vY / padd[0].mass) / (2 * R * R + 1);
									//double ckrY2 = p2.vY * (2 * R * R + 2 - vY * padd[0].mass / p2.vY / p2.mass) / (2 * R * R + 1);
									vX += mul * (ckrX1 - vX);
									vY += mul * (ckrY1 - vY);
								}
							}
							//if (cooling && R < 2 * sl && R < sl && R != 0 && vX != 0 && p2.vX != 0 && vY != 0 && p2.vY != 0)
							//{
							//	double svx1 = vX * (2 * R * R + 1 + p2.vX * p2.mass / vX / padd[0].mass) / (2 * R * R + 2);
							//	double svx2 = p2.vX * (2 * R * R + 1 + vX * padd[0].mass / p2.vX / p2.mass) / (2 * R * R + 2);
							//	double svy1 = vY * (2 * R * R + 1 + p2.vY * p2.mass / vY / padd[0].mass) / (2 * R * R + 2);
							//	double svy2 = p2.vY * (2 * R * R + 1 + vY * padd[0].mass / p2.vY / p2.mass) / (2 * R * R + 2);
							//	vX += mul * (svx1 - vX) / (2048 * Math.Pow(R, exp - 2) + 1) * 0.01;
							//	vY += mul * (svy1 - vY) / (2048 * Math.Pow(R, exp - 2) + 1) * 0.01;
							//}
							//*/
						}
						x1 += vX - vX1;
						y1 += vY - vY1;
					} //отрисовка траекторий
					if (ColorMode == 0) pen.Color = Color.FromArgb(255 - Convert.ToInt32(i), padd[0].color3.Color.R, padd[0].color3.Color.G, padd[0].color3.Color.B);
					if (ColorMode == 1) pen.Color = Color.FromArgb(255 - Convert.ToInt32(i), padd[0].color.Color.R, padd[0].color.Color.G, padd[0].color.Color.B);
					if (ColorMode == 2) pen.Color = Color.FromArgb(255 - Convert.ToInt32(i), padd[0].color2.Color.R, padd[0].color2.Color.G, padd[0].color2.Color.B);
					gr.DrawLine(pen, Convert.ToInt32((x1 - x) / k + pictureBox1.Width / 2), Convert.ToInt32((y1 - y) / k + pictureBox1.Height / 2), Convert.ToInt32((x2 - x) / k + pictureBox1.Width / 2), Convert.ToInt32((y2 - y) / k + pictureBox1.Height / 2));

				} //курсор добавления
			if (addMode) gr.DrawEllipse(new Pen(Color.FromArgb(0, 255, 0)), (float)(dx - r / k), (float)(dy - r / k), (float)(2 * r / k), (float)(2 * r / k));
			pictureBox1.Image = bitmap;
		} //Draw() отрисовка

		void Add(PointF pos) //добавление частицы
		{
			if (!fixedness) particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, Convert.ToDouble(textBox15.Text), Convert.ToDouble(textBox1.Text), Convert.ToDouble(textBox2.Text), Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
			if (fixedness) particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, Convert.ToDouble(textBox15.Text), Convert.ToDouble(textBox1.Text), Convert.ToDouble(textBox2.Text), Convert.ToDouble(textBox4.Text), 2, springiness, speedLight, directionTime1, pen));
			gr.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			foreach (Particle p1 in particles) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode); //прорисовка
			pictureBox1.Image = bitmap;
			Вычис();
			//particles.Add(new Particle(rnd.Next(-1, 0) * pictureBox1.Width * 2 + pictureBox1.Width, rnd.Next(-1, 0) * pictureBox1.Width * 2 + pictureBox1.Width, 0, 0, 0, Convert.ToDouble(textBox1.Text) * 0.00000001, 0, 1, 2, springiness, speedLight, directionTime1));
		}

		void Add2(Point e) //добавление частицы
		{
			dv = 1;
			double vX = 0, vY = 0, n = 0;
			foreach (Particle p in particles) if (p.tracking)
				{
					vX += p.vX * p.mass;
					vY += p.vY * p.mass;
					n += p.mass;
				}
			foreach (Particle c in clusters)
			{
				vX += c.vX * c.mass;
				vY += c.vY * c.mass;
				n += c.mass;
			}
			if (n != 0)
			{
				vX /= n;
				vY /= n;
			}
			int n2 = 0;
			foreach (Particle p in padd) n2++;
			if (!addMode && n2 != 0)
			{
				padd[0].vX = Convert.ToDouble(Lx - dx) / 25.0 * k + vX;
				padd[0].vY = Convert.ToDouble(Ly - dy) / 25.0 * k + vY;
				particles.Add(padd[0]);
				padd.Clear();
			}
			else
			{
				foreach (Particle p in padd)
				{
					p.vX = Convert.ToDouble(Lx - dx) / 25.0 * k + vX;
					p.vY = Convert.ToDouble(Ly - dy) / 25.0 * k + vY;
					particles.Add(p);
				}
				padd.Clear();
			}
		} //Add() добавление частицы

		void Color_calculation() //расчёт цвета в температурном режиме отображения
		{
			double n = 1;
			foreach (Particle p1 in particles)
			{
				if (p1.diameter == 10)
				{
					double a = 0, b = 0;
					foreach (Particle p2 in particles)
					{
						double v = Math.Sqrt((p1.vX - p2.vX) * (p1.vX - p2.vX) + (p1.vY - p2.vY) * (p1.vY - p2.vY));
						double R = Math.Sqrt((p1.x - p2.x) * (p1.x - p2.x) + (p1.y - p2.y) * (p1.y - p2.y));
						if (R != 0)
						{
							a += v / R / R;
							b += 1 / R / R;
						}
					}
					double V = 0;
					if (b != 0) V = a / b / Math.Sqrt(mul);
					if (V >= 0 * n && V < 1 * n)
					{
						int r1 = Convert.ToInt32(((V - (0 * n)) / n * 255 + (1.0 - (V - (0 * n)) / n) * p1.color.Color.R / 4) / 1.0);
						int g1 = Convert.ToInt32(((V - (0 * n)) / n * 0 + (1.0 - (V - (0 * n)) / n) * p1.color.Color.G / 4) / 1.0);
						int b1 = Convert.ToInt32(((V - (0 * n)) / n * 0 + (1.0 - (V - (0 * n)) / n) * p1.color.Color.B / 4) / 1.0);
						p1.color2.Color = Color.FromArgb(r1, g1, b1);
					}
					else
					{
						if (V >= 1 * n && V < 2 * n)
						{
							int r1 = Convert.ToInt32(((V - (1 * n)) / n * 255 + (1.0 - (V - (1 * n)) / n) * 255) / 1.0);
							int g1 = Convert.ToInt32(((V - (1 * n)) / n * 255 + (1.0 - (V - (1 * n)) / n) * 0) / 1.0);
							int b1 = Convert.ToInt32(((V - (1 * n)) / n * 0 + (1.0 - (V - (1 * n)) / n) * 0) / 1.0);
							p1.color2.Color = Color.FromArgb(r1, g1, b1);
						}
						else
						{
							if (V >= 2 * n && V < 3 * n)
							{
								int r1 = Convert.ToInt32(((V - (2 * n)) / n * 255 + (1.0 - (V - (2 * n)) / n) * 255) / 1.0);
								int g1 = Convert.ToInt32(((V - (2 * n)) / n * 255 + (1.0 - (V - (2 * n)) / n) * 255) / 1.0);
								int b1 = Convert.ToInt32(((V - (2 * n)) / n * 255 + (1.0 - (V - (2 * n)) / n) * 0) / 1.0);
								p1.color2.Color = Color.FromArgb(r1, g1, b1);
							}
							else
							{
								if (V >= 3 * n && V < 4 * n)
								{
									int r1 = Convert.ToInt32(((V - (3 * n)) / n * 0 + (1.0 - (V - (3 * n)) / n) * 255) / 1.0);
									int g1 = Convert.ToInt32(((V - (3 * n)) / n * 255 + (1.0 - (V - (3 * n)) / n) * 255) / 1.0);
									int b1 = Convert.ToInt32(((V - (3 * n)) / n * 255 + (1.0 - (V - (3 * n)) / n) * 255) / 1.0);
									p1.color2.Color = Color.FromArgb(r1, g1, b1);
								}
								else
								{
									if (V >= 4 * n && V < 5 * n)
									{
										int r1 = Convert.ToInt32(((V - (4 * n)) / n * 0 + (1.0 - (V - (4 * n)) / n) * 0) / 1.0);
										int g1 = Convert.ToInt32(((V - (4 * n)) / n * 0 + (1.0 - (V - (4 * n)) / n) * 255) / 1.0);
										int b1 = Convert.ToInt32(((V - (4 * n)) / n * 255 + (1.0 - (V - (4 * n)) / n) * 255) / 1.0);
										p1.color2.Color = Color.FromArgb(r1, g1, b1);
									}
									else
									{
										if (V >= 5 * n)
										{
											p1.color2.Color = Color.FromArgb(0, 0, 255);
										}
									}
								}
							}
						}
					}
				}
			}
		} //Color_calculation() расчёт цвета в температурном режиме отображения

//кнопки -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		void Button1Click(object sender, EventArgs e) //к. максимальная скорость
		{
			maxSpeed = Convert.ToDouble(textBox3.Text);
		}

		void Button2Click(object sender, EventArgs e) //очистка
		{
			frame = 0;
			mode = 0;
			button4.Text = "добавление";
			gr2.Clear(Color.White);
			particles.Clear();
			gr2.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			gr.DrawImage(bitmap2, 0, 0);
			pictureBox1.Image = bitmap;
			Вычис();
			particles.Clear();
			clusters.Clear();
			x = 0;
			y = 0;
			k = 1;
			sk = 1;
			mul = 1;
			exp = -2;
			r = 15;
			trackingMode = false;
			Controls.Remove(this.button03);
		}

		void Button3Click(object sender, EventArgs e) //к. закреплена
		{
			fixedness = !fixedness;
			if (!fixedness) button3.Text = "не закреплена";
			else button3.Text = "закреплена";
		}

		void Button4Click(object sender, EventArgs e) //режим нажатия
		{
			int i = 0;
			if (mode == 0)
			{
				mode = 1;
				button4.Text = "удаление";
				i = 1;
			}
			if (mode == 1 && i == 0)
			{
				mode = 2;
				button4.Text = "перемещение";
				i = 1;
			}
			if (mode == 2 && i == 0)
			{
				mode = 0;
				button4.Text = "добавление";
			}
		}

		void Button5Click(object sender, EventArgs e) //замена
		{
			foreach (Particle p1 in particles)
			{
				if (p1.repulsion >= Convert.ToDouble(textBox16.Text) && p1.repulsion <= Convert.ToDouble(textBox17.Text))
				{
					if (p1.mass >= Convert.ToDouble(textBox5.Text) && p1.mass <= Convert.ToDouble(textBox6.Text))
					{
						if (p1.charge >= Convert.ToDouble(textBox7.Text) && p1.charge <= Convert.ToDouble(textBox8.Text))
						{
							if (p1.time >= Convert.ToDouble(textBox9.Text) && p1.time <= Convert.ToDouble(textBox10.Text))
							{
								p1.repulsion = Convert.ToDouble(textBox15.Text);
								p1.mass = Convert.ToDouble(textBox1.Text);
								p1.charge = Convert.ToDouble(textBox2.Text);
								p1.time = Convert.ToInt32(textBox4.Text);
								p1.ColorDef();
							}
						}
					}
				}
			}
			gr.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			foreach (Particle p1 in particles) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode); //прорисовка
			pictureBox1.Image = bitmap;
			Вычис();
		}

		void Button6Click(object sender, EventArgs e) //к. обеденять
		{
			mergerPossibility = !mergerPossibility;
			if (!mergerPossibility) button6.Text = "не объединять";
			else button6.Text = "объединять";
		}

		void Button7Click(object sender, EventArgs e) //к. выделять
		{
			relеase = !relеase;
			if (!relеase) button7.Text = "не выделять";
			else button7.Text = "выделять";
		}

		void Button8Click(object sender, EventArgs e) //к. пауза
		{
			rewind = false;
			pause = !pause;
			if (!pause) { button8.Text = "пауза"; button02.Text = "пауза"; timer1.Start(); }
			else { button8.Text = "запустить"; button02.Text = "запустить"; timer1.Stop(); }
		}

		void Button9Click(object sender, EventArgs e) //к. передовать заряд
		{
			throughputCharge = !throughputCharge;
			if (!throughputCharge) button9.Text = "хранить заряд";
			else button9.Text = "передавать заряд";
		}

		void Button10Click(object sender, EventArgs e) //к. рандомный спавн
		{
			if (randomness)
			{
				for (int i = rnd.Next(1, 11); i > 0; i--)
				{
					int x = rnd.Next(0, pictureBox1.Width);
					int y = rnd.Next(0, pictureBox1.Height);
					particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, rnd.Next(-1, 2) * 10, rnd.Next(-1, 2) * 10, rnd.Next(-1, 2) * 10, Convert.ToDouble(textBox4.Text), 10, Convert.ToBoolean(rnd.Next(0, 2)), Convert.ToBoolean(rnd.Next(0, 2)), directionTime1, pen));
			}
			}
			if (!randomness)
			{
				for (int i = rnd.Next(1, 11); i > 0; i--)
				{
					int x = rnd.Next(0, pictureBox1.Width);
					int y = rnd.Next(0, pictureBox1.Height);
					particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, Convert.ToDouble(textBox15.Text), Convert.ToDouble(textBox1.Text), Convert.ToDouble(textBox2.Text), Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
				}
			}
			gr.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			foreach (Particle p1 in particles) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode); //прорисовка
			pictureBox1.Image = bitmap;
			Вычис();
		}

		void Button11Click(object sender, EventArgs e) //к. обнулить всё
		{
			double Ro = 0;
			double Мо = 0;
			double Зо = 0;
			foreach (Particle p1 in particles)
			{
				Ro -= p1.repulsion;
				Мо -= p1.mass;
				Зо -= p1.charge;
			}
			int x = rnd.Next(0, pictureBox1.Width);
			int y = rnd.Next(0, pictureBox1.Height);
			particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, Ro, Мо, Зо, Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
			gr.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			foreach (Particle p1 in particles) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode); //прорисовка
			pictureBox1.Image = bitmap;
			Вычис();
		}

		//void Button12Click(object sender, EventArgs e) //к. отоброжать поля
		//{
		//	fields = !fields;
		//	if (!fields) { imaginaryM.Clear(); imaginaryC.Clear(); }
		//	else AddImag();
		//}

		private void button12_Click(object sender, EventArgs e) //к. заменить выделенные
		{
			foreach (Particle p1 in particles) if (p1.tracking)
			{
				p1.repulsion = Convert.ToDouble(textBox15.Text);
				p1.mass = Convert.ToDouble(textBox1.Text);
				p1.charge = Convert.ToDouble(textBox2.Text);
				p1.time = Convert.ToInt32(textBox4.Text);
				p1.ColorDef();
			}
			gr.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			foreach (Particle p1 in particles) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode); //прорисовка
			pictureBox1.Image = bitmap;
			Вычис();
		}

		void Button13Click(object sender, EventArgs e) //к. минимум частиц
		{
			minParticles = Convert.ToInt32(textBox11.Text);
		}

		void Button14Click(object sender, EventArgs e) //к. определённые/рандомные
		{
			randomness = !randomness;
			if (!randomness) button14.Text = "определённые";
			else button14.Text = "рандомные";
		}

		//void Button15Click(object sender, EventArgs e) //режим краёв
		//{
		//	edges = !edges;
		//	if (!edges) button15.Text = "края: отражать";
		//	else button15.Text = "края: пропускать";
		//}

		private void button15_Click(object sender, EventArgs e) //к. копировать
		{
			double repulsion = 0, mass = 0, charge = 0;
			int n = 0;
			foreach (Particle p1 in particles) if (p1.tracking)
			{
				repulsion += p1.repulsion;
				mass += p1.mass;
				charge += p1.charge;
				n++;
			}
			if (n != 0)
			{
				repulsion /= n; mass /= n; charge /= n;
				textBox15.Text = "" + repulsion;
				textBox1.Text = "" + mass;
				textBox2.Text = "" + charge;
			}
		}

		void Button16Click(object sender, EventArgs e) //к. упругая
		{
			springiness = !springiness;
			if (!springiness) button16.Text = "не упругая";
			else button16.Text = "упругая";
		}

		void Button17Click(object sender, EventArgs e) //к. световая
		{
			speedLight = !speedLight;
			if (!speedLight) button17.Text = "не световая";
			else button17.Text = "световая";
		}

		void Button18Click(object sender, EventArgs e) //к. обнулить массу
		{
			double Мо = 0;
			foreach (Particle p1 in particles) Мо -= p1.mass;
			int x = rnd.Next(0, pictureBox1.Width);
			int y = rnd.Next(0, pictureBox1.Height);
			particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, 0, Мо, 0, Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
			gr.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			foreach (Particle p1 in particles) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode);
			pictureBox1.Image = bitmap;
			Вычис();
		}

		void Button19Click(object sender, EventArgs e) //к. обнулить заряд
		{
			double Зо = 0;
			foreach (Particle p1 in particles) Зо -= p1.charge;
			int x = rnd.Next(0, pictureBox1.Width);
			int y = rnd.Next(0, pictureBox1.Height);
			particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, 0, 0, Зо, Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
			gr.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			foreach (Particle p1 in particles) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode);
			pictureBox1.Image = bitmap;
			Вычис();
		}

		void Button20Click(object sender, EventArgs e) //течение времени
		{
			rewind = false;
			directionTime1 = -directionTime1;
			if (directionTime1 == -1) button20.Text = "время назад";
			else button20.Text = "время вперёд";
		}

		void Button21Click(object sender, EventArgs e) //к. отмотать
		{
			a = 1;
			rewind = true;
			frameRewind = Convert.ToInt32(textBox13.Text);
			if (frameRewind < frame)
			{
				directionTime1 = -1;
				button20.Text = "время назад";
				pause = false;
				button8.Text = "пауза";
				button02.Text = "пауза";
				timer1.Start();
			}
			if (frameRewind > frame)
			{
				directionTime1 = 1;
				button20.Text = "время вперёд";
				pause = false;
				button8.Text = "пауза";
				button02.Text = "пауза";
				timer1.Start();
			}
			if (frameRewind == frame)
			{
				pause = true;
				button8.Text = "запустить";
				button02.Text = "запустить";
				timer1.Stop();
			}
		}

		void Button22Click(object sender, EventArgs e) //к. ускорение
		{
			acceleration = Convert.ToDouble(textBox12.Text);
		}

		void Button23Click(object sender, EventArgs e) //к. ускорение времени
		{
			timeAccel = Convert.ToDouble(textBox14.Text);
			if (timeAccel < 1)
			{
				timer1.Interval = Convert.ToInt32(1 / timeAccel);
				textBox14.Text = "" + (1 / Convert.ToDouble(Convert.ToInt32(1 / timeAccel)));
			}
			else
			{
				textBox14.Text = "" + Convert.ToInt32(timeAccel);
				timer1.Interval = 1;
			}
		}
		void button24_Click(object sender, EventArgs e) //к. гравитация
		{
			gravity = !gravity;
			if (!gravity) button24.Text = "грав-ация: выкл";
			else button24.Text = "гравитация: вкл";
		}

		void button25_Click(object sender, EventArgs e) //к. электромагнетизм
		{
			electromagnetism = !electromagnetism;
			if (!electromagnetism) button25.Text = "элек-тизм: выкл";
			else button25.Text = "элект-тизм: вкл";
		}

		void Button26Click(object sender, EventArgs e)
		{
			repulsion = !repulsion;
			if (!repulsion) button26.Text = "оттал-ние: выкл";
			else button26.Text = "оттал-вание: вкл";
		}

		void Button27Click(object sender, EventArgs e)
		{
			double Ro = 0;
			foreach (Particle p1 in particles) Ro -= p1.repulsion;
			int x = rnd.Next(0, pictureBox1.Width);
			int y = rnd.Next(0, pictureBox1.Height);
			particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, Ro, 0, 0, Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
			gr.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			foreach (Particle p1 in particles) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode); //прорисовка
			pictureBox1.Image = bitmap;
			Вычис();
		}

		void Button28Click(object sender, EventArgs e)
		{
			if (randomness)
			{
				for (int i = Convert.ToInt32(textBox18.Text); i > 0; i--)
				{
					int x = rnd.Next(0, pictureBox1.Width);
					int y = rnd.Next(0, pictureBox1.Height);
					particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, rnd.Next(-1, 2) * 10, rnd.Next(-1, 2) * 10, rnd.Next(-1, 2) * 10, Convert.ToDouble(textBox4.Text), 10, Convert.ToBoolean(rnd.Next(0, 2)), Convert.ToBoolean(rnd.Next(0, 2)), directionTime1, pen));
				}
			}
			if (!randomness)
			{
				for (int i = Convert.ToInt32(textBox18.Text); i > 0; i--)
				{
					int x = rnd.Next(0, pictureBox1.Width);
					int y = rnd.Next(0, pictureBox1.Height);
					particles.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 0, 0, 10, 10, Convert.ToDouble(textBox15.Text), Convert.ToDouble(textBox1.Text), Convert.ToDouble(textBox2.Text), Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, pen));
				}
			}
			gr.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			foreach (Particle p1 in particles) p1.Draw(gr, x, y, k, pictureBox1.Width, pictureBox1.Height, ColorMode); //прорисовка
			pictureBox1.Image = bitmap;
			Вычис();
		}
		private void button29_Click(object sender, EventArgs e) //к. остывание
		{
			cooling = !cooling;
			if (!cooling) button29.Text = "остывание: выкл";
			else button29.Text = "остывание: вкл";
		}

		//кнопки
		void Button01Click(object sender, EventArgs e) //нажатие на кнопку "очистить"
		{
			frame = 0;
			mode = 0;
			button4.Text = "добавление";
			gr2.Clear(Color.White);
			particles.Clear();
			gr2.FillRectangle(fon.Brush, 0, 0, pictureBox1.Width, pictureBox1.Height);
			gr.DrawImage(bitmap2, 0, 0);
			pictureBox1.Image = bitmap;
			Вычис();
			particles.Clear();
			clusters.Clear();
			x = 0;
			y = 0;
			k = 1;
			sk = 1;
			mul = 1;
			exp = -2;
			r = 15;
			trackingMode = false;
			Controls.Remove(this.button03);
		} //Button1Click() нажатие на кнопку "очистить"

		void Button02Click(object sender, EventArgs e) //нажатие на кнопку "пауза"
		{
			Button2ClicEvent = true;
		} //Button2Click() нажатие на кнопку "пауза"

		void Button03Click(object sender, EventArgs e) //нажатие на кнопку "удалить"
		{
			Controls.Remove(this.button03);
			for (bool i = true; i;)
			{
				i = false; int n = 0;
				foreach (Particle p in particles)
				{
					if (p.tracking)
					{
						particles.Remove(p);
						i = true;
						break;
					}
					n++;
				}
			}
		} //Button3Click() нажатие на кнопку "удалить"

        private void button04_Click(object sender, EventArgs e) //нажатие на кнопку "настройки симуляции"
		{
			label02.Visible = true;
			button08.Visible = false;
			button09.Visible = false;
			label03.Visible = false;
			textBox02.Visible = false;
			button010.Visible = false;
			button011.Visible = false;
			button013.Visible = false;
			button014.Visible = false;
		} //button4_Click() нажатие на кнопку "настройки симуляции"

        private void button05_Click(object sender, EventArgs e) //нажатие на кнопку "настройки добавления"
		{
			button09.Visible = true;
			button013.Visible = true;
			if (addMode)
			{
				Controls.SetChildIndex(textBox02, 0);
				label03.Visible = true;
				textBox02.Visible = true;
				button011.Visible = true;
			}
			label02.Visible = false;
			textBox01.Visible = false;
			button08.Visible = false;
			button010.Visible = false;
			button014.Visible = false;
		} //button5_Click() нажатие на кнопку "настройки добавления"

		private void button06_Click(object sender, EventArgs e) //нажатие на кнопку "настройки отображения"
		{
			button08.Visible = true;
			button010.Visible = true;
			button014.Visible = true;
			label02.Visible = false;
			textBox01.Visible = false;
			button09.Visible = false;
			label03.Visible = false;
			textBox02.Visible = false;
			button011.Visible = false;
			button013.Visible = false;
		} //button6_Click() нажатие на кнопку "настройки отображения"

		private void button07_Click(object sender, EventArgs e) //нажатие на кнопку "настройки"
		{
			menu = !menu;
			if (menu)
			{
				button07.Text = "скрыть";
				button04.Visible = true;
				button05.Visible = true;
				button06.Visible = true;
			}
			else
			{
				button07.Text = "настройки";
				button04.Visible = false;
				button05.Visible = false;
				button06.Visible = false;
				label02.Visible = false;
				textBox01.Visible = false;
				button08.Visible = false;
				button09.Visible = false;
				label03.Visible = false;
				textBox02.Visible = false;
				button010.Visible = false;
				button011.Visible = false;
				button013.Visible = false;
				button014.Visible = false;
			}
		} //button7_Click() нажатие на кнопку "настройки"

		private void button08_Click(object sender, EventArgs e) //нажатие на кнопку "режим отслеживания"
		{
			trackingMode = !trackingMode;
			if (trackingMode)
			{
				button08.Text = "режим отслеживания: скопления";
				foreach (Particle p in particles) if (p.tracking)
					{
						clusters.Add(new Particle(p.x, p.y, p.vX, p.vY, 30, 30, 0, 1, 0, Convert.ToDouble(textBox4.Text), 10, springiness, speedLight, directionTime1, new Pen(Color.FromArgb(0, 0, 0))));
					}
				foreach (Particle p in particles) p.tracking = false;
			}
			else { clusters.Clear(); button08.Text = "режим отслеживания: частицы"; }
		} //button8_Click() нажатие на кнопку "режим отслеживания"

		private void button09_Click(object sender, EventArgs e) //нажатие на кнопку "добавить"
		{
			addMode = !addMode;
			if (addMode)
			{
				Controls.SetChildIndex(textBox02, 6);
				label03.Visible = true;
				textBox02.Visible = true;
				button011.Visible = true;
				button09.Text = "добавить скопление";
				r = 15;
			}
			else
			{
				label03.Visible = false;
				textBox02.Visible = false;
				button011.Visible = false;
				button09.Text = "добавить частицу";
			}
		} //button9_Click() нажатие на кнопку "добавить"

		private void button010_Click(object sender, EventArgs e) //нажатие на кнопку "цветовой режим"
		{
			ColorMode += 1; if (ColorMode > 2) ColorMode = 0;
			if (ColorMode == 0) button010.Text = "цветовой режим заряды";
			if (ColorMode == 1) button010.Text = "цветовой режим цвет";
			if (ColorMode == 2) button010.Text = "цветовой режим температура";
		} //button10_Click() нажатие на кнопку "цветовой режим"

		private void button011_Click(object sender, EventArgs e) //нажатие на кнопку "цвет"
		{
			RndColorMode = !RndColorMode;
			if (RndColorMode) button011.Text = "цвет: разный";
			else button011.Text = "цвет: одинаковый";
		}

		private void button012_Click(object sender, EventArgs e) //нажатие на кнопку "центрировать"
		{
			double locX = 0, locY = 0, locVX = 0, locVY = 0, locX2 = 0, locY2 = 0, locVX2 = 0, locVY2 = 0, locM = 0;
			int n = 0;
			foreach (Particle p in particles) if (p.tracking) //расчёт импульса и массы выделеных частиц
			{
				locX += p.x * Math.Abs(p.mass); if (p.mass == 0) locX2 += p.x;
				locY += p.y * Math.Abs(p.mass); if (p.mass == 0) locY2 += p.y;
				locVX += p.vX * Math.Abs(p.mass); if (p.mass == 0) locVX2 += p.vX;
				locVY += p.vY * Math.Abs(p.mass); if (p.mass == 0) locVY2 += p.vY;
				locM += Math.Abs(p.mass);
				n++;
			}
			foreach (Particle c in clusters) //расчёт импульса и массы выделеных скоплений
			{
				locX += c.x * Math.Abs(c.mass); if (c.mass == 0) locX2 += c.x;
				locY += c.y * Math.Abs(c.mass);	if (c.mass == 0) locY2 += c.y;
				locVX += c.vX * Math.Abs(c.mass); if (c.mass == 0) locVX2 += c.vX;
				locVY += c.vY * Math.Abs(c.mass); if (c.mass == 0) locVY2 += c.vY;
				locM += Math.Abs(c.mass);
				n++;
			}
			if (n != 0) //обновление кординат камеры
			{
				if (locM != 0) { locX /= locM; locY /= locM; locVX /= locM; locVY /= locM; }
				else { locX = locX2 / n; locY = locY2 / n; locVX = locVX2 / n; locVY = locVY2 / n; }
			}
			/*double xx = 0, yy = 0, vX = 0, vY = 0, n = 0;
			foreach (Particle p in particles) if (p.tracking) //расчёт импульса и массы выделеных частиц
			{
				xx += p.x * p.mass;
				yy += p.y * p.mass;
				vX += p.vX * p.mass;
				vY += p.vY * p.mass;
				n += p.mass;
			}
			foreach (Particle c in clusters) //расчёт импульса и массы выделеных скоплений
			{
				xx += c.x * c.mass;
				yy += c.y * c.mass;
				vX += c.vX * c.mass;
				vY += c.vY * c.mass;
				n += c.mass;
			}
			if (n != 0)
			{
				xx /= n; yy /= n; vX /= n; vY /= n;
			}*/
			else
			{
				foreach (Particle p in particles) //расчёт импульса и массы всех частиц
				{
					locX += p.x * Math.Abs(p.mass); if (p.mass == 0) locX2 += p.x;
					locY += p.y * Math.Abs(p.mass); if (p.mass == 0) locY2 += p.y;
					locVX += p.vX * Math.Abs(p.mass); if (p.mass == 0) locVX2 += p.vX;
					locVY += p.vY * Math.Abs(p.mass); if (p.mass == 0) locVY2 += p.vY;
					locM += Math.Abs(p.mass);
					n++;
				}
				if (n != 0)
				{
					if (locM != 0) { locX /= locM; locY /= locM; locVX /= locM; locVY /= locM; }
					else { locX = locX2 / n; locY = locY2 / n; locVX = locVX2 / n; locVY = locVY2 / n; }
				}
			}
			foreach (Particle p in particles)
			{
				p.x -= locX;
				p.y -= locY;
				p.vX -= locVX;
				p.vY -= locVY;
			}
			foreach (Particle c in clusters)
			{
				c.x -= locX;
				c.y -= locY;
				c.vX -= locVX;
				c.vY -= locVY;
			}
			x = 0;
			y = 0;
		}

		private void button013_Click(object sender, EventArgs e) //нажатие на кнопку "скорости"
		{
			VilocityMode = !VilocityMode;
			if (VilocityMode) button013.Text = "со скоростью";
			else button013.Text = "без скорости";
		}

		private void button014_Click(object sender, EventArgs e) //нажатие на кнопку "выделения"
		{
			trackingVisible = !trackingVisible;
			if (trackingVisible) button014.Text = "скрыть выделения";
			else button014.Text = "показать выделения";
		}

		private void label02_Click(object sender, EventArgs e) //нажатие на label "скорость времени"
		{
			textBox01.Visible = !textBox01.Visible;
			Controls.SetChildIndex(textBox01, 0);
			if (textBox01.Visible) textBox01.Text = "" + Math.Pow(mul, 0.5);
			else
			{
				foreach (Particle p in particles) { p.vX *= Convert.ToDouble(textBox01.Text) / Math.Pow(mul, 0.5); p.vY *= Convert.ToDouble(textBox01.Text) / Math.Pow(mul, 0.5); }
				mul = Convert.ToDouble(textBox01.Text) * Convert.ToDouble(textBox01.Text);
			}
		} //label2_Click() нажатие на label "скорость времени"
	}
}