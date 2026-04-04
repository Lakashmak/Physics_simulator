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
		public double скоростьX;
		public double скоростьY;
		public double масса;
		public double заряд;
		public double время;
		public bool упругость;
		public bool скоросветность;
		public double энергия;
		public int диаметор;
		public int В;
		public int d;
		public Pen цвет;
		public Graphics gr;
		public RectangleF облость;


		public частица(Graphics gr, double x, double y, double скоростьX, double скоростьY, double масса, double заряд, double время, int диаметор, bool упругость, bool скоросветность, int В)
		{
			this.gr=gr;
			this.x=x;
			this.y=y;
			this.скоростьX=скоростьX;
			this.скоростьY=скоростьY;
			this.масса=масса;
			this.заряд=заряд;
			this.время=время;
			this.упругость=упругость;
			this.скоросветность=скоросветность;
			this.диаметор=диаметор;
			this.В=В;
			энергия = 0;
			d = 0;
			цвет = new Pen(Color.White);
			Цвет();
		}
		
		public частица(Graphics gr, double x, double y, double скоростьX, double скоростьY, double масса, double заряд, double время, int диаметор, double энергия, bool упругость, bool скоросветность, int В)
		{
			this.gr=gr;
			this.x=x;
			this.y=y;
			this.скоростьX=скоростьX;
			this.скоростьY=скоростьY;
			this.масса=масса;
			this.заряд=заряд;
			this.время=время;
			this.упругость=упругость;
			this.скоросветность=скоросветность;
			this.диаметор=диаметор;
			this.энергия=энергия;
			this.В=В;
			d = 0;
			цвет = new Pen(Color.White);
			Цвет();
		}
		
		public void Draw(int H, int W)
		{
			if(x > (2*W) || x < (-1*W) )x = W/2;
			if(y > (2*H) || y < (-1*H) )y = H/2;
			if(x < 0 || x >= 0 )
			{
				if(y < 0 || y >= 0 )
				{
					if(диаметор == 10 || диаметор == 2)
					{
						облость = new RectangleF(Convert.ToInt32(x)-(диаметор/2),Convert.ToInt32(y)-(диаметор/2),диаметор,диаметор);
						gr.FillEllipse(цвет.Brush,облость);
						облость = new RectangleF(Convert.ToInt32(x+W)-(диаметор/2),Convert.ToInt32(y)-(диаметор/2),диаметор,диаметор);
						gr.FillEllipse(цвет.Brush,облость);
						облость = new RectangleF(Convert.ToInt32(x-W)-(диаметор/2),Convert.ToInt32(y)-(диаметор/2),диаметор,диаметор);
						gr.FillEllipse(цвет.Brush,облость);
						облость = new RectangleF(Convert.ToInt32(x)-(диаметор/2),Convert.ToInt32(y+H)-(диаметор/2),диаметор,диаметор);
						gr.FillEllipse(цвет.Brush,облость);
						облость = new RectangleF(Convert.ToInt32(x)-(диаметор/2),Convert.ToInt32(y-H)-(диаметор/2),диаметор,диаметор);
						gr.FillEllipse(цвет.Brush,облость);
					}
					double Vec = Math.Pow(Math.Pow(скоростьX,2)+Math.Pow(скоростьY,2),1.0/2.0);
					double l = Math.Pow(Math.Pow(W,2)+Math.Pow(H,2),1.0/2.0)/8;
					if(диаметор == 5 && Vec <= l)
					{
						gr.DrawLine(цвет,Convert.ToInt32(x1),Convert.ToInt32(y1),Convert.ToInt32(x),Convert.ToInt32(y));
					}
				}
				else
				{
					x = 0;
					y = 0;
					скоростьX = 0;
					скоростьY = 0;
				}
			}
			else
			{
				x = 0;
				y = 0;
				скоростьX = 0;
				скоростьY = 0;
			}
		}
		
		public void Движ(double c,double ускорение)
		{
			скоростьX*=ускорение;
			скоростьY*=ускорение;
			if(диаметор != 2)
			{
				if(!скоросветность && c > 0)
				{
					if(диаметор == 5)
					{
						if (d == 0)d = 1;
						if (d == 1)d = 2;
						if (d == 2)d = 0;
						x1 =x;
						y1=y;
						c=10;
					}
					double Vec = Math.Pow(Math.Pow(скоростьX,2)+Math.Pow(скоростьY,2),1.0/2.0);
					double V = (Vec*c)/(Vec+c);
					double Vx = скоростьX/Vec;
					double Vy = скоростьY/Vec;
					if(Vec != 0)
					{
						x+=V*Vx;
						y+=V*Vy;
					}
				}
				if(!скоросветность && c < 0)
				{
					if(диаметор == 5)
					{
						x1=x;
						y1=y;
						c=10;
					}
					double Vec = Math.Pow(Math.Pow(скоростьX,2)+Math.Pow(скоростьY,2),1.0/2.0);
					double V = (Vec*c)/(Vec-c);
					double Vx = скоростьX/Vec;
					double Vy = скоростьY/Vec;
					if(Vec != 0)
					{
						x+=V*Vx;
						y+=V*Vy;
					}
				}
				if(скоросветность && c != 0)
				{
					x+=скоростьX*В;
					y+=скоростьY*В;
				}
			}
			время-=1;
		}
		
		public void Цвет()
		{
			if(масса == 0)
			{
				if(заряд < 0.01 && заряд > -0.01)
				{
					цвет.Color = Color.FromArgb(255,255,255,255);
				}
				if(заряд > 0.01)
				{
					цвет.Color = Color.FromArgb(255,255,0,0);
				}
				if(заряд < -0.01)
				{
					цвет.Color = Color.FromArgb(255,0,255,127);
				}
				
			}
			if(масса > 0)
			{
				if(заряд < 0.01 && заряд > -0.01)
				{
					цвет.Color = Color.FromArgb(255,0,0,255);
				}
				if(заряд > 0.01)
				{
					цвет.Color = Color.FromArgb(255,255,0,255);
				}
				if(заряд < -0.01)
				{
					цвет.Color = Color.FromArgb(255,0,255,255);
				}
			}
			if(масса < 0)
			{
				if(заряд < 0.01 && заряд > -0.01)
				{
					цвет.Color = Color.FromArgb(255,255,255,0);
				}
				if(заряд > 0.01)
				{
					цвет.Color = Color.FromArgb(255,255,127,0);
				}
				if(заряд < -0.01)
				{
					цвет.Color = Color.FromArgb(255,0,255,0);
				}
			}
			if(диаметор == 5)
			{
				if(масса == 0)
				{
					цвет.Color = Color.FromArgb(255,0,191,127);
					цвет.Width = 2;
				}
				if(заряд == 0)
				{
					цвет.Color = Color.FromArgb(255,127,127,127);
					цвет.Width = 2;
				}
			}
		}
	}
}