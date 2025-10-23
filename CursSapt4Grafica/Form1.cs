using System.Windows.Forms;

namespace CursSapt4Grafica
{
    public partial class Form1 : Form
    {
        Graphics graphics;
        Bitmap bitmap;
        Poligon test;
        Poligon testDerivat;


        public void Recursiv(Poligon x)
        {

            if (x.Area() > 1)
            {
                x.Draw(Pens.Black, graphics);
                x = x.DerivatVarignon(1, 7);
                Recursiv(x);
            }
        }

        public Form1()
        {
            InitializeComponent();
            bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            graphics = Graphics.FromImage(bitmap);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            test = new Poligon(@"../../DateIn.txt");
            test.Draw(Pens.Red, graphics);
            //Recursiv(test);
            Poligon testRotit90Grade = Engine.transformareRotatie(test, new PointF(pictureBox1.Width/2, pictureBox1.Height / 2), 0.2f, listBox1);
            testRotit90Grade.Draw(Pens.Green, graphics);
            pictureBox1.Image = bitmap;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
