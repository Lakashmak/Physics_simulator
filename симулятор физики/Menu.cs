/*
 * Сделано в SharpDevelop.
 * Пользователь: Лаврентий
 * Дата: 14.02.2020
 * Время: 14:56
 * 
 * Для изменения этого шаблона используйте Сервис | Настройка | Кодирование | Правка стандартных заголовков.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace симулятор_физики
{
	/// <summary>
	/// Description of Menu.
	/// </summary>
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
	}
}
