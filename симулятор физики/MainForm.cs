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
		List<частица> список = new List<частица>();
		List<частица> мнимыеМ = new List<частица>();
		List<частица> мнимыеЗ = new List<частица>();
		double макскорость = 10;
		double ускорение = 1;
		double усквремя = 1;
		int минчаст = 0;
		int время = 1;
		int времяизм = 1;
		int кадр = 0;
		int перкадр = 0;
		bool закреплённость = false;
		bool объединяемость = true;
		bool выделяемость = false;
		bool разрежаемость = false;
		bool рандомнасть = false;
		bool упругость = true;
		bool скоросветность = false;
		bool пауза = false;
		bool края = false;
		bool поля = false;
		bool перемотка = false;
		bool гравитация = true;
		bool электромагнитизм = true;
		int режим = 0;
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
			//AddMinm();
		}
		
		void Timer1Tick(object sender, EventArgs e) //таймер с паузой
		{
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in мнимыеМ)
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			foreach(частица ч1 in мнимыеЗ)
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			if(усквремя > 1)
			{
				for(int i=1 ; i < Convert.ToInt32(усквремя) ; i++)
				{
					Расчёт();
				}
			}
			Расчёт();
			foreach(частица ч1 in список) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void Расчёт()
		{
			int a1 = a;
			foreach(частица ч1 in список)
			{
				ч1.скоростьX*=времяизм*время;
				ч1.скоростьY*=времяизм*время;
			}
			времяизм = время;
			кадр+=времяизм;
			foreach(частица ч1 in список) //расчёт взаимодействий
			{
				foreach(частица ч2 in список)
				{
					for(int i3 = 5, x = 0, y = 0; i3 > 0; i3--)
					{
						double R = Math.Pow(Math.Pow((ч1.x-ч2.x+x),2)+Math.Pow((ч1.y-ч2.y+y),2),1.0/2.0);
						if (R != 0)
						{
							if (гравитация)
							{
								double а = (ч1.масса) / Math.Pow(R, 2);
								double ax = а * ((ч1.x - ч2.x + x) / R);
								double ay = а * ((ч1.y - ч2.y + y) / R);
								ч2.скоростьX += ax;
								ч2.скоростьY += ay;
							}
							if (электромагнитизм && ч1.масса != 0 && ч2.масса != 0)
							{
								double а = -1 * (ч1.заряд * ч2.заряд) / Math.Pow(R, 2) / ч2.масса;
								double ax = а * ((ч1.x - ч2.x + x) / R);
								double ay = а * ((ч1.y - ч2.y + y) / R);
								ч2.скоростьX += ax;
								ч2.скоростьY += ay;
							}
						}
						if(!края)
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
			for(int i4 = 0; i4 != 1; i4++) //проверка на края
			{
				foreach(частица ч1 in список)
				{
					double Vec = Math.Pow(Math.Pow(ч1.скоростьX,2)+Math.Pow(ч1.скоростьY,2),1.0/2.0);
					if(!края)
					{
						if(ч1.x < 5 || ч1.x > pictureBox1.Width-5)ч1.скоростьX*=-1;
						if(ч1.y < 5 || ч1.y > pictureBox1.Height-5)ч1.скоростьY*=-1;
						if(ч1.x < 5)ч1.x = 6;
						if(ч1.x > pictureBox1.Width-5)ч1.x = pictureBox1.Width-6;
						if(ч1.y < 5)ч1.y = 6;
						if(ч1.y > pictureBox1.Height-5)ч1.y = pictureBox1.Height-6;
					}
					if(края)
					{
						if(ч1.x < 0)ч1.x = pictureBox1.Width;
						if(ч1.x > pictureBox1.Width)ч1.x = 0;
						if(ч1.y < 0)ч1.y = pictureBox1.Height;
						if(ч1.y > pictureBox1.Height)ч1.y = 0;
					}
					if(выделяемость && Вычис() <= 100) //выделение света
					{
						if(Vec > макскорость && !ч1.скоросветность)
						{
							if(Vec != 0)
							{
								double Vx = ч1.скоростьX/Vec;
								double Vy = ч1.скоростьY/Vec;
								double Vmx = Vx*макскорость;
								double Vmy = Vy*макскорость;
								список.Add(new частица(gr,(ч1.x+5*Vx),(ч1.y+5*Vy),Vmx,Vmy,0,0,ч1.время,10,0,false,true,время));
								i4--;
								break;
							}
						}
					}
				}
				foreach(частица ч1 in список) //расчёт световых частиц
				{
					double Vec = Math.Pow(Math.Pow(ч1.скоростьX,2)+Math.Pow(ч1.скоростьY,2),1.0/2.0);
					if(ч1.скоросветность)
					{
						if(Vec != 0)
						{
							ч1.энергия-=Vec-макскорость;
							ч1.скоростьX=ч1.скоростьX/(Vec)*макскорость;
							ч1.скоростьY=ч1.скоростьY/(Vec)*макскорость;
						}
					}
				}
			}
			int i = 0;
			foreach(частица ч1 in список) //время вышло
			{
				if(ч1.время <= 0)
				{
					список.RemoveAt(i);
					break;
				}
				i++;
			}
			int i1 = 0;
			int i2 = 0;
			for(int i3 = 0 ; i3 == 0 ; i3++, i1 = 0, i2 = 0) //расчёт столкновений
			{
				foreach(частица ч1 in список)
				{
					foreach(частица ч2 in список)
					{
						for(int i4 = 5, x = 0, y = 0; i4 > 0; i4--)
						{
							double R = Math.Pow(Math.Pow((ч1.x-ч2.x+x),2)+Math.Pow((ч1.y-ч2.y+y),2),1.0/2.0);
							if(R != 0 && R < 27.5 && ч1.упругость && ч2.упругость && ч1.масса != 0 && ч2.масса != 0)
							{
								double Fq = 0;
								Fq = -16*ч1.масса/Math.Pow(R,3);
								double Fx = Fq * ((ч1.x-ч2.x+x)/R);
								double Fy = Fq * ((ч1.y-ч2.y+y)/R);
								ч2.скоростьX+=Fx;
								ч2.скоростьY+=Fy;
								if(R<27.5)
								{
									if(время == 1)
									{
										double ckrX1 = ч1.скоростьX*(2*R*R+1+ч2.скоростьX*ч2.масса/ч1.скоростьX/ч1.масса)/(2*R*R+2);
										double ckrX2 = ч2.скоростьX*(2*R*R+1+ч1.скоростьX*ч1.масса/ч2.скоростьX/ч2.масса)/(2*R*R+2);
										double ckrY1 = ч1.скоростьY*(2*R*R+1+ч2.скоростьY*ч2.масса/ч1.скоростьY/ч1.масса)/(2*R*R+2);
										double ckrY2 = ч2.скоростьY*(2*R*R+1+ч1.скоростьY*ч1.масса/ч2.скоростьY/ч2.масса)/(2*R*R+2);
										ч2.скоростьX = ckrX2;
										ч2.скоростьY = ckrY2;
										ч1.скоростьX = ckrX1;
										ч1.скоростьY = ckrY1;
									}
									if(время == -1)
									{
										double ckrX1 = ч1.скоростьX*(2*R*R+2-ч2.скоростьX*ч2.масса/ч1.скоростьX/ч1.масса)/(2*R*R+1);
										double ckrX2 = ч2.скоростьX*(2*R*R+2-ч1.скоростьX*ч1.масса/ч2.скоростьX/ч2.масса)/(2*R*R+1);
										double ckrY1 = ч1.скоростьY*(2*R*R+2-ч2.скоростьY*ч2.масса/ч1.скоростьY/ч1.масса)/(2*R*R+1);
										double ckrY2 = ч2.скоростьY*(2*R*R+2-ч1.скоростьY*ч1.масса/ч2.скоростьY/ч2.масса)/(2*R*R+1);
										ч2.скоростьX = ckrX2;
										ч2.скоростьY = ckrY2;
										ч1.скоростьX = ckrX1;
										ч1.скоростьY = ckrY1;
									}
								}
							}
							if(R < 10 && i1 != i2 && ч1.диаметор == 10 && ч2.диаметор == 10)
							{
								/*if(ч1.упругость && ч2.упругость)
								{
									if(ч1.масса != 0 || ч2.масса != 0) //расчёт импульсов
									{
										ч1.скоростьX = (ч1.скоростьX*ч1.масса+ч2.скоростьX*ч2.масса)/(ч1.масса+ч2.масса);
										ч1.скоростьY = (ч1.скоростьY*ч1.масса+ч2.скоростьY*ч2.масса)/(ч1.масса+ч2.масса);
										ч2.скоростьX = ч1.скоростьX;
										ч2.скоростьY = ч1.скоростьY;
									}
									if(ч1.масса == 0 && ч2.масса == 0)
									{
										ч1.скоростьX = (ч1.скоростьX+ч2.скоростьX)/2;
										ч1.скоростьY = (ч1.скоростьY+ч2.скоростьY)/2;
										ч2.скоростьX = ч1.скоростьX;
										ч2.скоростьY = ч1.скоростьY;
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
								if(разрежаемость) //передача заряда
								{
									ч1.заряд = (ч1.заряд + ч2.заряд)/2;
									ч2.заряд = ч1.заряд;
									ч1.Цвет();
									ч2.Цвет();
								}
							}
							if(!края)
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
				if(объединяемость) //расчёт поглощений
				{
					foreach(частица ч1 in список)
					{
						foreach(частица ч2 in список)
						{
							double R = Math.Pow(Math.Pow((ч1.x-ч2.x),2)+Math.Pow((ч1.y-ч2.y),2),1.0/2.0);
							double Vec = Math.Pow(Math.Pow(ч1.скоростьX,2)+Math.Pow(ч1.скоростьY,2),1.0/2.0);
							double Vx = ч1.скоростьX/Vec;
							double Vy = ч1.скоростьY/Vec;
							double Vec2 = Math.Pow(Math.Pow(ч2.скоростьX,2)+Math.Pow(ч2.скоростьY,2),1.0/2.0);
							double Vx2 = ч2.скоростьX/Vec2;
							double Vy2 = ч2.скоростьY/Vec2;
							if(R < (Math.Pow(Math.Pow(ч1.диаметор-ч2.диаметор,2),0.5)+3.5) && i1 != i2 && ч1.диаметор == 10 && ч2.диаметор == 10)
							{
								if(!ч1.скоросветность || !ч2.скоросветность)
								{
									if(!ч1.скоросветность && !ч2.скоросветность)
									{
										if(ч1.масса != 0 || ч2.масса != 0)
										{
											ч1.скоростьX = (ч1.скоростьX*ч1.масса+ч2.скоростьX*ч2.масса)/(ч1.масса+ч2.масса);
											ч1.скоростьY = (ч1.скоростьY*ч1.масса+ч2.скоростьY*ч2.масса)/(ч1.масса+ч2.масса);
											ч2.скоростьX = ч1.скоростьX;
											ч2.скоростьY = ч1.скоростьY;
										}
										if(ч1.масса == 0 && ч2.масса == 0)
										{
											ч1.скоростьX = (ч1.скоростьX+ч2.скоростьX)/2;
											ч1.скоростьY = (ч1.скоростьY+ч2.скоростьY)/2;
											ч2.скоростьX = ч1.скоростьX;
											ч2.скоростьY = ч1.скоростьY;
										}
										if (ч1.масса >= ч2.масса) список.Add(new частица(gr,(ч1.x+ч2.x)/2,(ч1.y+ч2.y)/2,ч1.скоростьX,ч1.скоростьY,ч1.масса+ч2.масса,ч1.заряд+ч2.заряд,(ч1.время+ч2.время)/2,10,ч1.упругость,false,время));
										if (ч1.масса < ч2.масса) список.Add(new частица(gr,(ч1.x+ч2.x)/2,(ч1.y+ч2.y)/2,ч1.скоростьX,ч1.скоростьY,ч1.масса+ч2.масса,ч1.заряд+ч2.заряд,(ч1.время+ч2.время)/2,10,ч2.упругость,false,время));
									}
									if(ч1.скоросветность)
									{
										список.Add(new частица(gr,(ч1.x+ч2.x)/2,(ч1.y+ч2.y)/2,(ч1.энергия*Vx+ч2.скоростьX)/2,(ч1.энергия*Vy+ч2.скоростьY)/2,ч1.масса+ч2.масса,ч1.заряд+ч2.заряд,(ч1.время+ч2.время)/2,10,ч2.упругость,ч2.скоросветность,время));
									}
									if(ч2.скоросветность)
									{
										список.Add(new частица(gr,(ч1.x+ч2.x)/2,(ч1.y+ч2.y)/2,(ч1.скоростьX+ч2.энергия*Vx2)/2,(ч1.скоростьY+ч2.энергия*Vy2)/2,ч1.масса+ч2.масса,ч1.заряд+ч2.заряд,(ч1.время+ч2.время)/2,10,ч1.упругость,ч1.скоросветность,время));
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
					список.RemoveAt(i2);
					список.RemoveAt(i1);
				}
			}
			foreach(частица ч1 in список) //прорисовка
			{
				ч1.Движ(макскорость,ускорение);
			}
			if(перемотка && кадр == перкадр)
			{
				пауза = true;
				button8.Text = "запустить";
				timer1.Stop();
			}
			if(время == 1 && перемотка && перкадр < кадр && a1==0)
			{
				время = -1;
				button20.Text = "время назад";
				усквремя = 1;
				textBox14.Text=""+1;
				timer1.Interval=1;
			}
			if(время == -1 && перемотка && перкадр > кадр && a1==0)
			{
				время = 1;
				button20.Text = "время вперёд";
				усквремя = 1;
				textBox14.Text=""+1;
				timer1.Interval=1;
			}
			if(a==a1)a=0;
		}
		
		void PictureBox1MouseClick(object sender, MouseEventArgs e)
		{
			if(режим == 0)
			{
				if(e.Button == System.Windows.Forms.MouseButtons.Right || e.Button == System.Windows.Forms.MouseButtons.Left || e.Button == System.Windows.Forms.MouseButtons.Middle)
				{
					Add(e.Location);
				}
			}
			if(режим == 1)
			{
				if(e.Button == System.Windows.Forms.MouseButtons.Right || e.Button == System.Windows.Forms.MouseButtons.Left || e.Button == System.Windows.Forms.MouseButtons.Middle)
				{
					Del(e.Location);
				}
			}
			if(режим == 2)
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
			foreach(частица ч1 in список)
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
				список[a].x = pos.X;
				список[a].y = pos.Y;
			}
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in список) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
		}
		
		void Add(PointF pos) //добавление частицы
		{
			if(!закреплённость)
			{
				список.Add(new частица(gr,pos.X,pos.Y,0,0,Convert.ToDouble(textBox1.Text),Convert.ToDouble(textBox2.Text),Convert.ToDouble(textBox4.Text),10,упругость,скоросветность,время));
			}
			if(закреплённость)
			{
				список.Add(new частица(gr,pos.X,pos.Y,0,0,Convert.ToDouble(textBox1.Text),Convert.ToDouble(textBox2.Text),Convert.ToDouble(textBox4.Text),2,упругость,скоросветность,время));
			}
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in список) //прорисовка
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
			foreach(частица ч1 in список)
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
				список.RemoveAt(a);
			}
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in список) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
			
		}
		
		void Button1Click(object sender, EventArgs e) //к. максимальная скорость
		{
			макскорость = Convert.ToDouble(textBox3.Text);
		}
		
		void Button2Click(object sender, EventArgs e) //очистка
		{
			кадр=0;
			gr.Clear(Color.White);
			список.Clear();
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void Button3Click(object sender, EventArgs e) //к. закреплена
		{
			int i = 0;
			if(закреплённость == true)
			{
				закреплённость = false;
				button3.Text = "не закреплена";
				i = 1;
			}
			if(закреплённость == false && i == 0)
			{
				закреплённость = true;
				button3.Text = "закреплена";
			}
		}
		
		void Button4Click(object sender, EventArgs e) //режим нажатия
		{
			int i = 0;
			if(режим == 0)
			{
				режим = 1;
				button4.Text = "удалить";
				i = 1;
			}
			if(режим == 1 && i == 0)
			{
				режим = 2;
				button4.Text = "переместить";
				i = 1;
			}
			if(режим == 2 && i == 0)
			{
				режим = 0;
				button4.Text = "добавить";
			}
		}
		
		void Button5Click(object sender, EventArgs e) //замена
		{
			foreach(частица ч1 in список)
			{
				if(ч1.масса >= Convert.ToDouble(textBox5.Text) && ч1.масса <= Convert.ToDouble(textBox6.Text))
				{
					if(ч1.заряд >= Convert.ToDouble(textBox7.Text) && ч1.заряд <= Convert.ToDouble(textBox8.Text))
					{
						if(ч1.время >= Convert.ToDouble(textBox9.Text) && ч1.время <= Convert.ToDouble(textBox10.Text))
						{
							ч1.масса = Convert.ToDouble(textBox1.Text);
							ч1.заряд = Convert.ToDouble(textBox2.Text);
							ч1.время = Convert.ToInt32(textBox4.Text);
							ч1.Цвет();
						}
					}
				}
			}
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in список) //прорисовка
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
			foreach(частица ч1 in список) //расчёт
			{
				V = Math.Pow(Math.Pow(ч1.скоростьX,2)+Math.Pow(ч1.скоростьY,2),1.0/2.0);
				P = V * ч1.масса;
				Pсм += P;
				Px += ч1.скоростьX * ч1.масса;
				Py += ч1.скоростьY * ч1.масса;
				Мо += ч1.масса;
				Зо += ч1.заряд;
				if(ч1.заряд > Зпо || i == 0)Зmax = ч1.заряд;
				if(ч1.заряд < Зот || i == 0)Зmin = ч1.заряд;
				if(ч1.масса > Мax || i == 0)Мax = ч1.масса;
				if(ч1.масса < Мin || i == 0)Мin = ч1.масса;
				if(ч1.заряд > 0)Зпо += ч1.заряд;
				if(ч1.заряд < 0)Зот += ч1.заряд;
				if(ч1.масса > 0)Мпо += ч1.масса;
				if(ч1.масса < 0)Мот += ч1.масса;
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
			label15.Text = "кадр: "+кадр;
			label10.Text = "МАССА\nобщяя: "+ Мо +"\nсредняя: "+ Мср +"\nмаксимальная: "+ Мax +"\nминимальная: "+ Мin +"\nположительная: "+ Мпо +"\nотрицательная: "+ Мот;
			label11.Text = "ЗАРЯД\nобщий: "+ Зо +"\nсредний: "+ Зср +"\nмаксимальный: "+ Зmax +"\nминимальный: "+ Зmin +"\nположительный: "+ Зпо +"\nотрицательный: "+ Зот;
			label13.Text = "ИМПУЛЬС\nобщий: " + Po + "\nсумма модулей: " + Pсм +"\nсредние модулей: "+ Pсм/i +"\nмакс: "+ Pmax +"\nмин: "+ Pmin;
			return i;
		}
		
		void Button6Click(object sender, EventArgs e) //к. обеденять
		{
			int i = 0;
			if(объединяемость == true)
			{
				объединяемость = false;
				button6.Text = "не объеденять";
				i = 1;
			}
			if(объединяемость == false && i == 0)
			{
				объединяемость = true;
				button6.Text = "объеденять";
			}
		}
		
		void Button7Click(object sender, EventArgs e) //к. выделять
		{
			int i = 0;
			if(выделяемость == true)
			{
				выделяемость = false;
				button7.Text = "не выделять";
				i = 1;
			}
			if(выделяемость == false && i == 0)
			{
				выделяемость = true;
				button7.Text = "выделять";
			}
		}
		
		void Button8Click(object sender, EventArgs e) //к. пауза
		{
			перемотка = false;
			int i = 0;
			if(пауза == true)
			{
				пауза = false;
				button8.Text = "пауза";
				timer1.Start();
				i = 1;
			}
			if(пауза == false && i == 0)
			{
				пауза = true;
				button8.Text = "запустить";
				timer1.Stop();
			}
		}
		
		void Button9Click(object sender, EventArgs e) //к. передовать заряд
		{
			int i = 0;
			if(разрежаемость == true)
			{
				разрежаемость = false;
				button9.Text = "хронить заряд";
				i = 1;
			}
			if(разрежаемость == false && i == 0)
			{
				разрежаемость = true;
				button9.Text = "передовать заряд";
			}
		}
		
		void Button10Click(object sender, EventArgs e) //к. рандомный спавн
		{
			if(рандомнасть)
			{
				for(int i = rnd.Next(1,11); i > 0; i--)
				{
					int x = rnd.Next(0,pictureBox1.Width);
					int y = rnd.Next(0,pictureBox1.Height);
					список.Add(new частица(gr,x,y,0,0,rnd.Next(-1,2)*10,rnd.Next(-1,2)*10,Convert.ToDouble(textBox4.Text),10,Convert.ToBoolean(rnd.Next(0,2)),Convert.ToBoolean(rnd.Next(0,2)),время));
				}
			}
			if(!рандомнасть)
			{
				for(int i = rnd.Next(1,11); i > 0; i--)
				{
					int x = rnd.Next(0,pictureBox1.Width);
					int y = rnd.Next(0,pictureBox1.Height);
					список.Add(new частица(gr,x,y,0,0,Convert.ToDouble(textBox1.Text),Convert.ToDouble(textBox2.Text),Convert.ToDouble(textBox4.Text),10,упругость,скоросветность,время));
				}
			}
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in список) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void PictureBox1MouseMove(object sender, MouseEventArgs e) // перетаскивание
		{
			if(режим == 2)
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
			foreach(частица ч1 in список)
			{
				Мо-=ч1.масса;
				Зо-=ч1.заряд;
			}
			int x = rnd.Next(0,pictureBox1.Width);
			int y = rnd.Next(0,pictureBox1.Height);
			список.Add(new частица(gr,x,y,0,0,Мо,Зо,Convert.ToDouble(textBox4.Text),10,упругость,скоросветность,время));
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in список) //прорисовка
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void Button12Click(object sender, EventArgs e) //к. отоброжать поля
		{
			int i = 0;
			if(поля == true)
			{
				поля = false;
				timer1.Interval = 1;
				мнимыеМ.Clear();
				мнимыеЗ.Clear();
				i = 1;
			}
			if(поля == false && i == 0)
			{
				поля = true;
				timer1.Interval = 1;
				AddMinm();
			}
		}
		
		void Button13Click(object sender, EventArgs e) //к. минимум частиц
		{
			минчаст = Convert.ToInt32(textBox11.Text);
		}
		
		void Button14Click(object sender, EventArgs e) //к. определённые/рандомные
		{
			int i = 0;
			if(рандомнасть == true)
			{
				рандомнасть = false;
				button14.Text = "определённые";
				i = 1;
			}
			if(рандомнасть == false && i == 0)
			{
				рандомнасть = true;
				button14.Text = "рандомные";
			}
		}
		
		void Button15Click(object sender, EventArgs e) //режим краёв
		{
			int i = 0;
			if(края == true)
			{
				края = false;
				button15.Text = "края: отрожать";
				i = 1;
			}
			if(края == false && i == 0)
			{
				края = true;
				button15.Text = "края: пропускать";
			}
		}
		
		void Button16Click(object sender, EventArgs e) //к. упругая
		{
			int i = 0;
			if(упругость == true)
			{
				упругость = false;
				button16.Text = "не упругая";
				i = 1;
			}
			if(упругость == false && i == 0)
			{
				упругость = true;
				button16.Text = "упругая";
			}
		}
		
		void Button17Click(object sender, EventArgs e) //к. световая
		{
			int i = 0;
			if(скоросветность == true)
			{
				скоросветность = false;
				button17.Text = "не световая";
				i = 1;
			}
			if(скоросветность == false && i == 0)
			{
				скоросветность = true;
				button17.Text = "световая";
			}
		}
		
		void Button18Click(object sender, EventArgs e) //к. обнулить массу
		{
			double Мо = 0;
			foreach(частица ч1 in список)
			{
				Мо-=ч1.масса;
			}
			int x = rnd.Next(0,pictureBox1.Width);
			int y = rnd.Next(0,pictureBox1.Height);
			список.Add(new частица(gr,x,y,0,0,Мо,0,Convert.ToDouble(textBox4.Text),10,упругость,скоросветность,время));
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in список)
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void Button19Click(object sender, EventArgs e) //к. обнулить заряд
		{
			double Зо = 0;
			foreach(частица ч1 in список)
			{
				Зо-=ч1.заряд;
			}
			int x = rnd.Next(0,pictureBox1.Width);
			int y = rnd.Next(0,pictureBox1.Height);
			список.Add(new частица(gr,x,y,0,0,0,Зо,Convert.ToDouble(textBox4.Text),10,упругость,скоросветность,время));
			gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
			foreach(частица ч1 in список)
			{
				ч1.Draw(pictureBox1.Height,pictureBox1.Width);
			}
			pictureBox1.Image = bitmap;
			Вычис();
		}
		
		void Button20Click(object sender, EventArgs e) //течение времяни
		{
			int i = 0;
			if(время == 1)
			{
				время = -1;
				button20.Text = "время назад";
				i = 1;
			}
			if(время == -1 && i == 0)
			{
				время = 1;
				button20.Text = "время вперёд";
			}
		}
		void AddMinm() //заполнение полей
		{
			for(int a = 100; a > 0 ; a--)
			{
				int x = rnd.Next(0,pictureBox1.Width);
				int y = rnd.Next(0,pictureBox1.Height);
				мнимыеЗ.Add(new частица(gr,x,y,0,0,1,2*(rnd.Next(0,2)-0.5),0,5,false,false,время));
				x = rnd.Next(0,pictureBox1.Width);
				y = rnd.Next(0,pictureBox1.Height);
				мнимыеМ.Add(new частица(gr,x,y,0,0,1,0,0,5,false,false,время));
			}
		}
		void Timer2Tick(object sender, EventArgs e) //таймер без паузы
		{
			int i = 0;
			for(int i1 = 0; i1 < 1; i1++)
			{
				gr.FillRectangle(fon.Brush,0,0,pictureBox1.Width,pictureBox1.Height);
				foreach(частица ч1 in список)
				{
					foreach (частица ч2 in мнимыеМ) //расчёт прорисовки гравитационного поля
					{
						int x = rnd.Next(0,pictureBox1.Width);
						int y = rnd.Next(0,pictureBox1.Height);
						for(int i3 = 5, x1 = 0, y1 = 0; i3 > 0; i3--)
						{
							double R = Math.Pow(Math.Pow((ч1.x-ч2.x+x1),2)+Math.Pow((ч1.y-ч2.y+y1),2),1.0/2.0);
							if(R != 0 && гравитация)
							{
								double a = (ч1.масса) / Math.Pow(R, 2);
								double ax = a * ((ч1.x - ч2.x + x1) / R);
								double ay = a * ((ч1.y - ч2.y + y1) / R);
								ч2.скоростьX += ax * 10000;
								ч2.скоростьY += ay * 10000;
							}
							if(!края)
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
								ч2.скоростьX=0;
								ч2.скоростьY=0;
							}
						}
					}
					foreach(частица ч2 in мнимыеЗ) //расчёт прорисовки электрического поля
					{
						int x = rnd.Next(0,pictureBox1.Width);
						int y = rnd.Next(0,pictureBox1.Height);
						for(int i3 = 5, x1 = 0, y1 = 0; i3 > 0; i3--)
						{
							double R = Math.Pow(Math.Pow((ч1.x-ч2.x+x1),2)+Math.Pow((ч1.y-ч2.y+y1),2),1.0/2.0);
							if(R != 0 && электромагнитизм)
							{
								double a = -1 * (ч1.заряд * ч2.заряд) / Math.Pow(R, 2) / ч2.масса;
								double ax = a * ((ч1.x - ч2.x + x1) / R);
								double ay = a * ((ч1.y - ч2.y + y1) / R);
								ч2.скоростьX += ax * 5000;
								ч2.скоростьY += ay * 5000;
							}
							if(!края)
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
								ч2.скоростьX=0;
								ч2.скоростьY=0;
							}
						}
					}
				}
				foreach(частица ч1 in мнимыеМ) //телепортация гравифонов
				{
					int x = rnd.Next(0,pictureBox1.Width);
					int y = rnd.Next(0,pictureBox1.Height);
					if(ч1.x < 5 || ч1.x > pictureBox1.Width-5 || ч1.y < 5 || ч1.y > pictureBox1.Height-5 || ч1.d == 2)
					{
						ч1.x=x;
						ч1.y=y;
						ч1.скоростьX=0;
						ч1.скоростьY=0;
					}
					ч1.Движ(макскорость, ускорение);
					ч1.Draw(pictureBox1.Height, pictureBox1.Width);
				}
				foreach(частица ч1 in мнимыеЗ) //телепортация фотэлонов
				{
					int x = rnd.Next(0,pictureBox1.Width);
					int y = rnd.Next(0,pictureBox1.Height);
					if (ч1.x < 5 || ч1.x > pictureBox1.Width - 5 || ч1.y < 5 || ч1.y > pictureBox1.Height - 5 || ч1.d == 2)
					{
						ч1.x = x;
						ч1.y = y;
						ч1.скоростьX = 0;
						ч1.скоростьY = 0;
					}
					ч1.Движ(макскорость, ускорение);
					ч1.Draw(pictureBox1.Height, pictureBox1.Width);
				}
				foreach(частица ч1 in список) //автодобовление частиц
				{
					i++;
				}
				if(i < минчаст)
				{
					if(рандомнасть) //если рандомные
					{
						int i8 = rnd.Next(0,10);
						if(i8 == 0) //автообнуление
						{
							double Мо = 0;
							double Зо = 0;
							foreach(частица ч1 in список)
							{
								Мо-=ч1.масса;
								Зо-=ч1.заряд;
							}
							int x = rnd.Next(0,pictureBox1.Width);
							int y = rnd.Next(0,pictureBox1.Height);
							список.Add(new частица(gr,x,y,0,0,Мо,Зо,Convert.ToDouble(textBox4.Text),10,упругость,скоросветность,время));
						}
						if(i8 != 0)
						{
							int x = rnd.Next(0,pictureBox1.Width);
							int y = rnd.Next(0,pictureBox1.Height);
							список.Add(new частица(gr,x,y,0,0,rnd.Next(-1,2)*10,rnd.Next(-1,2)*10,Convert.ToDouble(textBox4.Text),10,упругость,скоросветность,время));
						}
					}
					if(!рандомнасть) //если определённые
					{
						int x = rnd.Next(0,pictureBox1.Width);
						int y = rnd.Next(0,pictureBox1.Height);
						список.Add(new частица(gr,x,y,0,0,Convert.ToDouble(textBox1.Text),Convert.ToDouble(textBox2.Text),Convert.ToDouble(textBox4.Text),10,упругость,скоросветность,время));
					}
				}
				foreach(частица ч1 in список) //прорисовка
				{
					ч1.Draw(pictureBox1.Height,pictureBox1.Width);
				}
				pictureBox1.Image = bitmap;
				Вычис();
			}
		}
		
		
		void Button22Click(object sender, EventArgs e) //к. ускорение
		{
			ускорение=Convert.ToDouble(textBox12.Text);
		}
		void Button21Click(object sender, EventArgs e) //к. время
		{
			a=1;
			перемотка = true;
			перкадр = Convert.ToInt32(textBox13.Text);
			if(перкадр < кадр)
			{
				время = -1;
				button20.Text = "время назад";
				пауза = false;
				button8.Text = "пауза";
				timer1.Start();
			}
			if(перкадр > кадр)
			{
				время = 1;
				button20.Text = "время вперёд";
				пауза = false;
				button8.Text = "пауза";
				timer1.Start();
			}
			if(перкадр == кадр)
			{
				пауза = true;
				button8.Text = "запустить";
				timer1.Stop();
			}
		}
		void Button23Click(object sender, EventArgs e) //к. ускорение времяни
		{
			усквремя = Convert.ToDouble(textBox14.Text);
			if(усквремя < 1)
			{
				timer1.Interval=Convert.ToInt32(1/усквремя);
				textBox14.Text=""+(1/Convert.ToDouble(Convert.ToInt32(1/усквремя)));
			}
			else
			{
				textBox14.Text=""+Convert.ToInt32(усквремя);
				timer1.Interval=1;
			}
		}
		void button24_Click(object sender, EventArgs e) //к. гравитация
		{
			int i = 0;
			if (гравитация == true)
			{
				гравитация = false;
				button24.Text = "грав-ация: выкл";
				i = 1;
			}
			if (гравитация == false && i == 0)
			{
				гравитация = true;
				button24.Text = "гравитация: вкл";
			}
		}
		void button25_Click(object sender, EventArgs e) //к. электромагнитизм
		{
			int i = 0;
			if (электромагнитизм == true)
			{
				электромагнитизм = false;
				button25.Text = "элек-тизм: выкл";
				i = 1;
			}
			if (электромагнитизм == false && i == 0)
			{
				электромагнитизм = true;
				button25.Text = "элект-тизм: вкл";
			}
		}
	}
}

