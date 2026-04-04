/*
 * Created by SharpDevelop.
 * User: Microsoft
 * Date: 15.07.2019
 * Time: 21:00
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace симулятор_физики
{
	/// <summary>
	/// Description of частица.
	/// </summary>
	public class частица
	{
		public double x;
		public double y;
		public double x1;
		public double y1;
		public double speedX;
		public double speedY;
		public double mass;
		public double charge;
		public double time;
		public bool springiness;
		public bool speedLight;
		public double energy;
		public int diameter;
		public int В;
		public int d;
		public Pen color;
		public Graphics gr;
		public RectangleF area;


		public частица(Graphics gr, double x, double y, double speedX, double speedY, double mass, double charge, double time, int diameter, bool springiness, bool speedLight, int В)
		{
			this.gr=gr;
			this.x=x;
			this.y=y;
			this.speedX=speedX;
			this.speedY=speedY;
			this.mass=mass;
			this.charge=charge;
			this.time=time;
			this.springiness=springiness;
			this.speedLight=speedLight;
			this.diameter=diameter;
			this.В=В;
			energy = 0;
			d = 0;
			color = new Pen(Color.White);
			ColorDef();
		}
		
		public частица(Graphics gr, double x, double y, double speedX, double speedY, double mass, double charge, double time, int diameter, double energy, bool springiness, bool speedLight, int В)
		{
			this.gr=gr;
			this.x=x;
			this.y=y;
			this.speedX=speedX;
			this.speedY=speedY;
			this.mass=mass;
			this.charge=charge;
			this.time=time;
			this.springiness=springiness;
			this.speedLight=speedLight;
			this.diameter=diameter;
			this.energy=energy;
			this.В=В;
			d = 0;
			color = new Pen(Color.White);
			ColorDef();
		}
		
		public void Draw(int H, int W)
		{
			if(x > (2*W) || x < (-1*W) )x = W/2;
			if(y > (2*H) || y < (-1*H) )y = H/2;
			if(x < 0 || x >= 0 )
			{
				if(y < 0 || y >= 0 )
				{
					if(diameter == 10 || diameter == 2)
					{
						area = new RectangleF(Convert.ToInt32(x)-(diameter/2),Convert.ToInt32(y)-(diameter/2),diameter,diameter);
						gr.FillEllipse(color.Brush,area);
						area = new RectangleF(Convert.ToInt32(x+W)-(diameter/2),Convert.ToInt32(y)-(diameter/2),diameter,diameter);
						gr.FillEllipse(color.Brush,area);
						area = new RectangleF(Convert.ToInt32(x-W)-(diameter/2),Convert.ToInt32(y)-(diameter/2),diameter,diameter);
						gr.FillEllipse(color.Brush,area);
						area = new RectangleF(Convert.ToInt32(x)-(diameter/2),Convert.ToInt32(y+H)-(diameter/2),diameter,diameter);
						gr.FillEllipse(color.Brush,area);
						area = new RectangleF(Convert.ToInt32(x)-(diameter/2),Convert.ToInt32(y-H)-(diameter/2),diameter,diameter);
						gr.FillEllipse(color.Brush,area);
					}
					double Vec = Math.Pow(Math.Pow(speedX,2)+Math.Pow(speedY,2),1.0/2.0);
					double l = Math.Pow(Math.Pow(W,2)+Math.Pow(H,2),1.0/2.0)/8;
					if(diameter == 5 && Vec <= l)
					{
						gr.DrawLine(color,Convert.ToInt32(x1),Convert.ToInt32(y1),Convert.ToInt32(x),Convert.ToInt32(y));
					}
				}
				else
				{
					x = 0;
					y = 0;
					speedX = 0;
					speedY = 0;
				}
			}
			else
			{
				x = 0;
				y = 0;
				speedX = 0;
				speedY = 0;
			}
		}
		
		public void Move(double c,double ускорение)
		{
			speedX*=ускорение;
			speedY*=ускорение;
			if(diameter != 2)
			{
				if(!speedLight && c > 0)
				{
					if(diameter == 5)
					{
						if (d == 0)d = 1;
						if (d == 1)d = 2;
						if (d == 2)d = 0;
						x1 =x;
						y1=y;
						c=10;
					}
					double Vec = Math.Pow(Math.Pow(speedX,2)+Math.Pow(speedY,2),1.0/2.0);
					double V = (Vec*c)/(Vec+c);
					double Vx = speedX/Vec;
					double Vy = speedY/Vec;
					if(Vec != 0)
					{
						x+=V*Vx;
						y+=V*Vy;
					}
				}
				if(!speedLight && c < 0)
				{
					if(diameter == 5)
					{
						x1=x;
						y1=y;
						c=10;
					}
					double Vec = Math.Pow(Math.Pow(speedX,2)+Math.Pow(speedY,2),1.0/2.0);
					double V = (Vec*c)/(Vec-c);
					double Vx = speedX/Vec;
					double Vy = speedY/Vec;
					if(Vec != 0)
					{
						x+=V*Vx;
						y+=V*Vy;
					}
				}
				if(speedLight && c != 0)
				{
					x+=speedX*В;
					y+=speedY*В;
				}
			}
			time-=1;
		}
		
		public void ColorDef()
		{
			if(mass == 0)
			{
				if(charge < 0.01 && charge > -0.01)
				{
					color.Color = Color.FromArgb(255,255,255,255);
				}
				if(charge > 0.01)
				{
					color.Color = Color.FromArgb(255,255,0,0);
				}
				if(charge < -0.01)
				{
					color.Color = Color.FromArgb(255,0,255,127);
				}
				
			}
			if(mass > 0)
			{
				if(charge < 0.01 && charge > -0.01)
				{
					color.Color = Color.FromArgb(255,0,0,255);
				}
				if(charge > 0.01)
				{
					color.Color = Color.FromArgb(255,255,0,255);
				}
				if(charge < -0.01)
				{
					color.Color = Color.FromArgb(255,0,255,255);
				}
			}
			if(mass < 0)
			{
				if(charge < 0.01 && charge > -0.01)
				{
					color.Color = Color.FromArgb(255,255,255,0);
				}
				if(charge > 0.01)
				{
					color.Color = Color.FromArgb(255,255,127,0);
				}
				if(charge < -0.01)
				{
					color.Color = Color.FromArgb(255,0,255,0);
				}
			}
			if(diameter == 5)
			{
				if(mass == 0)
				{
					color.Color = Color.FromArgb(255,0,191,127);
					color.Width = 2;
				}
				if(charge == 0)
				{
					color.Color = Color.FromArgb(255,127,127,127);
					color.Width = 2;
				}
			}
		}
	}
}