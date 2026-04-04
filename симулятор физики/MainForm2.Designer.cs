/*
 * Создано в SharpDevelop.
 * Пользователь: Лаврентий
 * Дата: 19.04.2020
 * Время: 22:47
 * 
 * Для изменения этого шаблона используйте меню "Инструменты | Параметры | Кодирование | Стандартные заголовки".
 */
namespace симулятор_физики
{
	partial class MainForm2
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.Timer timer1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox textBox1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox textBox2;
		private System.Windows.Forms.TextBox textBox3;
		private System.Windows.Forms.Timer timer2;
		private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label6;
        int button1Rigth;
        int button2Rigth;
        int button3Rigth;
        int button4Rigth;
        int button5Rigth;
        int button6Rigth;
        int label1Rigth;
		int label2Rigth;
		int label3Rigth;
		int label4Rigth;
        int label5Rigth;
        int label6Rigth;
        int textBox1Rigth;
        int textBox2Rigth;
		int textBox3Rigth;
        int textBox4Rigth;

        /// <summary>
        /// Disposes resources used by the form.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
		{
			if (disposing) 
			{
				if (components != null) 
				{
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.button6 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(10000, 10000);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.PictureBox1MouseClick);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            // 
            // timer1
            // 
            this.timer1.Interval = 1;
            this.timer1.Tick += new System.EventHandler(this.Timer1Tick);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(1053, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Количество клеток:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(1142, 31);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(44, 20);
            this.textBox1.TabIndex = 2;
            this.textBox1.Text = "10";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(1053, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 22);
            this.label2.TabIndex = 3;
            this.label2.Text = "размер клеток:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1053, 57);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(164, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "задать размер / очистить";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(1053, 86);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(78, 36);
            this.button2.TabIndex = 5;
            this.button2.Text = "пауза";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.Button2Click);
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(1053, 163);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 18);
            this.label3.TabIndex = 6;
            this.label3.Text = "фазовая высота";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(1053, 205);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 18);
            this.label4.TabIndex = 7;
            this.label4.Text = "фазовая скорость";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(1055, 182);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 8;
            this.textBox2.Text = "5";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(1055, 226);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 20);
            this.textBox3.TabIndex = 9;
            this.textBox3.Text = "0";
            // 
            // timer2
            // 
            this.timer2.Interval = 1;
            this.timer2.Tick += new System.EventHandler(this.Timer2Tick);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(1053, 296);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 10;
            this.button3.Text = "сетка";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.Button3Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(1127, 296);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 11;
            this.button4.Text = "режим";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(1142, 128);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 23);
            this.button5.TabIndex = 12;
            this.button5.Text = "присвоить";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(1053, 249);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(149, 18);
            this.label5.TabIndex = 7;
            this.label5.Text = "коэффициент приломления";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(1055, 270);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(100, 20);
            this.textBox4.TabIndex = 9;
            this.textBox4.Text = "1";
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(1053, 133);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 18);
            this.label6.TabIndex = 6;
            this.label6.Text = "режим нажатия";
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(1134, 86);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(83, 36);
            this.button6.TabIndex = 13;
            this.button6.Text = "развернуть время";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // MainForm2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1225, 576);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "MainForm2";
            this.ShowIcon = false;
            this.Text = "Симулятор волн";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		void InitializeComponent2()
		{
			button1Rigth = this.Width - button1.Left;
			button2Rigth = this.Width - button2.Left;
            button3Rigth = this.Width - button3.Left;
            button4Rigth = this.Width - button4.Left;
            button5Rigth = this.Width - button5.Left;
            button6Rigth = this.Width - button6.Left;
            label1Rigth = this.Width - label1.Left;
            label2Rigth = this.Width - label2.Left;
            label3Rigth = this.Width - label3.Left;
			label4Rigth = this.Width - label4.Left;
            label5Rigth = this.Width - label5.Left;
            label6Rigth = this.Width - label6.Left;
            textBox1Rigth = this.Width - textBox1.Left;
            textBox2Rigth = this.Width - textBox2.Left;
			textBox3Rigth = this.Width - textBox3.Left;
            textBox4Rigth = this.Width - textBox4.Left;
        }
		
		void Сдвиг()
        {
            button1.Left = this.Width - button1Rigth;
            button2.Left = this.Width - button2Rigth;
            button3.Left = this.Width - button3Rigth;
            button4.Left = this.Width - button4Rigth;
            button5.Left = this.Width - button5Rigth;
            button6.Left = this.Width - button6Rigth;
            label1.Left = this.Width - label1Rigth;
            label2.Left = this.Width - label2Rigth;
            label3.Left = this.Width - label3Rigth;
            label4.Left = this.Width - label4Rigth;
            label5.Left = this.Width - label5Rigth;
            label6.Left = this.Width - label6Rigth;
            textBox1.Left = this.Width - textBox1Rigth;
            textBox2.Left = this.Width - textBox2Rigth;
            textBox3.Left = this.Width - textBox3Rigth;
            textBox4.Left = this.Width - textBox4Rigth;
            pictureBox1.Width = (this.Width - 195) - ((this.Width - 195) % SizeCell);
			pictureBox1.Height = (this.Height - 39) - ((this.Height - 39) % SizeCell);
		}

        private System.Windows.Forms.Button button6;
    }
}
