using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Juegomemorama
{
    public partial class Form1 : Form
    {
        List<Color> colores = new List<Color>()
        {
            Color.Red, Color.Blue, Color.Green, Color.Yellow,
            Color.Orange, Color.Purple, Color.Pink, Color.Brown,
            Color.Cyan, Color.Magenta, Color.Lime, Color.Olive,
            Color.Maroon, Color.Navy, Color.Teal, Color.Gold,
            Color.Silver, Color.Turquoise
        };

        int tiempoRestante = 90;
        int intentos = 0;
        PictureBox primeraCarta = null;
        PictureBox segundaCarta = null;
        bool tableroBloqueado = false;
        private PictureBox[] pics;

        public Form1()
        {
            InitializeComponent();
            pics = new PictureBox[]
            {
                pic1, pic2, pic3, pic4, pic5, pic6,
                pic7, pic8, pic9, pic10, pic11, pic12,
                pic13, pic14, pic15, pic16, pic17, pic18,
                pic19, pic20, pic21, pic22, pic23, pic24,
                pic25, pic26, pic27, pic28, pic29, pic30,
                pic31, pic32, pic33, pic34, pic35, pic36
            };
            InicializarJuego();
        }

        private void InicializarJuego()
        {
            // Mezclar colores y asignar a las cartas
            var listaColores = colores.Concat(colores).ToList();
            var rnd = new Random();
            listaColores = listaColores.OrderBy(x => rnd.Next()).ToList();

            for (int i = 0; i < 36; i++)
            {
                pics[i].BackColor = Color.Gray;
                pics[i].Tag = listaColores[i];
                pics[i].Enabled = true;
            }

            tiempoRestante = 90;
            intentos = 0;
            labelTiempo.Text = "Tiempo: 01:30";
            labelIntentos.Text = "Intentos: 0";
            tableroBloqueado = false;
            timerCronometro.Start();
            timerComparacion.Stop();
            primeraCarta = null;
            segundaCarta = null;
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            if (tableroBloqueado) return;
            PictureBox pic = sender as PictureBox;
            if (pic == null || pic.BackColor != Color.Gray || pic == primeraCarta) return;

            pic.BackColor = (Color)pic.Tag;

            if (primeraCarta == null)
            {
                primeraCarta = pic;
            }
            else if (segundaCarta == null)
            {
                segundaCarta = pic;
                intentos++;
                labelIntentos.Text = $"Intentos: {intentos}";
                tableroBloqueado = true;
                timerComparacion.Start();
            }
        }

        private void timerComparacion_Tick(object sender, EventArgs e)
        {
            timerComparacion.Stop();

            if (primeraCarta != null && segundaCarta != null)
            {
                if (primeraCarta.Tag.Equals(segundaCarta.Tag))
                {
                    // Pareja encontrada, dejar visibles
                    primeraCarta = null;
                    segundaCarta = null;
                    tableroBloqueado = false;
                    VerificarFinJuego();
                }
                else
                {
                    // No son iguales, ocultar
                    primeraCarta.BackColor = Color.Gray;
                    segundaCarta.BackColor = Color.Gray;
                    primeraCarta = null;
                    segundaCarta = null;
                    tableroBloqueado = false;
                }
            }
        }

        private void timerCronometro_Tick(object sender, EventArgs e)
        {
            tiempoRestante--;
            int min = tiempoRestante / 60;
            int seg = tiempoRestante % 60;
            labelTiempo.Text = $"Tiempo: {min:D2}:{seg:D2}";

            if (tiempoRestante <= 0)
            {
                timerCronometro.Stop();
                tableroBloqueado = true;
                MessageBox.Show("Se acabó el tiempo");
            }
        }

        private void buttonReiniciar_Click(object sender, EventArgs e)
        {
            InicializarJuego();
        }

        private void VerificarFinJuego()
        {
            bool todasVisibles = pics.All(p => p.BackColor != Color.Gray);
            if (todasVisibles)
            {
                timerCronometro.Stop();
                MessageBox.Show("🎉 ¡Felicidades, encontraste todas las parejas!");
                tableroBloqueado = true;
            }
        }
    }
}
