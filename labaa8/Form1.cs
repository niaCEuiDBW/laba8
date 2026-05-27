using System;
using System.Drawing;
using System.IO;
using System.Globalization;
using System.Windows.Forms;

namespace labaa8
{
    public partial class Form1 : Form
    {
        private Bitmap chartBitmap = null;
        public Form1()
        {
            InitializeComponent();
            textBoxXStart.KeyPress += TextBox_KeyPress;
            textBoxXEnd.KeyPress += TextBox_KeyPress;
            textBoxDX.KeyPress += TextBox_KeyPress;
            textBoxA.KeyPress += TextBox_KeyPress;

            показыватьТаблицуToolStripMenuItem.CheckOnClick = true;
            показыватьТаблицуToolStripMenuItem.Checked = true;

            показыватьГрафикToolStripMenuItem.CheckOnClick = true;
            показыватьГрафикToolStripMenuItem.Checked = true;

            pictureBox1.Paint += PictureBox1_Paint;
        }
        private void TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            if (char.IsControl(e.KeyChar)) return;
            char sep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];

            if (char.IsDigit(e.KeyChar)) return;

            if ((e.KeyChar == '-' || e.KeyChar == '+') && tb.SelectionStart == 0 && !tb.Text.Contains("-") && !tb.Text.Contains("+"))
            {
                return;
            }

            if (e.KeyChar == sep && tb.Text.Length > 0 && !tb.Text.Contains(sep.ToString()))
            {
                if (tb.SelectionStart > 0 && (tb.Text[0] == '-' || tb.Text[0] == '+') && tb.Text.Length == 1)
                {
                    e.Handled = true;
                    return;
                }
                return;
            }

