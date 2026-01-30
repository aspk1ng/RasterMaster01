using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace RasterMaster
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetSize();
        }
        private class Pixels
        {
            private int index = 0;
            private Point[] points;

            public Pixels(int size)
            {
                if (size <= 0) { size = 2; }
                points = new Point[size];
            }

            public void SetPoint(int x, int y)
            {
                if (index >= points.Length) { index = 0; }
                points[index] = new Point(x, y);
                index++;
            }
            public void ResetPoints() { index = 0; }
            public int GetCountPoints() { return index; }

            public Point[] GetPoints() { return points; }


        }
        private void button1_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "JPG(*JPG)|*.jpg";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (pictureBox1.Image == null) { pictureBox1.Image.Save(saveFileDialog1.FileName); }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            graphics.Clear(pictureBox1.BackColor);
            pictureBox1.Image = map;
        }

        private bool isMouse = false;
        private Pixels _pixels = new Pixels(2);

        Bitmap map = new Bitmap(100, 100);
        Graphics graphics;
        Pen pen = new Pen(Color.Black, 3f);

        private void SetSize()
        {
            Rectangle rectangle = Screen.PrimaryScreen.Bounds;
            map = new Bitmap(rectangle.Width, rectangle.Height);
            graphics = Graphics.FromImage(map);

            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
        }



        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            isMouse = true;
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            isMouse = false;
            _pixels.ResetPoints();
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isMouse) { return; }

            _pixels.SetPoint(e.X, e.Y);
            if (_pixels.GetCountPoints() >= 2)
            {
                graphics.DrawLines(pen, _pixels.GetPoints());
                pictureBox1.Image = map;
                _pixels.SetPoint(e.X, e.Y);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pen.Color = ((Button)sender).BackColor;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK) { pen.Color = colorDialog1.Color; }
            ((Button)sender).BackColor = colorDialog1.Color;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {

        }

        private void trackBar1_ValueChanged(object sender, EventArgs e)
        {
            pen.Width = trackBar1.Value;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBox1 != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp";
                sfd.Title = "Сохранить изображение";
                sfd.FileName = "image.jpg"; // Имя по умолчанию
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string fileExtension = System.IO.Path.GetExtension(sfd.FileName).ToLower();
                    ImageFormat format = ImageFormat.Png;

                    switch (fileExtension)
                    {
                        case ".jpg":
                        case ".jpeg":
                            format = ImageFormat.Jpeg;
                            break;
                        case ".bmp":
                            format = ImageFormat.Bmp;
                            break;
                        case ".png":
                        default:
                            format = ImageFormat.Png;
                            break;
                    }
                    pictureBox1.Image.Save(sfd.FileName, format);
                    MessageBox.Show("Изображение успешно сохранено!");
                }
                else { MessageBox.Show("Нет изображения для сохранения."); }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

