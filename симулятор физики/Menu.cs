using System;
using System.Drawing;
using System.Windows.Forms;

namespace симулятор_физики
{
	public partial class Menu : Form
	{
		Image im;
		public Menu()
		{
			InitializeComponent();
			groupBox1.Parent = pictureBox1;
			groupBox1.BackColor = Color.Transparent;
			label1.Parent = pictureBox1;
			label1.BackColor = Color.Transparent;
			im = (Image)pictureBox1.Image.Clone();
		}
		private void Menu_SizeChanged(object sender, EventArgs e)
		{
			if(pictureBox1.Width > 0 && pictureBox1.Height > 0) pictureBox1.Image = new Bitmap(pictureBox1.Width, pictureBox1.Height);
			Graphics gr = Graphics.FromImage(pictureBox1.Image);
			gr.DrawImage(im, 0, 0, pictureBox1.Width * 309/308, pictureBox1.Height *275/274);
		}

		void Button1Click(object sender, EventArgs e)
		{
			MainForm play = new MainForm();
			play.Show();
		}
		void Button2Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
		void Button3Click(object sender, EventArgs e)
		{
			MainForm2 play = new MainForm2();
			play.Show();
		}
        void button4_Click(object sender, EventArgs e)
        {
			MainForm3 play = new MainForm3();
			play.Show();
		}
    }
}
