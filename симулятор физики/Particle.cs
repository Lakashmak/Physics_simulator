using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace симулятор_физики
{
	public class Particle
	{
		public bool tracking; //статус выделения
		public double x; //кординаты
		public double y; //кординаты
		public double x1; //предидущее местоположение
		public double y1;
		public double width;  //размеры
		public double height; //размеры
		public double mass; //масса
		public double repulsion; //отталкивание
		public double charge; //заряд
		public double vX; //скорость
		public double vY; //скорость
		public double svX; //будующая скорость или изменение скорости (дополнительная переменная)
		public double svY; //будующая скорость или изменение скорости (дополнительная переменная)
		public double time; //время жизни
		public bool springiness; //упругость
		public bool speedLight; //скоросветность
		public double energy; //энергия
		public int diameter; //диаметр
		public int directionTime; //направление времени
		public int d; //
		public Pen color;  //собственный цвет
		public Pen color2; //цвет в температурном отображении
		public Pen color3; //цвет
		//public Graphics gr; //копия отрисовщика
		//public RectangleF area; //
		//public double x; //местоположение по горизантали
		//public double y; //местоположение по вертикали
		//public double mass; //масса
		//public double vX; //скорость
		//public double vY;

		//присваивание данных переменным
		public Particle(double x, double y, double vX, double vY, double width, double height, double repulsion, double mass, double charge, double time, int diameter, bool springiness, bool speedLight, int directionTime, Pen pen)
		{
			this.x = x;
			this.y = y;
			this.x1 = x;
			this.y1 = y;
			this.vX = vX;
			this.vY = vY;
			this.width = width;
			this.height = height;
			this.repulsion = repulsion;
			this.mass = mass;
			this.charge = charge;
			this.time = time;
			this.springiness = springiness;
			this.speedLight = speedLight;
			this.diameter = diameter;
			this.directionTime = directionTime;
			tracking = false;
			svX = vX;
			svY = vY;
			diameter = 0;
			//width = height = diameter;
			energy = 0;
			d = 0;
			this.color = new Pen(pen.Color);
			this.color2 = new Pen(Color.FromArgb(pen.Color.R / 4, pen.Color.G / 4, pen.Color.B / 4));
			color3 = new Pen(Color.White);
			ColorDef();
		}

		public Particle(double x, double y, double vX, double vY, double width, double height, double repulsion, double mass, double charge, double time, int diameter, double energy, bool springiness, bool speedLight, int directionTime, Pen pen)
		{
			this.x = x;
			this.y = y;
			this.x1 = x;
			this.y1 = y;
			this.vX = vX;
			this.vY = vY;
			this.width = width;
			this.height = height;
			this.repulsion = repulsion;
			this.mass = mass;
			this.charge = charge;
			this.time = time;
			this.springiness = springiness;
			this.speedLight = speedLight;
			this.diameter = diameter;
			this.energy = energy;
			this.directionTime = directionTime;
			tracking = false;
			svX = vX;
			svY = vY;
			diameter = 0;
			//width = height = diameter;
			d = 0;
			this.color = new Pen(pen.Color);
			this.color2 = new Pen(Color.FromArgb(pen.Color.R / 4, pen.Color.G / 4, pen.Color.B / 4));
			color3 = new Pen(Color.White);
			ColorDef();
		}

		public void Draw(Graphics gr, double xc, double yc, double k, int wc, int hc, int ColorMode) //отрисовка частицы
		{
			//if (x > (2 * wc) || x < (-1 * wc)) x = wc / 2;
			//if (y > (2 * hc) || y < (-1 * hc)) y = hc / 2;
			if (x < 0 || x >= 0)
			{
				if (y < 0 || y >= 0)
				{
					//this.gr = gr;
					if (((x - width / 2 - xc) / k + wc / 2) + (width / k + 1.5) >= 0 &&
						((x - width / 2 - xc) / k + wc / 2) - (width / k + 1.5) < wc &&
						((y - height / 2 - yc) / k + hc / 2) + (height / k + 1.5) >= 0 &&
						((y - height / 2 - yc) / k + hc / 2) - (height / k + 1.5) < hc)
					{
						if (diameter == 0)
						{
							if (ColorMode == 2) gr.FillEllipse(color2.Brush, (float)((x - width / 2 - xc) / k + wc / 2), (float)((y - height / 2 - yc) / k + hc / 2), (float)(width / k + 1.5), (float)(height / k + 1.5));
							else gr.FillEllipse(color.Brush, (float)((x - width / 2 - xc) / k + wc / 2), (float)((y - height / 2 - yc) / k + hc / 2), (float)(width / k + 1.5), (float)(height / k + 1.5));
						}
						if (diameter == 10 || diameter == 2)
						{
							if (ColorMode == 0) gr.FillEllipse(color3.Brush, (float)((x - width / 2 - xc) / k + wc / 2), (float)((y - height / 2 - yc) / k + hc / 2), (float)(width / k + 1.5), (float)(height / k + 1.5));
							if (ColorMode == 1) gr.FillEllipse(color .Brush, (float)((x - width / 2 - xc) / k + wc / 2), (float)((y - height / 2 - yc) / k + hc / 2), (float)(width / k + 1.5), (float)(height / k + 1.5));
							if (ColorMode == 2) gr.FillEllipse(color2.Brush, (float)((x - width / 2 - xc) / k + wc / 2), (float)((y - height / 2 - yc) / k + hc / 2), (float)(width / k + 1.5), (float)(height / k + 1.5));
							/*area = new RectangleF(Convert.ToInt32(x + W) - (diameter / 2), Convert.ToInt32(y) - (diameter / 2), diameter, diameter);
							gr.FillEllipse(color.Brush, area);
							area = new RectangleF(Convert.ToInt32(x - W) - (diameter / 2), Convert.ToInt32(y) - (diameter / 2), diameter, diameter);
							gr.FillEllipse(color.Brush, area);
							area = new RectangleF(Convert.ToInt32(x) - (diameter / 2), Convert.ToInt32(y + H) - (diameter / 2), diameter, diameter);
							gr.FillEllipse(color.Brush, area);
							area = new RectangleF(Convert.ToInt32(x) - (diameter / 2), Convert.ToInt32(y - H) - (diameter / 2), diameter, diameter);
							gr.FillEllipse(color.Brush, area);
							area = new RectangleF(Convert.ToInt32(x + W) - (diameter / 2), Convert.ToInt32(y + H) - (diameter / 2), diameter, diameter);
							gr.FillEllipse(color.Brush, area);
							area = new RectangleF(Convert.ToInt32(x + W) - (diameter / 2), Convert.ToInt32(y - H) - (diameter / 2), diameter, diameter);
							gr.FillEllipse(color.Brush, area);
							area = new RectangleF(Convert.ToInt32(x - W) - (diameter / 2), Convert.ToInt32(y + H) - (diameter / 2), diameter, diameter);
							gr.FillEllipse(color.Brush, area);
							area = new RectangleF(Convert.ToInt32(x - W) - (diameter / 2), Convert.ToInt32(y - H) - (diameter / 2), diameter, diameter);
							gr.FillEllipse(color.Brush, area);*/
						}
					}

					double Vec = Math.Pow(Math.Pow(vX, 2) + Math.Pow(vY, 2), 1.0 / 2.0);
					double l = Math.Pow(Math.Pow(wc, 2) + Math.Pow(hc, 2), 1.0 / 2.0) / 8;
					if (diameter == 5 && Vec <= l)
					{
						gr.DrawLine(color, Convert.ToInt32(x1), Convert.ToInt32(y1), Convert.ToInt32(x), Convert.ToInt32(y));
					}
				}
				else
				{
					x = 0;
					y = 0;
					vX = 0;
					vY = 0;
				}
			}
			else
			{
				x = 0;
				y = 0;
				vX = 0;
				vY = 0;
			}

			
		}

		/*public void Move() //движение частицы
		{
			x += vX;
			y += vY;
			svX = vX;
			svY = vY;
		}*/

		public void Move(double c, double acceleration, double speedTime) //движение частицы
		{
			vX *= acceleration;
			vY *= acceleration;
			if (diameter != 2)
			{
				if (!speedLight && c > 0)
				{
					if (diameter == 5)
					{
						if (d == 0) d = 1;
						if (d == 1) d = 2;
						if (d == 2) d = 0;
						x1 = x;
						y1 = y;
						c = 10;
					}
					double Vec = Math.Pow(Math.Pow(vX, 2) + Math.Pow(vY, 2), 1.0 / 2.0);
					double V = (Vec * c) / (Vec + c);
					double Vx = vX / Vec;
					double Vy = vY / Vec;
					if (Vec != 0)
					{
						x += V * Vx;
						y += V * Vy;
					}
				}
				if (!speedLight && c < 0)
				{
					if (diameter == 5)
					{
						x1 = x;
						y1 = y;
						c = 10;
					}
					double Vec = Math.Pow(Math.Pow(vX, 2) + Math.Pow(vY, 2), 1.0 / 2.0);
					double V = (Vec * c) / (Vec - c);
					double Vx = vX / Vec;
					double Vy = vY / Vec;
					if (Vec != 0)
					{
						x += V * Vx;
						y += V * Vy;
					}
				}
				if (speedLight && c != 0)
				{
					x += vX * directionTime;
					y += vY * directionTime;
				}
			}
			time -= speedTime;
		}

		public void ColorDef()
		{
			if (diameter != 0)
			{
				if (mass == 0)
				{
					if (charge < 0.01 && charge > -0.01)
					{
						color3.Color = Color.FromArgb(255, 255, 255, 255);
					}
					if (charge > 0.01)
					{
						color3.Color = Color.FromArgb(255, 255, 0, 0);
					}
					if (charge < -0.01)
					{
						color3.Color = Color.FromArgb(255, 0, 255, 127);
					}

				}
				if (mass > 0)
				{
					if (charge < 0.01 && charge > -0.01)
					{
						color3.Color = Color.FromArgb(255, 0, 0, 255);
					}
					if (charge > 0.01)
					{
						color3.Color = Color.FromArgb(255, 255, 0, 255);
					}
					if (charge < -0.01)
					{
						color3.Color = Color.FromArgb(255, 0, 255, 255);
					}
				}
				if (mass < 0)
				{
					if (charge < 0.01 && charge > -0.01)
					{
						color3.Color = Color.FromArgb(255, 255, 255, 0);
					}
					if (charge > 0.01)
					{
						color3.Color = Color.FromArgb(255, 255, 127, 0);
					}
					if (charge < -0.01)
					{
						color3.Color = Color.FromArgb(255, 0, 255, 0);
					}
				}
				if (diameter == 5)
				{
					if (mass == 0)
					{
						color3.Color = Color.FromArgb(255, 0, 191, 127);
						color3.Width = 2;
					}
					if (charge == 0)
					{
						color3.Color = Color.FromArgb(255, 127, 127, 127);
						color3.Width = 2;
					}
				}
			}
		}
	}
}