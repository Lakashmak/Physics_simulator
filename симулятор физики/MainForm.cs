using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace симулятор_физики
{
	public partial class MainForm : Form
	{
		Graphics gr;
		Bitmap bitmap;
		List<частица> list = new List<частица>();
		List<частица> imaginaryM = new List<частица>();
		List<частица> imaginaryC = new List<частица>();
		double maxSpeed = 10;
		double acceleration = 1;
		double timeAccel = 1;
		int minParticles = 0;
		int directionTime1 = 1;
		int directionTime2 = 1;
		int frame = 0;
		int frameRewind = 0;
		bool fixedness = false;
		bool mergerPossibility = true;
		bool relrase = false;
		bool throughputCharge = false;
		bool randomness = false;
		bool springiness = true;
		bool speedLight = false;
		bool pause = false;
		bool edges = false;
		bool fieds = false;
		bool rewind = false;
		bool gravity = true;
		bool electromagnetism = true;
		int mode = 0;
		int a = 0;
		Random rnd = new Random();
		Pen fon;
		public MainForm()
		{
			InitializeComponent();
			fon = new Pen(Color.FromArgb(16,0,0,0));
			bitmap = new Bitmap(pictureBox1.Width,pictureBox1.Height);
			gr = Graphics.FromImage(bitmap);
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			pictureBox1.Image = bitmap;
			timer1.Start();
			timer2.Start();
			//AddImag();
		}
		
		void Timer1Tick(object sender, EventArgs e) //таймер с паузой
		{
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in imaginaryM)
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			foreach(частица ч1 in imaginaryC)
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			if(timeAccel > 1)
			{
				for(int i=1 ; i < Convert.ToInt32(timeAccel) ; i++)
				{
					Расчёт();
				}
			}
			Расчёт();
			foreach(частица ч1 in list) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void Расчёт()
		{
			int a1 = a;
			foreach(частица ч1 in list)
			{
				ч1.speedX*=directionTime2*directionTime1;
				ч1.speedY*=directionTime2*directionTime1;
			}
			directionTime2 = directionTime1;
			frame+=directionTime2;
			foreach(частица ч1 in list) //расчёт взаимодействий
			{
				foreach(частица ч2 in list)
				{
					for(int i3 = 5, x = 0, y = 0; i3 > 0; i3--)
					{
						double R = Math.Pow(Math.Pow((ч1.x-ч2.x+x),2)+Math.Pow((ч1.y-ч2.y+y),2),1.0/2.0);
						if (R != 0)
						{
							if (gravity)
							{
								double а = (ч1.mass) / Math.Pow(R, 2);
								double ax = а * ((ч1.x - ч2.x + x) / R);
								double ay = а * ((ч1.y - ч2.y + y) / R);
								ч2.speedX += ax;
								ч2.speedY += ay;
							}
							if (electromagnetism && ч1.mass != 0 && ч2.mass != 0)
							{
								double а = -1 * (ч1.charge * ч2.charge) / Math.Pow(R, 2) / ч2.mass;
								double ax = а * ((ч1.x - ч2.x + x) / R);
								double ay = а * ((ч1.y - ч2.y + y) / R);
								ч2.speedX += ax;
								ч2.speedY += ay;
							}
						}
						if(!edges)
						{
							break;
						}
						if(i3 == 5)x = pictureBox1.Width;
						if(i3 == 4)x = -pictureBox1.Width;
						if(i3 == 3)
						{
							x = 0;
							y = pictureBox1.Height;
						}
						if(i3 == 2)y = -pictureBox1.Height;
					}
				}
			}
			for(int i4 = 0; i4 != 1; i4++) //проверка на edges
			{
				foreach(частица ч1 in list)
				{
					double Vec = Math.Pow(Math.Pow(ч1.speedX,2)+Math.Pow(ч1.speedY,2),1.0/2.0);
					if(!edges)
					{
						if(ч1.x < 5 || ч1.x > pictureBox1.Width-5)ч1.speedX*=-1;
						if(ч1.y < 5 || ч1.y > pictureBox1.Height-5)ч1.speedY*=-1;
						if(ч1.x < 5)ч1.x = 6;
						if(ч1.x > pictureBox1.Width-5)ч1.x = pictureBox1.Width-6;
						if(ч1.y < 5)ч1.y = 6;
						if(ч1.y > pictureBox1.Height-5)ч1.y = pictureBox1.Height-6;
					}
					if(edges)
					{
						if(ч1.x < 0)ч1.x = pictureBox1.Width;
						if(ч1.x > pictureBox1.Width)ч1.x = 0;
						if(ч1.y < 0)ч1.y = pictureBox1.Height;
						if(ч1.y > pictureBox1.Height)ч1.y = 0;
					}
					if(relrase && Вычис() <= 100) //выделение света
					{
						if(Vec > maxSpeed && !ч1.speedLight)
						{
							if(Vec != 0)
							{
								double Vx = ч1.speedX/Vec;
								double Vy = ч1.speedY/Vec;
								double Vmx = Vx*maxSpeed;
								double Vmy = Vy*maxSpeed;
								list.Add(new частица(gr,(ч1.x+5*Vx),(ч1.y+5*Vy),Vmx,Vmy,0,0,ч1.time,10,0,false,true,directionTime1));
								i4--;
								break;
							}
						}
					}
				}
				foreach(частица ч1 in list) //расчёт световых частиц
				{
					double Vec = Math.Pow(Math.Pow(ч1.speedX,2)+Math.Pow(ч1.speedY,2),1.0/2.0);
					if(ч1.speedLight)
					{
						if(Vec != 0)
						{
							ч1.energy-=Vec-maxSpeed;
							ч1.speedX=ч1.speedX/(Vec)*maxSpeed;
							ч1.speedY=ч1.speedY/(Vec)*maxSpeed;
						}
					}
				}
			}
			int i = 0;
			foreach(частица ч1 in list) //время вышло
			{
				if(ч1.time <= 0)
				{
					list.RemoveAt(i);
					break;
				}
				i++;
			}
			int i1 = 0;
			int i2 = 0;
			for(int i3 = 0 ; i3 == 0 ; i3++, i1 = 0, i2 = 0) //расчёт столкновений
			{
				foreach(частица ч1 in list)
				{
					foreach(частица ч2 in list)
					{
						for(int i4 = 5, x = 0, y = 0; i4 > 0; i4--)
						{
							double R = Math.Pow(Math.Pow((ч1.x-ч2.x+x),2)+Math.Pow((ч1.y-ч2.y+y),2),1.0/2.0);
							if(R != 0 && R < 27.5 && ч1.springiness && ч2.springiness && ч1.mass != 0 && ч2.mass != 0)
							{
								double Fq = 0;
								Fq = -16*ч1.mass/Math.Pow(R,3);
								double Fx = Fq * ((ч1.x-ч2.x+x)/R);
								double Fy = Fq * ((ч1.y-ч2.y+y)/R);
								ч2.speedX+=Fx;
								ч2.speedY+=Fy;
								if(R<27.5)
								{
									if(directionTime1 == 1)
									{
										double ckrX1 = ч1.speedX*(2*R*R+1+ч2.speedX*ч2.mass/ч1.speedX/ч1.mass)/(2*R*R+2);
										double ckrX2 = ч2.speedX*(2*R*R+1+ч1.speedX*ч1.mass/ч2.speedX/ч2.mass)/(2*R*R+2);
										double ckrY1 = ч1.speedY*(2*R*R+1+ч2.speedY*ч2.mass/ч1.speedY/ч1.mass)/(2*R*R+2);
										double ckrY2 = ч2.speedY*(2*R*R+1+ч1.speedY*ч1.mass/ч2.speedY/ч2.mass)/(2*R*R+2);
										ч2.speedX = ckrX2;
										ч2.speedY = ckrY2;
										ч1.speedX = ckrX1;
										ч1.speedY = ckrY1;
									}
									if(directionTime1 == -1)
									{
										double ckrX1 = ч1.speedX*(2*R*R+2-ч2.speedX*ч2.mass/ч1.speedX/ч1.mass)/(2*R*R+1);
										double ckrX2 = ч2.speedX*(2*R*R+2-ч1.speedX*ч1.mass/ч2.speedX/ч2.mass)/(2*R*R+1);
										double ckrY1 = ч1.speedY*(2*R*R+2-ч2.speedY*ч2.mass/ч1.speedY/ч1.mass)/(2*R*R+1);
										double ckrY2 = ч2.speedY*(2*R*R+2-ч1.speedY*ч1.mass/ч2.speedY/ч2.mass)/(2*R*R+1);
										ч2.speedX = ckrX2;
										ч2.speedY = ckrY2;
										ч1.speedX = ckrX1;
										ч1.speedY = ckrY1;
									}
								}
							}
							if(R < 10 && i1 != i2 && ч1.diameter == 10 && ч2.diameter == 10)
							{
								/*if(ч1.springiness && ч2.springiness)
								{
									if(ч1.mass != 0 || ч2.mass != 0) //расчёт импульсов
									{
										ч1.speedX = (ч1.speedX*ч1.mass+ч2.speedX*ч2.mass)/(ч1.mass+ч2.mass);
										ч1.speedY = (ч1.speedY*ч1.mass+ч2.speedY*ч2.mass)/(ч1.mass+ч2.mass);
										ч2.speedX = ч1.speedX;
										ч2.speedY = ч1.speedY;
									}
									if(ч1.mass == 0 && ч2.mass == 0)
									{
										ч1.speedX = (ч1.speedX+ч2.speedX)/2;
										ч1.speedY = (ч1.speedY+ч2.speedY)/2;
										ч2.speedX = ч1.speedX;
										ч2.speedY = ч1.speedY;
									}
									double Rx = (ч1.x-ч2.x+x)/R; //нахождение положения
									double Ry = (ч1.y-ч2.y+y)/R;
									double xC = (ч1.x+ч2.x+x)/2;
									double yC = (ч1.y+ч2.y+y)/2;
									ч1.x=xC+ 5*Rx-x;
									ч1.y=yC+ 5*Ry-y;
									ч2.x=xC- 5*Rx;
									ч2.y=yC- 5*Ry;
								}*/
								if(throughputCharge) //передача chargeа
								{
									ч1.charge = (ч1.charge + ч2.charge)/2;
									ч2.charge = ч1.charge;
									ч1.ColorDef();
									ч2.ColorDef();
								}
							}
							if(!edges)
							{
								break;
							}
							if(i4 == 5)x = pictureBox1.Width;
							if(i4 == 4)x = -pictureBox1.Width;
							if(i4 == 3)
							{
								x = 0;
								y = pictureBox1.Height;
							}
							if(i4 == 2)y = -pictureBox1.Height;
						}
						i2++;
					}
					i1++;
					i2 = 0;
				}
				i1 = 0;
				i2 = 0;
				if(mergerPossibility) //расчёт поглощений
				{
					foreach(частица ч1 in list)
					{
						foreach(частица ч2 in list)
						{
							double R = Math.Pow(Math.Pow((ч1.x-ч2.x),2)+Math.Pow((ч1.y-ч2.y),2),1.0/2.0);
							double Vec = Math.Pow(Math.Pow(ч1.speedX,2)+Math.Pow(ч1.speedY,2),1.0/2.0);
							double Vx = ч1.speedX/Vec;
							double Vy = ч1.speedY/Vec;
							double Vec2 = Math.Pow(Math.Pow(ч2.speedX,2)+Math.Pow(ч2.speedY,2),1.0/2.0);
							double Vx2 = ч2.speedX/Vec2;
							double Vy2 = ч2.speedY/Vec2;
							if(R < (Math.Pow(Math.Pow(ч1.diameter-ч2.diameter,2),0.5)+3.5) && i1 != i2 && ч1.diameter == 10 && ч2.diameter == 10)
							{
								if(!ч1.speedLight || !ч2.speedLight)
								{
									if(!ч1.speedLight && !ч2.speedLight)
									{
										if(ч1.mass != 0 || ч2.mass != 0)
										{
											ч1.speedX = (ч1.speedX*ч1.mass+ч2.speedX*ч2.mass)/(ч1.mass+ч2.mass);
											ч1.speedY = (ч1.speedY*ч1.mass+ч2.speedY*ч2.mass)/(ч1.mass+ч2.mass);
											ч2.speedX = ч1.speedX;
											ч2.speedY = ч1.speedY;
										}
										if(ч1.mass == 0 && ч2.mass == 0)
										{
											ч1.speedX = (ч1.speedX+ч2.speedX)/2;
											ч1.speedY = (ч1.speedY+ч2.speedY)/2;
											ч2.speedX = ч1.speedX;
											ч2.speedY = ч1.speedY;
										}
										if (ч1.mass >= ч2.mass) list.Add(new частица(gr,(ч1.x+ч2.x)/2,(ч1.y+ч2.y)/2,ч1.speedX,ч1.speedY,ч1.mass+ч2.mass,ч1.charge+ч2.charge,(ч1.time+ч2.time)/2,10,ч1.springiness,false,directionTime1));
										if (ч1.mass < ч2.mass) list.Add(new частица(gr,(ч1.x+ч2.x)/2,(ч1.y+ч2.y)/2,ч1.speedX,ч1.speedY,ч1.mass+ч2.mass,ч1.charge+ч2.charge,(ч1.time+ч2.time)/2,10,ч2.springiness,false,directionTime1));
									}
									if(ч1.speedLight)
									{
										list.Add(new частица(gr,(ч1.x+ч2.x)/2,(ч1.y+ч2.y)/2,(ч1.energy*Vx+ч2.speedX)/2,(ч1.energy*Vy+ч2.speedY)/2,ч1.mass+ч2.mass,ч1.charge+ч2.charge,(ч1.time+ч2.time)/2,10,ч2.springiness,ч2.speedLight,directionTime1));
									}
									if(ч2.speedLight)
									{
										list.Add(new частица(gr,(ч1.x+ч2.x)/2,(ч1.y+ч2.y)/2,(ч1.speedX+ч2.energy*Vx2)/2,(ч1.speedY+ч2.energy*Vy2)/2,ч1.mass+ч2.mass,ч1.charge+ч2.charge,(ч1.time+ч2.time)/2,10,ч1.springiness,ч1.speedLight,directionTime1));
									}
									i3--;
									break;
								}
							}
							i2++;
						}
						if(i3 == -1)
						{
							break;
						}
						i1++;
						i2 = 0;
					}
				}
				if(i3 == -1)
				{
					list.RemoveAt(i2);
					list.RemoveAt(i1);
				}
			}
			foreach(частица ч1 in list) //прорисовка
			{
				ч1.Move(maxSpeed,acceleration);
			}
			if(rewind && frame == frameRewind)
			{
				pause = true;
				button8.Text = "запустить";
				timer1.Stop();
			}
			if(directionTime1 == 1 && rewind && frameRewind < frame && a1==0)
			{
				directionTime1 = -1;
				button20.Text = "directionTime1 назад";
				timeAccel = 1;
				textBox14.Text=""+1;
				timer1.Interval=1;
			}
			if(directionTime1 == -1 && rewind && frameRewind > frame && a1==0)
			{
				directionTime1 = 1;
				button20.Text = "directionTime1 вперёд";
				timeAccel = 1;
				textBox14.Text=""+1;
				timer1.Interval=1;
			}
			if(a==a1)a=0;
		}
		
		void PictureBox1MouseClick(object sender, MouseEventArgs e)
		{
			if(mode == 0)
			{
				if(e.Button == System.Windows.Forms.MouseButtons.Right || e.Button == System.Windows.Forms.MouseButtons.Left || e.Button == System.Windows.Forms.MouseButtons.Middle)
				{
					Add(e.Location);
				}
			}
			if(mode == 1)
			{
				if(e.Button == System.Windows.Forms.MouseButtons.Right || e.Button == System.Windows.Forms.MouseButtons.Left || e.Button == System.Windows.Forms.MouseButtons.Middle)
				{
					Del(e.Location);
				}
			}
			if(mode == 2)
			{
				if(e.Button == System.Windows.Forms.MouseButtons.Right || e.Button == System.Windows.Forms.MouseButtons.Left || e.Button == System.Windows.Forms.MouseButtons.Middle)
				{
					Per(e.Location);
				}
			}
		}
		
		void Per(PointF pos) //перетаскивание частицы
		{
			double R1 = -1;
			double R2 = 0;
			int i = 0;
			int a = -1;
			foreach(частица ч1 in list)
			{
				R2 = Math.Pow(Math.Pow((ч1.x-pos.X),2)+Math.Pow((ч1.y-pos.Y),2),1.0/2.0);
				if(R1 > R2 || R1 == -1)
				{
					R1 = R2;
					a = i;
				}
				i++;
			}
			if(a != -1)
			{
				list[a].x = pos.X;
				list[a].y = pos.Y;
			}
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in list) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
		}
		
		void Add(PointF pos) //добавление частицы
		{
			if(!fixedness)
			{
				list.Add(new частица(gr,pos.X,pos.Y,0,0,Convert.ToDouble(textBox1.Text),Convert.ToDouble(textBox2.Text),Convert.ToDouble(textBox4.Text),10,springiness,speedLight,directionTime1));
			}
			if(fixedness)
			{
				list.Add(new частица(gr,pos.X,pos.Y,0,0,Convert.ToDouble(textBox1.Text),Convert.ToDouble(textBox2.Text),Convert.ToDouble(textBox4.Text),2,springiness,speedLight,directionTime1));
			}
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in list) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void Del(PointF pos) //удаление частицы
		{
			double R1 = -1;
			double R2 = 0;
			int i = 0;
			int a = -1;
			foreach(частица ч1 in list)
			{
				R2 = Math.Pow(Math.Pow((ч1.x-pos.X),2)+Math.Pow((ч1.y-pos.Y),2),1.0/2.0);
				if(R1 > R2 || R1 == -1)
				{
					R1 = R2;
					a = i;
				}
				i++;
			}
			if(a != -1)
			{
				list.RemoveAt(a);
			}
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in list) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
			
		}
		
		void Button1Click(object sender, EventArgs e) //к. максимальная скорость
		{
			maxSpeed = Convert.ToDouble(textBox3.Text);
		}
		
		void Button2Click(object sender, EventArgs e) //очистка
		{
			frame=0;
			gr.Clear(Color.White);
			list.Clear();
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void Button3Click(object sender, EventArgs e) //к. закреплена
		{
			int i = 0;
			if(fixedness == true)
			{
				fixedness = false;
				button3.Text = "не закреплена";
				i = 1;
			}
			if(fixedness == false && i == 0)
			{
				fixedness = true;
				button3.Text = "закреплена";
			}
		}
		
		void Button4Click(object sender, EventArgs e) //режим нажатия
		{
			int i = 0;
			if(mode == 0)
			{
				mode = 1;
				button4.Text = "удалить";
				i = 1;
			}
			if(mode == 1 && i == 0)
			{
				mode = 2;
				button4.Text = "переместить";
				i = 1;
			}
			if(mode == 2 && i == 0)
			{
				mode = 0;
				button4.Text = "добавить";
			}
		}
		
		void Button5Click(object sender, EventArgs e) //замена
		{
			foreach(частица ч1 in list)
			{
				if(ч1.mass >= Convert.ToDouble(textBox5.Text) && ч1.mass <= Convert.ToDouble(textBox6.Text))
				{
					if(ч1.charge >= Convert.ToDouble(textBox7.Text) && ч1.charge <= Convert.ToDouble(textBox8.Text))
					{
						if(ч1.time >= Convert.ToDouble(textBox9.Text) && ч1.time <= Convert.ToDouble(textBox10.Text))
						{
							ч1.mass = Convert.ToDouble(textBox1.Text);
							ч1.charge = Convert.ToDouble(textBox2.Text);
							ч1.time = Convert.ToInt32(textBox4.Text);
							ч1.ColorDef();
						}
					}
				}
			}
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in list) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		int Вычис() //вычесление данных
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
			double Pсм = 0;
			double V = 0;
			double P = 0;
			double Po = 0;
			double Px = 0;
			double Py = 0;
			double Pmax = 0;
			double Pmin = -1;
			int i = 0;
			foreach(частица ч1 in list) //расчёт
			{
				V = Math.Pow(Math.Pow(ч1.speedX,2)+Math.Pow(ч1.speedY,2),1.0/2.0);
				P = V * ч1.mass;
				Pсм += P;
				Px += ч1.speedX * ч1.mass;
				Py += ч1.speedY * ч1.mass;
				Мо += ч1.mass;
				Зо += ч1.charge;
				if(ч1.charge > Зпо || i == 0)Зmax = ч1.charge;
				if(ч1.charge < Зот || i == 0)Зmin = ч1.charge;
				if(ч1.mass > Мax || i == 0)Мax = ч1.mass;
				if(ч1.mass < Мin || i == 0)Мin = ч1.mass;
				if(ч1.charge > 0)Зпо += ч1.charge;
				if(ч1.charge < 0)Зот += ч1.charge;
				if(ч1.mass > 0)Мпо += ч1.mass;
				if(ч1.mass < 0)Мот += ч1.mass;
				if(P > Pmax)Pmax = P;
				if(P < Pmin || Pmin == -1)Pmin = P;
				i++;
			}
			Po = Math.Pow(Math.Pow(Px, 2) + Math.Pow(Py, 2), 1.0 / 2.0);
			label12.Text = "частиц: "+ i; //вывод
			if(i == 0)i = 1;
			if(Pmin == -1)Pmin = 0;
			Мср = Мо/i;
			Зср = Зо/i;
			label15.Text = "Кадр: "+frame;
			label10.Text = "МАССА\nобщая: "+ Мо +"\nсредняя: "+ Мср +"\nмаксимальная: "+ Мax +"\nминимальная: "+ Мin +"\nположительная: "+ Мпо +"\nотрицательная: "+ Мот;
			label11.Text = "ЗАРЯД\nобщий: "+ Зо +"\nсредний: "+ Зср +"\nмаксимальный: "+ Зmax +"\nминимальный: "+ Зmin +"\nположительный: "+ Зпо +"\nотрицательный: "+ Зот;
			label13.Text = "ИМПУЛЬС\nобщий: " + Po + "\nсумма модулей: " + Pсм +"\nсреднее модулей: "+ Pсм/i +"\nмаксимальный: "+ Pmax +"\nминимальный: "+ Pmin;
			return i;
		}
		
		void Button6Click(object sender, EventArgs e) //к. обеденять
		{
			int i = 0;
			if(mergerPossibility == true)
			{
				mergerPossibility = false;
				button6.Text = "не объединять";
				i = 1;
			}
			if(mergerPossibility == false && i == 0)
			{
				mergerPossibility = true;
				button6.Text = "объединять";
			}
		}
		
		void Button7Click(object sender, EventArgs e) //к. выделять
		{
			int i = 0;
			if(relrase == true)
			{
				relrase = false;
				button7.Text = "не выделять";
				i = 1;
			}
			if(relrase == false && i == 0)
			{
				relrase = true;
				button7.Text = "выделять";
			}
		}
		
		void Button8Click(object sender, EventArgs e) //к. pause
		{
			rewind = false;
			int i = 0;
			if(pause == true)
			{
				pause = false;
				button8.Text = "пауза";
				timer1.Start();
				i = 1;
			}
			if(pause == false && i == 0)
			{
				pause = true;
				button8.Text = "запустить";
				timer1.Stop();
			}
		}
		
		void Button9Click(object sender, EventArgs e) //к. передовать заряд
		{
			int i = 0;
			if(throughputCharge == true)
			{
				throughputCharge = false;
				button9.Text = "хранить заряд";
				i = 1;
			}
			if(throughputCharge == false && i == 0)
			{
				throughputCharge = true;
				button9.Text = "передавать заряд";
			}
		}
		
		void Button10Click(object sender, EventArgs e) //к. рандомный спавн
		{
			if(randomness)
			{
				for(int i = rnd.Next(1,11); i > 0; i--)
				{
					int x = rnd.Next(0,pictureBox1.Width);
					int y = rnd.Next(0,pictureBox1.Height);
					list.Add(new частица(gr,x,y,0,0,rnd.Next(-1,2)*10,rnd.Next(-1,2)*10,Convert.ToDouble(textBox4.Text),10,Convert.ToBoolean(rnd.Next(0,2)),Convert.ToBoolean(rnd.Next(0,2)),directionTime1));
				}
			}
			if(!randomness)
			{
				for(int i = rnd.Next(1,11); i > 0; i--)
				{
					int x = rnd.Next(0,pictureBox1.Width);
					int y = rnd.Next(0,pictureBox1.Height);
					list.Add(new частица(gr,x,y,0,0,Convert.ToDouble(textBox1.Text),Convert.ToDouble(textBox2.Text),Convert.ToDouble(textBox4.Text),10,springiness,speedLight,directionTime1));
				}
			}
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in list) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void PictureBox1MouseMove(object sender, MouseEventArgs e) // перетаскивание
		{
			if(mode == 2)
			{
				if(e.Button == System.Windows.Forms.MouseButtons.Right || e.Button == System.Windows.Forms.MouseButtons.Left || e.Button == System.Windows.Forms.MouseButtons.Middle)
				{
					Per(e.Location);
				}
			}
		}
		
		void Button11Click(object sender, EventArgs e) //к. обнулить всё
		{
			double Мо = 0;
			double Зо = 0;
			foreach(частица ч1 in list)
			{
				Мо-=ч1.mass;
				Зо-=ч1.charge;
			}
			int x = rnd.Next(0,pictureBox1.Width);
			int y = rnd.Next(0,pictureBox1.Height);
			list.Add(new частица(gr,x,y,0,0,Мо,Зо,Convert.ToDouble(textBox4.Text),10,springiness,speedLight,directionTime1));
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in list) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void Button12Click(object sender, EventArgs e) //к. отоброжать поля
		{
			int i = 0;
			if(fieds == true)
			{
				fieds = false;
				timer1.Interval = 1;
				imaginaryM.Clear();
				imaginaryC.Clear();
				i = 1;
			}
			if(fieds == false && i == 0)
			{
				fieds = true;
				timer1.Interval = 1;
				AddImag();
			}
		}
		
		void Button13Click(object sender, EventArgs e) //к. минимум частиц
		{
			minParticles = Convert.ToInt32(textBox11.Text);
		}
		
		void Button14Click(object sender, EventArgs e) //к. определённые/рандомные
		{
			int i = 0;
			if(randomness == true)
			{
				randomness = false;
				button14.Text = "определённые";
				i = 1;
			}
			if(randomness == false && i == 0)
			{
				randomness = true;
				button14.Text = "рандомные";
			}
		}
		
		void Button15Click(object sender, EventArgs e) //режим краёв
		{
			int i = 0;
			if(edges == true)
			{
				edges = false;
				button15.Text = "края: отражать";
				i = 1;
			}
			if(edges == false && i == 0)
			{
				edges = true;
				button15.Text = "края: пропускать";
			}
		}
		
		void Button16Click(object sender, EventArgs e) //к. упругая
		{
			int i = 0;
			if(springiness == true)
			{
				springiness = false;
				button16.Text = "не упругая";
				i = 1;
			}
			if(springiness == false && i == 0)
			{
				springiness = true;
				button16.Text = "упругая";
			}
		}
		
		void Button17Click(object sender, EventArgs e) //к. световая
		{
			int i = 0;
			if(speedLight == true)
			{
				speedLight = false;
				button17.Text = "не световая";
				i = 1;
			}
			if(speedLight == false && i == 0)
			{
				speedLight = true;
				button17.Text = "световая";
			}
		}
		
		void Button18Click(object sender, EventArgs e) //к. обнулить массу
		{
			double Мо = 0;
			foreach(частица ч1 in list)
			{
				Мо-=ч1.mass;
			}
			int x = rnd.Next(0,pictureBox1.Width);
			int y = rnd.Next(0,pictureBox1.Height);
			list.Add(new частица(gr,x,y,0,0,Мо,0,Convert.ToDouble(textBox4.Text),10,springiness,speedLight,directionTime1));
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in list)
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void Button19Click(object sender, EventArgs e) //к. обнулить заряд
		{
			double Зо = 0;
			foreach(частица ч1 in list)
			{
				Зо-=ч1.charge;
			}
			int x = rnd.Next(0,pictureBox1.Width);
			int y = rnd.Next(0,pictureBox1.Height);
			list.Add(new частица(gr,x,y,0,0,0,Зо,Convert.ToDouble(textBox4.Text),10,springiness,speedLight,directionTime1));
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in list)
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void Button20Click(object sender, EventArgs e) //течение времени
		{
			int i = 0;
			if(directionTime1 == 1)
			{
				directionTime1 = -1;
				button20.Text = "время назад";
				i = 1;
			}
			if(directionTime1 == -1 && i == 0)
			{
				directionTime1 = 1;
				button20.Text = "время вперёд";
			}
		}
		void AddImag() //заполнение полей
		{
			for(int a = 100; a > 0 ; a--)
			{
				int x = rnd.Next(0,pictureBox1.Width);
				int y = rnd.Next(0,pictureBox1.Height);
				imaginaryC.Add(new частица(gr,x,y,0,0,1,2*(rnd.Next(0,2)-0.5),0,5,false,false,directionTime1));
				x = rnd.Next(0,pictureBox1.Width);
				y = rnd.Next(0,pictureBox1.Height);
				imaginaryM.Add(new частица(gr,x,y,0,0,1,0,0,5,false,false,directionTime1));
			}
		}
		void Timer2Tick(object sender, EventArgs e) //таймер без паузы
		{
			int i = 0;
			for(int i1 = 0; i1 < 1; i1++)
			{
				gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
				foreach(частица ч1 in list)
				{
					foreach (частица ч2 in imaginaryM) //расчёт прорисовки гравитационного fieds
					{
						int x = rnd.Next(0,pictureBox1.Width);
						int y = rnd.Next(0,pictureBox1.Height);
						for(int i3 = 5, x1 = 0, y1 = 0; i3 > 0; i3--)
						{
							double R = Math.Pow(Math.Pow((ч1.x-ч2.x+x1),2)+Math.Pow((ч1.y-ч2.y+y1),2),1.0/2.0);
							if(R != 0 && gravity)
							{
								double a = (ч1.mass) / Math.Pow(R, 2);
								double ax = a * ((ч1.x - ч2.x + x1) / R);
								double ay = a * ((ч1.y - ч2.y + y1) / R);
								ч2.speedX += ax * 10000;
								ч2.speedY += ay * 10000;
							}
							if(!edges)
							{
								break;
							}
							if(i3 == 5)x1 = pictureBox1.Width;
							if(i3 == 4)x1 = -pictureBox1.Width;
							if(i3 == 3)
							{
								x1 = 0;
								y1 = pictureBox1.Height;
							}
							if(i3 == 2)y1 = -pictureBox1.Height;
							if(R < 15)
							{
								ч2.x=x;
								ч2.y=y;
								ч2.speedX=0;
								ч2.speedY=0;
							}
						}
					}
					foreach(частица ч2 in imaginaryC) //расчёт прорисовки электрического поля
					{
						int x = rnd.Next(0,pictureBox1.Width);
						int y = rnd.Next(0,pictureBox1.Height);
						for(int i3 = 5, x1 = 0, y1 = 0; i3 > 0; i3--)
						{
							double R = Math.Pow(Math.Pow((ч1.x-ч2.x+x1),2)+Math.Pow((ч1.y-ч2.y+y1),2),1.0/2.0);
							if(R != 0 && electromagnetism)
							{
								double a = -1 * (ч1.charge * ч2.charge) / Math.Pow(R, 2) / ч2.mass;
								double ax = a * ((ч1.x - ч2.x + x1) / R);
								double ay = a * ((ч1.y - ч2.y + y1) / R);
								ч2.speedX += ax * 5000;
								ч2.speedY += ay * 5000;
							}
							if(!edges)
							{
								break;
							}
							if(i3 == 5)x1 = pictureBox1.Width;
							if(i3 == 4)x1 = -pictureBox1.Width;
							if(i3 == 3)
							{
								x1 = 0;
								y1 = pictureBox1.Height;
							}
							if(i3 == 2)y1 = -pictureBox1.Height;
							if(R < 15)
							{
								ч2.x=x;
								ч2.y=y;
								ч2.speedX=0;
								ч2.speedY=0;
							}
						}
					}
				}
				foreach(частица ч1 in imaginaryM) //телепортация гравифонов
				{
					int x = rnd.Next(0,pictureBox1.Width);
					int y = rnd.Next(0,pictureBox1.Height);
					if(ч1.x < 5 || ч1.x > pictureBox1.Width-5 || ч1.y < 5 || ч1.y > pictureBox1.Height-5 || ч1.d == 2)
					{
						ч1.x=x;
						ч1.y=y;
						ч1.speedX=0;
						ч1.speedY=0;
					}
					ч1.Move(maxSpeed, acceleration);
					ч1.Draw(pictureBox1.Height, pictureBox1.Width);
				}
				foreach(частица ч1 in imaginaryC) //телепортация фотэлонов
				{
					int x = rnd.Next(0,pictureBox1.Width);
					int y = rnd.Next(0,pictureBox1.Height);
					if (ч1.x < 5 || ч1.x > pictureBox1.Width - 5 || ч1.y < 5 || ч1.y > pictureBox1.Height - 5 || ч1.d == 2)
					{
						ч1.x = x;
						ч1.y = y;
						ч1.speedX = 0;
						ч1.speedY = 0;
					}
					ч1.Move(maxSpeed, acceleration);
					ч1.Draw(pictureBox1.Height, pictureBox1.Width);
				}
				foreach(частица ч1 in list) //автодобовление частиц
				{
					i++;
				}
				if(i < minParticles)
				{
					if(randomness) //если рандомные
					{
						int i8 = rnd.Next(0,10);
						if(i8 == 0) //автообнуление
						{
							double Мо = 0;
							double Зо = 0;
							foreach(частица ч1 in list)
							{
								Мо-=ч1.mass;
								Зо-=ч1.charge;
							}
							int x = rnd.Next(0,pictureBox1.Width);
							int y = rnd.Next(0,pictureBox1.Height);
							list.Add(new частица(gr,x,y,0,0,Мо,Зо,Convert.ToDouble(textBox4.Text),10,springiness,speedLight,directionTime1));
						}
						if(i8 != 0)
						{
							int x = rnd.Next(0,pictureBox1.Width);
							int y = rnd.Next(0,pictureBox1.Height);
							list.Add(new частица(gr,x,y,0,0,rnd.Next(-1,2)*10,rnd.Next(-1,2)*10,Convert.ToDouble(textBox4.Text),10,springiness,speedLight,directionTime1));
						}
					}
					if(!randomness) //если определённые
					{
						int x = rnd.Next(0,pictureBox1.Width);
						int y = rnd.Next(0,pictureBox1.Height);
						list.Add(new частица(gr,x,y,0,0,Convert.ToDouble(textBox1.Text),Convert.ToDouble(textBox2.Text),Convert.ToDouble(textBox4.Text),10,springiness,speedLight,directionTime1));
					}
				}
				foreach(частица ч1 in list) //прорисовка
				{
					ч1.Draw(pictureBox1.Height,pictureBox1.Width);
				}
				pictureBox1.Image = bitmap;
				Вычис();
			}
		}
		
		
		void Button22Click(object sender, EventArgs e) //к. ускорение
		{
			acceleration=Convert.ToDouble(textBox12.Text);
		}
		void Button21Click(object sender, EventArgs e) //к. отмотать
		{
			a=1;
			rewind = true;
			frameRewind = Convert.ToInt32(textBox13.Text);
			if(frameRewind < frame)
			{
				directionTime1 = -1;
				button20.Text = "время назад";
				pause = false;
				button8.Text = "пауза";
				timer1.Start();
			}
			if(frameRewind > frame)
			{
				directionTime1 = 1;
				button20.Text = "время вперёд";
				pause = false;
				button8.Text = "пауза";
				timer1.Start();
			}
			if(frameRewind == frame)
			{
				pause = true;
				button8.Text = "запустить";
				timer1.Stop();
			}
		}
		void Button23Click(object sender, EventArgs e) //к. ускорение времени
		{
			timeAccel = Convert.ToDouble(textBox14.Text);
			if(timeAccel < 1)
			{
				timer1.Interval=Convert.ToInt32(1/timeAccel);
				textBox14.Text=""+(1/Convert.ToDouble(Convert.ToInt32(1/timeAccel)));
			}
			else
			{
				textBox14.Text=""+Convert.ToInt32(timeAccel);
				timer1.Interval=1;
			}
		}
		void button24_Click(object sender, EventArgs e) //к. гравитация
		{
			int i = 0;
			if (gravity == true)
			{
				gravity = false;
				button24.Text = "грав-ация: выкл";
				i = 1;
			}
			if (gravity == false && i == 0)
			{
				gravity = true;
				button24.Text = "гравитация: вкл";
			}
		}
		void button25_Click(object sender, EventArgs e) //к. электромагнетизм
		{
			int i = 0;
			if (electromagnetism == true)
			{
				electromagnetism = false;
				button25.Text = "элек-тизм: выкл";
				i = 1;
			}
			if (electromagnetism == false && i == 0)
			{
				electromagnetism = true;
				button25.Text = "элект-тизм: вкл";
			}
		}
	}
}

