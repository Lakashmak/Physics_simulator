using System;
using System.Drawing;
using System.Windows.Forms;

namespace симулятор_физики
{
	public partial class Menu : Form
	{
		
		public Menu()
		{
			InitializeComponent();
			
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
