/*
 * Created by SharpDevelop.
 * User: Microsoft
 * Date: 15.07.2019
 * Time: 20:50
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace симулятор_физики
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.textBox4 = new System.Windows.Forms.TextBox();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.textBox5 = new System.Windows.Forms.TextBox();
			this.textBox6 = new System.Windows.Forms.TextBox();
			this.textBox7 = new System.Windows.Forms.TextBox();
			this.textBox8 = new System.Windows.Forms.TextBox();
			this.textBox9 = new System.Windows.Forms.TextBox();
			this.textBox10 = new System.Windows.Forms.TextBox();
			this.button5 = new System.Windows.Forms.Button();
			this.label10 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.button6 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.button8 = new System.Windows.Forms.Button();
			this.label13 = new System.Windows.Forms.Label();
			this.button9 = new System.Windows.Forms.Button();
			this.button10 = new System.Windows.Forms.Button();
			this.button11 = new System.Windows.Forms.Button();
			this.button12 = new System.Windows.Forms.Button();
			this.button13 = new System.Windows.Forms.Button();
			this.textBox11 = new System.Windows.Forms.TextBox();
			this.button14 = new System.Windows.Forms.Button();
			this.label14 = new System.Windows.Forms.Label();
			this.button15 = new System.Windows.Forms.Button();
			this.button16 = new System.Windows.Forms.Button();
			this.button17 = new System.Windows.Forms.Button();
			this.button18 = new System.Windows.Forms.Button();
			this.button19 = new System.Windows.Forms.Button();
			this.button20 = new System.Windows.Forms.Button();
			this.timer2 = new System.Windows.Forms.Timer(this.components);
			this.button22 = new System.Windows.Forms.Button();
			this.textBox12 = new System.Windows.Forms.TextBox();
			this.button21 = new System.Windows.Forms.Button();
			this.label15 = new System.Windows.Forms.Label();
			this.textBox13 = new System.Windows.Forms.TextBox();
			this.label16 = new System.Windows.Forms.Label();
			this.label17 = new System.Windows.Forms.Label();
			this.textBox14 = new System.Windows.Forms.TextBox();
			this.button23 = new System.Windows.Forms.Button();
			this.button24 = new System.Windows.Forms.Button();
			this.button25 = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// pictureBox1
			// 
			this.pictureBox1.Location = new System.Drawing.Point(0, 0);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(865, 692);
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			this.pictureBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.PictureBox1MouseClick);
			this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PictureBox1MouseMove);
			// 
			// timer1
			// 
			this.timer1.Interval = 1;
			this.timer1.Tick += new System.EventHandler(this.Timer1Tick);
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(887, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(100, 23);
			this.label1.TabIndex = 1;
			this.label1.Text = "масса";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(887, 58);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "заряд";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// textBox1
			// 
			this.textBox1.Location = new System.Drawing.Point(887, 35);
			this.textBox1.Multiline = true;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(100, 20);
			this.textBox1.TabIndex = 2;
			this.textBox1.Text = "1";
			// 
			// textBox2
			// 
			this.textBox2.Location = new System.Drawing.Point(887, 84);
			this.textBox2.Multiline = true;
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(100, 20);
			this.textBox2.TabIndex = 2;
			this.textBox2.Text = "0";
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(887, 159);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 23);
			this.button1.TabIndex = 3;
			this.button1.Text = "макс. скорость";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// textBox3
			// 
			this.textBox3.Location = new System.Drawing.Point(887, 188);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(100, 20);
			this.textBox3.TabIndex = 4;
			this.textBox3.Text = "10";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(887, 107);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(100, 23);
			this.label3.TabIndex = 1;
			this.label3.Text = "время жизни";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// textBox4
			// 
			this.textBox4.Location = new System.Drawing.Point(887, 133);
			this.textBox4.Multiline = true;
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new System.Drawing.Size(100, 20);
			this.textBox4.TabIndex = 2;
			this.textBox4.Text = "1000000000";
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(887, 330);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 23);
			this.button2.TabIndex = 5;
			this.button2.Text = "очистеть";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.Button2Click);
			// 
			// button3
			// 
			this.button3.Location = new System.Drawing.Point(1099, 64);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(102, 23);
			this.button3.TabIndex = 6;
			this.button3.Text = "не закреплена";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.Button3Click);
			// 
			// button4
			// 
			this.button4.Location = new System.Drawing.Point(887, 301);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(100, 23);
			this.button4.TabIndex = 7;
			this.button4.Text = "добавить";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(this.Button4Click);
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(993, 9);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(100, 23);
			this.label4.TabIndex = 8;
			this.label4.Text = "<--- заменить на";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(993, 38);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(100, 17);
			this.label5.TabIndex = 9;
			this.label5.Text = "заменить что";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label6
			// 
			this.label6.Location = new System.Drawing.Point(993, 58);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(100, 23);
			this.label6.TabIndex = 10;
			this.label6.Text = "от               до";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label7
			// 
			this.label7.Location = new System.Drawing.Point(993, 81);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(100, 23);
			this.label7.TabIndex = 1;
			this.label7.Text = "масса";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label8
			// 
			this.label8.Location = new System.Drawing.Point(995, 133);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(100, 23);
			this.label8.TabIndex = 1;
			this.label8.Text = "заряд";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label9
			// 
			this.label9.Location = new System.Drawing.Point(995, 185);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(100, 23);
			this.label9.TabIndex = 1;
			this.label9.Text = "время жизни";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// textBox5
			// 
			this.textBox5.Location = new System.Drawing.Point(993, 107);
			this.textBox5.Multiline = true;
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new System.Drawing.Size(48, 20);
			this.textBox5.TabIndex = 11;
			this.textBox5.Text = "1";
			// 
			// textBox6
			// 
			this.textBox6.Location = new System.Drawing.Point(1047, 107);
			this.textBox6.Multiline = true;
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new System.Drawing.Size(48, 20);
			this.textBox6.TabIndex = 11;
			this.textBox6.Text = "1";
			// 
			// textBox7
			// 
			this.textBox7.Location = new System.Drawing.Point(993, 159);
			this.textBox7.Multiline = true;
			this.textBox7.Name = "textBox7";
			this.textBox7.Size = new System.Drawing.Size(48, 20);
			this.textBox7.TabIndex = 11;
			this.textBox7.Text = "0";
			// 
			// textBox8
			// 
			this.textBox8.Location = new System.Drawing.Point(1047, 159);
			this.textBox8.Multiline = true;
			this.textBox8.Name = "textBox8";
			this.textBox8.Size = new System.Drawing.Size(48, 20);
			this.textBox8.TabIndex = 11;
			this.textBox8.Text = "0";
			// 
			// textBox9
			// 
			this.textBox9.Location = new System.Drawing.Point(993, 211);
			this.textBox9.Multiline = true;
			this.textBox9.Name = "textBox9";
			this.textBox9.Size = new System.Drawing.Size(48, 20);
			this.textBox9.TabIndex = 11;
			this.textBox9.Text = "1000000";
			// 
			// textBox10
			// 
			this.textBox10.Location = new System.Drawing.Point(1047, 211);
			this.textBox10.Multiline = true;
			this.textBox10.Name = "textBox10";
			this.textBox10.Size = new System.Drawing.Size(48, 20);
			this.textBox10.TabIndex = 11;
			this.textBox10.Text = "1000000000";
			// 
			// button5
			// 
			this.button5.Location = new System.Drawing.Point(993, 301);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(102, 23);
			this.button5.TabIndex = 12;
			this.button5.Text = "заменить";
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(this.Button5Click);
			// 
			// label10
			// 
			this.label10.Location = new System.Drawing.Point(887, 387);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(326, 93);
			this.label10.TabIndex = 13;
			this.label10.Text = "МАССА";
			// 
			// label11
			// 
			this.label11.Location = new System.Drawing.Point(887, 480);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(326, 93);
			this.label11.TabIndex = 14;
			this.label11.Text = "ЗАРЯД";
			// 
			// label12
			// 
			this.label12.Location = new System.Drawing.Point(887, 666);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(208, 15);
			this.label12.TabIndex = 15;
			this.label12.Text = "частиц: 0";
			// 
			// button6
			// 
			this.button6.Location = new System.Drawing.Point(993, 243);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(102, 23);
			this.button6.TabIndex = 16;
			this.button6.Text = "объеденять";
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(this.Button6Click);
			// 
			// button7
			// 
			this.button7.Location = new System.Drawing.Point(887, 243);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(100, 23);
			this.button7.TabIndex = 17;
			this.button7.Text = "не выделять";
			this.button7.UseVisualStyleBackColor = true;
			this.button7.Click += new System.EventHandler(this.Button7Click);
			// 
			// button8
			// 
			this.button8.Location = new System.Drawing.Point(1099, 301);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(102, 23);
			this.button8.TabIndex = 18;
			this.button8.Text = "пауза";
			this.button8.UseVisualStyleBackColor = true;
			this.button8.Click += new System.EventHandler(this.Button8Click);
			// 
			// label13
			// 
			this.label13.Location = new System.Drawing.Point(887, 573);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(326, 93);
			this.label13.TabIndex = 19;
			this.label13.Text = "ИМПУЛЬС";
			// 
			// button9
			// 
			this.button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.button9.Location = new System.Drawing.Point(1099, 243);
			this.button9.Name = "button9";
			this.button9.Size = new System.Drawing.Size(102, 23);
			this.button9.TabIndex = 20;
			this.button9.Text = "хронить заряд";
			this.button9.UseVisualStyleBackColor = true;
			this.button9.Click += new System.EventHandler(this.Button9Click);
			// 
			// button10
			// 
			this.button10.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.button10.Location = new System.Drawing.Point(887, 214);
			this.button10.Name = "button10";
			this.button10.Size = new System.Drawing.Size(100, 23);
			this.button10.TabIndex = 21;
			this.button10.Text = "рандомный спавн";
			this.button10.UseVisualStyleBackColor = true;
			this.button10.Click += new System.EventHandler(this.Button10Click);
			// 
			// button11
			// 
			this.button11.Location = new System.Drawing.Point(1099, 272);
			this.button11.Name = "button11";
			this.button11.Size = new System.Drawing.Size(102, 23);
			this.button11.TabIndex = 22;
			this.button11.Text = "обнулить всё";
			this.button11.UseVisualStyleBackColor = true;
			this.button11.Click += new System.EventHandler(this.Button11Click);
			// 
			// button12
			// 
			this.button12.Location = new System.Drawing.Point(993, 330);
			this.button12.Name = "button12";
			this.button12.Size = new System.Drawing.Size(102, 23);
			this.button12.TabIndex = 23;
			this.button12.Text = "отоброжать поля";
			this.button12.UseVisualStyleBackColor = true;
			this.button12.Click += new System.EventHandler(this.Button12Click);
			// 
			// button13
			// 
			this.button13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.button13.Location = new System.Drawing.Point(1036, 666);
			this.button13.Name = "button13";
			this.button13.Size = new System.Drawing.Size(69, 24);
			this.button13.TabIndex = 24;
			this.button13.Text = "мин. част.";
			this.button13.UseVisualStyleBackColor = true;
			this.button13.Click += new System.EventHandler(this.Button13Click);
			// 
			// textBox11
			// 
			this.textBox11.Location = new System.Drawing.Point(979, 666);
			this.textBox11.Multiline = true;
			this.textBox11.Name = "textBox11";
			this.textBox11.Size = new System.Drawing.Size(51, 24);
			this.textBox11.TabIndex = 25;
			this.textBox11.Text = "0";
			// 
			// button14
			// 
			this.button14.Location = new System.Drawing.Point(1099, 35);
			this.button14.Name = "button14";
			this.button14.Size = new System.Drawing.Size(102, 23);
			this.button14.TabIndex = 26;
			this.button14.Text = "определённые";
			this.button14.UseVisualStyleBackColor = true;
			this.button14.Click += new System.EventHandler(this.Button14Click);
			// 
			// label14
			// 
			this.label14.Location = new System.Drawing.Point(1099, 9);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(100, 23);
			this.label14.TabIndex = 27;
			this.label14.Text = "настройки спавна";
			this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// button15
			// 
			this.button15.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.button15.Location = new System.Drawing.Point(1111, 667);
			this.button15.Name = "button15";
			this.button15.Size = new System.Drawing.Size(102, 23);
			this.button15.TabIndex = 28;
			this.button15.Text = "края: отрожать";
			this.button15.UseVisualStyleBackColor = true;
			this.button15.Click += new System.EventHandler(this.Button15Click);
			// 
			// button16
			// 
			this.button16.Location = new System.Drawing.Point(1099, 93);
			this.button16.Name = "button16";
			this.button16.Size = new System.Drawing.Size(102, 23);
			this.button16.TabIndex = 29;
			this.button16.Text = "упругая";
			this.button16.UseVisualStyleBackColor = true;
			this.button16.Click += new System.EventHandler(this.Button16Click);
			// 
			// button17
			// 
			this.button17.Location = new System.Drawing.Point(1099, 122);
			this.button17.Name = "button17";
			this.button17.Size = new System.Drawing.Size(102, 23);
			this.button17.TabIndex = 30;
			this.button17.Text = "не световая";
			this.button17.UseVisualStyleBackColor = true;
			this.button17.Click += new System.EventHandler(this.Button17Click);
			// 
			// button18
			// 
			this.button18.Location = new System.Drawing.Point(887, 272);
			this.button18.Name = "button18";
			this.button18.Size = new System.Drawing.Size(100, 23);
			this.button18.TabIndex = 31;
			this.button18.Text = "обнулить массу";
			this.button18.UseVisualStyleBackColor = true;
			this.button18.Click += new System.EventHandler(this.Button18Click);
			// 
			// button19
			// 
			this.button19.Location = new System.Drawing.Point(993, 272);
			this.button19.Name = "button19";
			this.button19.Size = new System.Drawing.Size(102, 23);
			this.button19.TabIndex = 32;
			this.button19.Text = "обнулить заряд";
			this.button19.UseVisualStyleBackColor = true;
			this.button19.Click += new System.EventHandler(this.Button19Click);
			// 
			// button20
			// 
			this.button20.Location = new System.Drawing.Point(1099, 330);
			this.button20.Name = "button20";
			this.button20.Size = new System.Drawing.Size(102, 23);
			this.button20.TabIndex = 33;
			this.button20.Text = "время вперёд";
			this.button20.UseVisualStyleBackColor = true;
			this.button20.Click += new System.EventHandler(this.Button20Click);
			// 
			// timer2
			// 
			this.timer2.Interval = 1;
			this.timer2.Tick += new System.EventHandler(this.Timer2Tick);
			// 
			// button22
			// 
			this.button22.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.button22.Location = new System.Drawing.Point(1099, 159);
			this.button22.Name = "button22";
			this.button22.Size = new System.Drawing.Size(102, 23);
			this.button22.TabIndex = 35;
			this.button22.Text = "ускорение частиц";
			this.button22.UseVisualStyleBackColor = true;
			this.button22.Click += new System.EventHandler(this.Button22Click);
			// 
			// textBox12
			// 
			this.textBox12.Location = new System.Drawing.Point(1099, 185);
			this.textBox12.Multiline = true;
			this.textBox12.Name = "textBox12";
			this.textBox12.Size = new System.Drawing.Size(100, 20);
			this.textBox12.TabIndex = 2;
			this.textBox12.Text = "1";
			// 
			// button21
			// 
			this.button21.Location = new System.Drawing.Point(1099, 359);
			this.button21.Name = "button21";
			this.button21.Size = new System.Drawing.Size(102, 23);
			this.button21.TabIndex = 36;
			this.button21.Text = "отмотать";
			this.button21.UseVisualStyleBackColor = true;
			this.button21.Click += new System.EventHandler(this.Button21Click);
			// 
			// label15
			// 
			this.label15.Location = new System.Drawing.Point(887, 359);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(100, 23);
			this.label15.TabIndex = 37;
			this.label15.Text = "кадр: 0";
			this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// textBox13
			// 
			this.textBox13.Location = new System.Drawing.Point(995, 359);
			this.textBox13.Multiline = true;
			this.textBox13.Name = "textBox13";
			this.textBox13.Size = new System.Drawing.Size(100, 23);
			this.textBox13.TabIndex = 38;
			this.textBox13.Text = "0";
			// 
			// label16
			// 
			this.label16.Location = new System.Drawing.Point(1084, 189);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(15, 13);
			this.label16.TabIndex = 39;
			this.label16.Text = "x";
			this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label17
			// 
			this.label17.Location = new System.Drawing.Point(980, 391);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(15, 13);
			this.label17.TabIndex = 39;
			this.label17.Text = "x";
			this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// textBox14
			// 
			this.textBox14.Location = new System.Drawing.Point(995, 388);
			this.textBox14.Multiline = true;
			this.textBox14.Name = "textBox14";
			this.textBox14.Size = new System.Drawing.Size(100, 23);
			this.textBox14.TabIndex = 38;
			this.textBox14.Text = "1";
			// 
			// button23
			// 
			this.button23.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.button23.Location = new System.Drawing.Point(1099, 388);
			this.button23.Name = "button23";
			this.button23.Size = new System.Drawing.Size(102, 23);
			this.button23.TabIndex = 40;
			this.button23.Text = "ускорение времяни";
			this.button23.UseVisualStyleBackColor = true;
			this.button23.Click += new System.EventHandler(this.Button23Click);
			// 
			// button24
			// 
			this.button24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.button24.Location = new System.Drawing.Point(1099, 417);
			this.button24.Name = "button24";
			this.button24.Size = new System.Drawing.Size(102, 23);
			this.button24.TabIndex = 41;
			this.button24.Text = "гравитация: вкл";
			this.button24.UseVisualStyleBackColor = true;
			this.button24.Click += new System.EventHandler(this.button24_Click);
			// 
			// button25
			// 
			this.button25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.button25.Location = new System.Drawing.Point(1099, 446);
			this.button25.Name = "button25";
			this.button25.Size = new System.Drawing.Size(102, 23);
			this.button25.TabIndex = 42;
			this.button25.Text = "элект-тизм: вкл";
			this.button25.UseVisualStyleBackColor = true;
			this.button25.Click += new System.EventHandler(this.button25_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1220, 692);
			this.Controls.Add(this.button25);
			this.Controls.Add(this.button24);
			this.Controls.Add(this.button23);
			this.Controls.Add(this.label17);
			this.Controls.Add(this.label16);
			this.Controls.Add(this.textBox14);
			this.Controls.Add(this.textBox13);
			this.Controls.Add(this.label15);
			this.Controls.Add(this.button21);
			this.Controls.Add(this.button22);
			this.Controls.Add(this.button20);
			this.Controls.Add(this.button19);
			this.Controls.Add(this.button18);
			this.Controls.Add(this.button17);
			this.Controls.Add(this.button16);
			this.Controls.Add(this.button15);
			this.Controls.Add(this.label14);
			this.Controls.Add(this.button14);
			this.Controls.Add(this.textBox11);
			this.Controls.Add(this.button13);
			this.Controls.Add(this.button12);
			this.Controls.Add(this.button11);
			this.Controls.Add(this.button10);
			this.Controls.Add(this.button9);
			this.Controls.Add(this.label13);
			this.Controls.Add(this.button8);
			this.Controls.Add(this.button7);
			this.Controls.Add(this.button6);
			this.Controls.Add(this.label12);
			this.Controls.Add(this.label11);
			this.Controls.Add(this.label10);
			this.Controls.Add(this.button5);
			this.Controls.Add(this.textBox10);
			this.Controls.Add(this.textBox9);
			this.Controls.Add(this.textBox8);
			this.Controls.Add(this.textBox7);
			this.Controls.Add(this.textBox6);
			this.Controls.Add(this.textBox5);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.button4);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.textBox3);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.textBox4);
			this.Controls.Add(this.textBox2);
			this.Controls.Add(this.label9);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.textBox12);
			this.Controls.Add(this.textBox1);
			this.Controls.Add(this.label8);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.pictureBox1);
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.Text = "Cимулятор частиц";
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
		private System.Windows.Forms.TextBox textBox12;
		private System.Windows.Forms.Button button22;
		private System.Windows.Forms.Timer timer2;
		private System.Windows.Forms.Button button20;
		private System.Windows.Forms.Button button19;
		private System.Windows.Forms.Button button18;
		private System.Windows.Forms.Button button17;
		private System.Windows.Forms.Button button16;
		private System.Windows.Forms.Button button15;
		private System.Windows.Forms.Label label14;
		private System.Windows.Forms.Button button14;
		private System.Windows.Forms.TextBox textBox11;
		private System.Windows.Forms.Button button13;
		private System.Windows.Forms.Button button12;
		private System.Windows.Forms.Button button11;
		private System.Windows.Forms.Button button10;
		private System.Windows.Forms.Button button9;
		private System.Windows.Forms.Label label13;
		private System.Windows.Forms.Button button8;
		private System.Windows.Forms.Button button7;
		private System.Windows.Forms.Button button6;
		private System.Windows.Forms.Label label12;
		private System.Windows.Forms.Label label11;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Button button5;
		private System.Windows.Forms.TextBox textBox10;
		private System.Windows.Forms.TextBox textBox9;
		private System.Windows.Forms.TextBox textBox8;
		private System.Windows.Forms.TextBox textBox7;
		private System.Windows.Forms.TextBox textBox6;
		private System.Windows.Forms.TextBox textBox5;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Button button4;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.TextBox textBox4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox textBox3;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.TextBox textBox2;
		private System.Windows.Forms.TextBox textBox1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Timer timer1;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.Button button21;
		private System.Windows.Forms.Label label15;
		private System.Windows.Forms.TextBox textBox13;
		private System.Windows.Forms.Label label16;
		private System.Windows.Forms.Label label17;
		private System.Windows.Forms.TextBox textBox14;
		private System.Windows.Forms.Button button23;
        private System.Windows.Forms.Button button24;
        private System.Windows.Forms.Button button25;
    }
}