            e.Handled = true;
        }

    
        private void расчитатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double xStart, xEnd, dx, a;

            try
            {
                xStart = double.Parse(textBoxXStart.Text.Replace('.', ','), CultureInfo.CurrentCulture);
                xEnd = double.Parse(textBoxXEnd.Text.Replace('.', ','), CultureInfo.CurrentCulture);
                dx = double.Parse(textBoxDX.Text.Replace('.', ','), CultureInfo.CurrentCulture);
                a = double.Parse(textBoxA.Text.Replace('.', ','), CultureInfo.CurrentCulture);
            }
            catch
            {
                MessageBox.Show("Ошибка! Проверьте правильность ввода всех параметров.", "Ошибка валидации");
                return;
            }

           
            dataGridView1.Rows.Clear();

         
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }
            if (chartBitmap != null)
            {
                chartBitmap.Dispose();
            }

           
            chartBitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);

         
            using (Graphics g = Graphics.FromImage(chartBitmap))
            {
                g.Clear(Color.White); 

                int w = pictureBox1.Width;
                int h = pictureBox1.Height;
                int centerX = w / 2;
                int centerY = h / 2;
                double scale = 25; 

             
                Pen penAxes = new Pen(Color.Black, 1);
                g.DrawLine(penAxes, 0, centerY, w, centerY); 
                g.DrawLine(penAxes, centerX, 0, centerX, h); 

                double x = xStart;
                float prevSX = 0, prevSY = 0;
                bool isFirstPoint = true;
                Pen penGraph = new Pen(Color.Red, 2); 

               
                while (x <= xEnd + 0.00001)
                {
                    double y = 0;

                    if (x <= 0)
                    {
                        y = x * Math.Sin(x + 4);
                    }
                    else if (x > 0 && x <= a)
                    {
                        y = Math.Log(4 * x * x + 1);
                    }
                    else
                    {
                        y = Math.Log(Math.Pow(5 + x * x, 1.0 / 5.0));
                    }

                 
                    dataGridView1.Rows.Add(Math.Round(x, 2), Math.Round(y, 4));

                    
                    float sx = (float)(centerX + x * scale);
                    float sy = (float)(centerY - y * scale);

                   
                    if (!isFirstPoint)
                    {
                        g.DrawLine(penGraph, prevSX, prevSY, sx, sy);
                    }

                    prevSX = sx;
                    prevSY = sy;
                    isFirstPoint = false;

                    x += dx;
                }
            }

            pictureBox1.Image = chartBitmap;


        }


        private void очиститьДанныеТаблицыToolStripMenuItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            labelResult.Text = "Данные успешно очищены.";
        }

        private void расчитатьToolStripMenuItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double xStart, xEnd, dx, a;

           
            try
            {
                xStart = double.Parse(textBoxXStart.Text.Replace('.', ','), CultureInfo.CurrentCulture);
                xEnd = double.Parse(textBoxXEnd.Text.Replace('.', ','), CultureInfo.CurrentCulture);
                dx = double.Parse(textBoxDX.Text.Replace('.', ','), CultureInfo.CurrentCulture);
                a = double.Parse(textBoxA.Text.Replace('.', ','), CultureInfo.CurrentCulture);
            }
            catch
            {
                MessageBox.Show("Ошибка! Проверьте правильность ввода всех полей.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        
            dataGridView1.Rows.Clear();
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);

            int w = pictureBox1.Width;
            int h = pictureBox1.Height;
            int centerX = w / 2;
            int centerY = h / 2;
            double scale = 25;

          
            if (показыватьГрафикToolStripMenuItem.Checked)
            {
                Pen penAxes = new Pen(Color.Black, 1);
                g.DrawLine(penAxes, 0, centerY, w, centerY);
                g.DrawLine(penAxes, centerX, 0, centerX, h);
            }

            double x = xStart;
            float prevSX = 0, prevSY = 0;
            bool isFirstPoint = true;
            Pen penGraph = new Pen(Color.Red, 2);

            while (x <= xEnd + 0.00001)
            {
                double y = 0;

              
                if (x <= 0)
                {
                    y = x * Math.Sin(x + 4);
                }
                else if (x > 0 && x <= a)
                {
                    y = Math.Log(4 * x * x + 1);
                }
                else
                {
                    y = Math.Log(Math.Pow(5 + x * x, 1.0 / 5.0));
                }

             
                if (показыватьТаблицуToolStripMenuItem.Checked)
                {
                    dataGridView1.Rows.Add(Math.Round(x, 2), Math.Round(y, 4));
                }

             
                if (показыватьГрафикToolStripMenuItem.Checked)
                {
                    float sx = (float)(centerX + x * scale);
                    float sy = (float)(centerY - y * scale);

                    if (!isFirstPoint)
                    {
                        g.DrawLine(penGraph, prevSX, prevSY, sx, sy);
                    }

                    prevSX = sx;
                    prevSY = sy;
                    isFirstPoint = false;
                }

                x += dx;
            }

            pictureBox1.Image = chartBitmap;

          
            ОбновитьВидимостьКомпонентов();
        }
        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
           
            if (chartBitmap != null && показыватьГрафикToolStripMenuItem.Checked)
            {
              
                e.Graphics.DrawImage(chartBitmap, 0, 0);
            }
        }


        private void показыватьТаблицуToolStripMenuItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = показыватьТаблицуToolStripMenuItem.Checked;
        }

        private void показыватьГрафикToolStripMenuItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = показыватьГрафикToolStripMenuItem.Checked;
        }

        private void labelResult_Click(object sender, EventArgs e)
        {

        }

        private void сохранитьДанныеТаблицыВФайлToolStripMenuItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Нет рассчитанных данных для сохранения!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                sfd.Title = "Сохранение результатов расчета функции";
                sfd.DefaultExt = "txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName))
                        {
                            sw.WriteLine("Результаты табулирования (Вариант 7):");
                            sw.WriteLine("X\t\tY");
                            sw.WriteLine("-----------------------");

                            for (int i = 0; i < dataGridView1.Rows.Count; i++)
                            {
                                string valX = dataGridView1.Rows[i].Cells[0].Value?.ToString();
                                string valY = dataGridView1.Rows[i].Cells[1].Value?.ToString();
                                sw.WriteLine($"{valX}\t\t{valY}");
                            }
                        }
                        MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void ОбновитьВидимостьКомпонентов()
        {
            dataGridView1.Visible = показыватьТаблицуToolStripMenuItem.Checked;
            pictureBox1.Visible = показыватьГрафикToolStripMenuItem.Checked;
        }
        private void показыватьТаблицуToolStripMenuItem_CheckedChanged(object sender, EventArgs e)
        {
            ОбновитьВидимостьКомпонентов();
        }
        private void показыватьГрафикToolStripMenuItem_CheckedChanged(object sender, EventArgs e)
        {
            ОбновитьВидимостьКомпонентов();
        }
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
