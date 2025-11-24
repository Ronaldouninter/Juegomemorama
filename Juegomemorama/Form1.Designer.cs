namespace Juegomemorama
{
    partial class Form1
    {
        // Declaración de controles
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox pic1;
        private System.Windows.Forms.PictureBox pic2;
        private System.Windows.Forms.PictureBox pic3;
        private System.Windows.Forms.PictureBox pic4;
        private System.Windows.Forms.PictureBox pic5;
        private System.Windows.Forms.PictureBox pic6;
        private System.Windows.Forms.PictureBox pic7;
        private System.Windows.Forms.PictureBox pic8;
        private System.Windows.Forms.PictureBox pic9;
        private System.Windows.Forms.PictureBox pic10;
        private System.Windows.Forms.PictureBox pic11;
        private System.Windows.Forms.PictureBox pic12;
        private System.Windows.Forms.PictureBox pic13;
        private System.Windows.Forms.PictureBox pic14;
        private System.Windows.Forms.PictureBox pic15;
        private System.Windows.Forms.PictureBox pic16;
        private System.Windows.Forms.PictureBox pic17;
        private System.Windows.Forms.PictureBox pic18;
        private System.Windows.Forms.PictureBox pic19;
        private System.Windows.Forms.PictureBox pic20;
        private System.Windows.Forms.PictureBox pic21;
        private System.Windows.Forms.PictureBox pic22;
        private System.Windows.Forms.PictureBox pic23;
        private System.Windows.Forms.PictureBox pic24;
        private System.Windows.Forms.PictureBox pic25;
        private System.Windows.Forms.PictureBox pic26;
        private System.Windows.Forms.PictureBox pic27;
        private System.Windows.Forms.PictureBox pic28;
        private System.Windows.Forms.PictureBox pic29;
        private System.Windows.Forms.PictureBox pic30;
        private System.Windows.Forms.PictureBox pic31;
        private System.Windows.Forms.PictureBox pic32;
        private System.Windows.Forms.PictureBox pic33;
        private System.Windows.Forms.PictureBox pic34;
        private System.Windows.Forms.PictureBox pic35;
        private System.Windows.Forms.PictureBox pic36;
        private System.Windows.Forms.Label labelTiempo;
        private System.Windows.Forms.Label labelIntentos;
        private System.Windows.Forms.Button buttonReiniciar;
        private System.Windows.Forms.Timer timerComparacion;
        private System.Windows.Forms.Timer timerCronometro;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Inicialización de los 36 PictureBox
            int size = 60, margin = 8;
            this.pic1 = new System.Windows.Forms.PictureBox();
            this.pic1.Name = "pic1";
            this.pic1.Size = new System.Drawing.Size(size, size);
            this.pic1.BackColor = System.Drawing.Color.Gray;
            this.pic1.Location = new System.Drawing.Point(20, 20);
            this.pic1.TabIndex = 0;
            this.pic1.TabStop = false;
            this.pic1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic1.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic1);

            this.pic2 = new System.Windows.Forms.PictureBox();
            this.pic2.Name = "pic2";
            this.pic2.Size = new System.Drawing.Size(size, size);
            this.pic2.BackColor = System.Drawing.Color.Gray;
            this.pic2.Location = new System.Drawing.Point(88, 20);
            this.pic2.TabIndex = 1;
            this.pic2.TabStop = false;
            this.pic2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic2.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic2);

            this.pic3 = new System.Windows.Forms.PictureBox();
            this.pic3.Name = "pic3";
            this.pic3.Size = new System.Drawing.Size(size, size);
            this.pic3.BackColor = System.Drawing.Color.Gray;
            this.pic3.Location = new System.Drawing.Point(156, 20);
            this.pic3.TabIndex = 2;
            this.pic3.TabStop = false;
            this.pic3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic3.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic3);

            this.pic4 = new System.Windows.Forms.PictureBox();
            this.pic4.Name = "pic4";
            this.pic4.Size = new System.Drawing.Size(size, size);
            this.pic4.BackColor = System.Drawing.Color.Gray;
            this.pic4.Location = new System.Drawing.Point(224, 20);
            this.pic4.TabIndex = 3;
            this.pic4.TabStop = false;
            this.pic4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic4.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic4);

            this.pic5 = new System.Windows.Forms.PictureBox();
            this.pic5.Name = "pic5";
            this.pic5.Size = new System.Drawing.Size(size, size);
            this.pic5.BackColor = System.Drawing.Color.Gray;
            this.pic5.Location = new System.Drawing.Point(292, 20);
            this.pic5.TabIndex = 4;
            this.pic5.TabStop = false;
            this.pic5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic5.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic5);

            this.pic6 = new System.Windows.Forms.PictureBox();
            this.pic6.Name = "pic6";
            this.pic6.Size = new System.Drawing.Size(size, size);
            this.pic6.BackColor = System.Drawing.Color.Gray;
            this.pic6.Location = new System.Drawing.Point(360, 20);
            this.pic6.TabIndex = 5;
            this.pic6.TabStop = false;
            this.pic6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic6.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic6);

            this.pic7 = new System.Windows.Forms.PictureBox();
            this.pic7.Name = "pic7";
            this.pic7.Size = new System.Drawing.Size(size, size);
            this.pic7.BackColor = System.Drawing.Color.Gray;
            this.pic7.Location = new System.Drawing.Point(20, 88);
            this.pic7.TabIndex = 6;
            this.pic7.TabStop = false;
            this.pic7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic7.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic7);

            this.pic8 = new System.Windows.Forms.PictureBox();
            this.pic8.Name = "pic8";
            this.pic8.Size = new System.Drawing.Size(size, size);
            this.pic8.BackColor = System.Drawing.Color.Gray;
            this.pic8.Location = new System.Drawing.Point(88, 88);
            this.pic8.TabIndex = 7;
            this.pic8.TabStop = false;
            this.pic8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic8.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic8);

            this.pic9 = new System.Windows.Forms.PictureBox();
            this.pic9.Name = "pic9";
            this.pic9.Size = new System.Drawing.Size(size, size);
            this.pic9.BackColor = System.Drawing.Color.Gray;
            this.pic9.Location = new System.Drawing.Point(156, 88);
            this.pic9.TabIndex = 8;
            this.pic9.TabStop = false;
            this.pic9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic9.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic9);

            this.pic10 = new System.Windows.Forms.PictureBox();
            this.pic10.Name = "pic10";
            this.pic10.Size = new System.Drawing.Size(size, size);
            this.pic10.BackColor = System.Drawing.Color.Gray;
            this.pic10.Location = new System.Drawing.Point(224, 88);
            this.pic10.TabIndex = 9;
            this.pic10.TabStop = false;
            this.pic10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic10.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic10);

            this.pic11 = new System.Windows.Forms.PictureBox();
            this.pic11.Name = "pic11";
            this.pic11.Size = new System.Drawing.Size(size, size);
            this.pic11.BackColor = System.Drawing.Color.Gray;
            this.pic11.Location = new System.Drawing.Point(292, 88);
            this.pic11.TabIndex = 10;
            this.pic11.TabStop = false;
            this.pic11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic11.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic11);

            this.pic12 = new System.Windows.Forms.PictureBox();
            this.pic12.Name = "pic12";
            this.pic12.Size = new System.Drawing.Size(size, size);
            this.pic12.BackColor = System.Drawing.Color.Gray;
            this.pic12.Location = new System.Drawing.Point(360, 88);
            this.pic12.TabIndex = 11;
            this.pic12.TabStop = false;
            this.pic12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic12.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic12);

            this.pic13 = new System.Windows.Forms.PictureBox();
            this.pic13.Name = "pic13";
            this.pic13.Size = new System.Drawing.Size(size, size);
            this.pic13.BackColor = System.Drawing.Color.Gray;
            this.pic13.Location = new System.Drawing.Point(20, 156);
            this.pic13.TabIndex = 12;
            this.pic13.TabStop = false;
            this.pic13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic13.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic13);

            this.pic14 = new System.Windows.Forms.PictureBox();
            this.pic14.Name = "pic14";
            this.pic14.Size = new System.Drawing.Size(size, size);
            this.pic14.BackColor = System.Drawing.Color.Gray;
            this.pic14.Location = new System.Drawing.Point(88, 156);
            this.pic14.TabIndex = 13;
            this.pic14.TabStop = false;
            this.pic14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic14.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic14);

            this.pic15 = new System.Windows.Forms.PictureBox();
            this.pic15.Name = "pic15";
            this.pic15.Size = new System.Drawing.Size(size, size);
            this.pic15.BackColor = System.Drawing.Color.Gray;
            this.pic15.Location = new System.Drawing.Point(156, 156);
            this.pic15.TabIndex = 14;
            this.pic15.TabStop = false;
            this.pic15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic15.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic15);

            this.pic16 = new System.Windows.Forms.PictureBox();
            this.pic16.Name = "pic16";
            this.pic16.Size = new System.Drawing.Size(size, size);
            this.pic16.BackColor = System.Drawing.Color.Gray;
            this.pic16.Location = new System.Drawing.Point(224, 156);
            this.pic16.TabIndex = 15;
            this.pic16.TabStop = false;
            this.pic16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic16.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic16);

            this.pic17 = new System.Windows.Forms.PictureBox();
            this.pic17.Name = "pic17";
            this.pic17.Size = new System.Drawing.Size(size, size);
            this.pic17.BackColor = System.Drawing.Color.Gray;
            this.pic17.Location = new System.Drawing.Point(292, 156);
            this.pic17.TabIndex = 16;
            this.pic17.TabStop = false;
            this.pic17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic17.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic17);

            this.pic18 = new System.Windows.Forms.PictureBox();
            this.pic18.Name = "pic18";
            this.pic18.Size = new System.Drawing.Size(size, size);
            this.pic18.BackColor = System.Drawing.Color.Gray;
            this.pic18.Location = new System.Drawing.Point(360, 156);
            this.pic18.TabIndex = 17;
            this.pic18.TabStop = false;
            this.pic18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic18.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic18);

            this.pic19 = new System.Windows.Forms.PictureBox();
            this.pic19.Name = "pic19";
            this.pic19.Size = new System.Drawing.Size(size, size);
            this.pic19.BackColor = System.Drawing.Color.Gray;
            this.pic19.Location = new System.Drawing.Point(20, 224);
            this.pic19.TabIndex = 18;
            this.pic19.TabStop = false;
            this.pic19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic19.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic19);

            this.pic20 = new System.Windows.Forms.PictureBox();
            this.pic20.Name = "pic20";
            this.pic20.Size = new System.Drawing.Size(size, size);
            this.pic20.BackColor = System.Drawing.Color.Gray;
            this.pic20.Location = new System.Drawing.Point(88, 224);
            this.pic20.TabIndex = 19;
            this.pic20.TabStop = false;
            this.pic20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic20.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic20);

            this.pic21 = new System.Windows.Forms.PictureBox();
            this.pic21.Name = "pic21";
            this.pic21.Size = new System.Drawing.Size(size, size);
            this.pic21.BackColor = System.Drawing.Color.Gray;
            this.pic21.Location = new System.Drawing.Point(156, 224);
            this.pic21.TabIndex = 20;
            this.pic21.TabStop = false;
            this.pic21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic21.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic21);

            this.pic22 = new System.Windows.Forms.PictureBox();
            this.pic22.Name = "pic22";
            this.pic22.Size = new System.Drawing.Size(size, size);
            this.pic22.BackColor = System.Drawing.Color.Gray;
            this.pic22.Location = new System.Drawing.Point(224, 224);
            this.pic22.TabIndex = 21;
            this.pic22.TabStop = false;
            this.pic22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic22.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic22);

            this.pic23 = new System.Windows.Forms.PictureBox();
            this.pic23.Name = "pic23";
            this.pic23.Size = new System.Drawing.Size(size, size);
            this.pic23.BackColor = System.Drawing.Color.Gray;
            this.pic23.Location = new System.Drawing.Point(292, 224);
            this.pic23.TabIndex = 22;
            this.pic23.TabStop = false;
            this.pic23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic23.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic23);

            this.pic24 = new System.Windows.Forms.PictureBox();
            this.pic24.Name = "pic24";
            this.pic24.Size = new System.Drawing.Size(size, size);
            this.pic24.BackColor = System.Drawing.Color.Gray;
            this.pic24.Location = new System.Drawing.Point(360, 224);
            this.pic24.TabIndex = 23;
            this.pic24.TabStop = false;
            this.pic24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic24.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic24);

            this.pic25 = new System.Windows.Forms.PictureBox();
            this.pic25.Name = "pic25";
            this.pic25.Size = new System.Drawing.Size(size, size);
            this.pic25.BackColor = System.Drawing.Color.Gray;
            this.pic25.Location = new System.Drawing.Point(20, 292);
            this.pic25.TabIndex = 24;
            this.pic25.TabStop = false;
            this.pic25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic25.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic25);

            this.pic26 = new System.Windows.Forms.PictureBox();
            this.pic26.Name = "pic26";
            this.pic26.Size = new System.Drawing.Size(size, size);
            this.pic26.BackColor = System.Drawing.Color.Gray;
            this.pic26.Location = new System.Drawing.Point(88, 292);
            this.pic26.TabIndex = 25;
            this.pic26.TabStop = false;
            this.pic26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic26.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic26);

            this.pic27 = new System.Windows.Forms.PictureBox();
            this.pic27.Name = "pic27";
            this.pic27.Size = new System.Drawing.Size(size, size);
            this.pic27.BackColor = System.Drawing.Color.Gray;
            this.pic27.Location = new System.Drawing.Point(156, 292);
            this.pic27.TabIndex = 26;
            this.pic27.TabStop = false;
            this.pic27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic27.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic27);

            this.pic28 = new System.Windows.Forms.PictureBox();
            this.pic28.Name = "pic28";
            this.pic28.Size = new System.Drawing.Size(size, size);
            this.pic28.BackColor = System.Drawing.Color.Gray;
            this.pic28.Location = new System.Drawing.Point(224, 292);
            this.pic28.TabIndex = 27;
            this.pic28.TabStop = false;
            this.pic28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic28.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic28);

            this.pic29 = new System.Windows.Forms.PictureBox();
            this.pic29.Name = "pic29";
            this.pic29.Size = new System.Drawing.Size(size, size);
            this.pic29.BackColor = System.Drawing.Color.Gray;
            this.pic29.Location = new System.Drawing.Point(292, 292);
            this.pic29.TabIndex = 28;
            this.pic29.TabStop = false;
            this.pic29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic29.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic29);

            this.pic30 = new System.Windows.Forms.PictureBox();
            this.pic30.Name = "pic30";
            this.pic30.Size = new System.Drawing.Size(size, size);
            this.pic30.BackColor = System.Drawing.Color.Gray;
            this.pic30.Location = new System.Drawing.Point(360, 292);
            this.pic30.TabIndex = 29;
            this.pic30.TabStop = false;
            this.pic30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic30.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic30);

            this.pic31 = new System.Windows.Forms.PictureBox();
            this.pic31.Name = "pic31";
            this.pic31.Size = new System.Drawing.Size(size, size);
            this.pic31.BackColor = System.Drawing.Color.Gray;
            this.pic31.Location = new System.Drawing.Point(20, 360);
            this.pic31.TabIndex = 30;
            this.pic31.TabStop = false;
            this.pic31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic31.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic31);

            this.pic32 = new System.Windows.Forms.PictureBox();
            this.pic32.Name = "pic32";
            this.pic32.Size = new System.Drawing.Size(size, size);
            this.pic32.BackColor = System.Drawing.Color.Gray;
            this.pic32.Location = new System.Drawing.Point(88, 360);
            this.pic32.TabIndex = 31;
            this.pic32.TabStop = false;
            this.pic32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic32.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic32);

            this.pic33 = new System.Windows.Forms.PictureBox();
            this.pic33.Name = "pic33";
            this.pic33.Size = new System.Drawing.Size(size, size);
            this.pic33.BackColor = System.Drawing.Color.Gray;
            this.pic33.Location = new System.Drawing.Point(156, 360);
            this.pic33.TabIndex = 32;
            this.pic33.TabStop = false;
            this.pic33.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic33.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic33);

            this.pic34 = new System.Windows.Forms.PictureBox();
            this.pic34.Name = "pic34";
            this.pic34.Size = new System.Drawing.Size(size, size);
            this.pic34.BackColor = System.Drawing.Color.Gray;
            this.pic34.Location = new System.Drawing.Point(224, 360);
            this.pic34.TabIndex = 33;
            this.pic34.TabStop = false;
            this.pic34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic34.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic34);

            this.pic35 = new System.Windows.Forms.PictureBox();
            this.pic35.Name = "pic35";
            this.pic35.Size = new System.Drawing.Size(size, size);
            this.pic35.BackColor = System.Drawing.Color.Gray;
            this.pic35.Location = new System.Drawing.Point(292, 360);
            this.pic35.TabIndex = 34;
            this.pic35.TabStop = false;
            this.pic35.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic35.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic35);

            this.pic36 = new System.Windows.Forms.PictureBox();
            this.pic36.Name = "pic36";
            this.pic36.Size = new System.Drawing.Size(size, size);
            this.pic36.BackColor = System.Drawing.Color.Gray;
            this.pic36.Location = new System.Drawing.Point(360, 360);
            this.pic36.TabIndex = 35;
            this.pic36.TabStop = false;
            this.pic36.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic36.Click += new System.EventHandler(this.PictureBox_Click);
            this.Controls.Add(this.pic36);

            // LabelTiempo
            this.labelTiempo = new System.Windows.Forms.Label();
            this.labelTiempo.AutoSize = true;
            this.labelTiempo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelTiempo.Location = new System.Drawing.Point(450, 60);
            this.labelTiempo.Name = "labelTiempo";
            this.labelTiempo.Size = new System.Drawing.Size(120, 21);
            this.labelTiempo.Text = "Tiempo: 01:30";
            this.Controls.Add(this.labelTiempo);

            // LabelIntentos
            this.labelIntentos = new System.Windows.Forms.Label();
            this.labelIntentos.AutoSize = true;
            this.labelIntentos.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelIntentos.Location = new System.Drawing.Point(450, 100);
            this.labelIntentos.Name = "labelIntentos";
            this.labelIntentos.Size = new System.Drawing.Size(120, 21);
            this.labelIntentos.Text = "Intentos: 0";
            this.Controls.Add(this.labelIntentos);

            // ButtonReiniciar
            this.buttonReiniciar = new System.Windows.Forms.Button();
            this.buttonReiniciar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.buttonReiniciar.Location = new System.Drawing.Point(450, 140);
            this.buttonReiniciar.Name = "buttonReiniciar";
            this.buttonReiniciar.Size = new System.Drawing.Size(120, 40);
            this.buttonReiniciar.Text = "Reiniciar";
            this.buttonReiniciar.UseVisualStyleBackColor = true;
            this.buttonReiniciar.Click += new System.EventHandler(this.buttonReiniciar_Click);
            this.Controls.Add(this.buttonReiniciar);

            // TimerComparacion
            this.timerComparacion = new System.Windows.Forms.Timer(this.components);
            this.timerComparacion.Interval = 800;
            this.timerComparacion.Tick += new System.EventHandler(this.timerComparacion_Tick);

            // TimerCronometro
            this.timerCronometro = new System.Windows.Forms.Timer(this.components);
            this.timerCronometro.Interval = 1000;
            this.timerCronometro.Tick += new System.EventHandler(this.timerCronometro_Tick);

            // Form1
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 450);
            this.Name = "Form1";
            this.Text = "Memorama de Colores";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

