namespace labaa8
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            очиститьДанныеТаблицыToolStripMenuItemToolStripMenuItem = new ToolStripMenuItem();
            сохранитьДанныеТаблицыВФайлToolStripMenuItemToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItemToolStripMenuItem = new ToolStripMenuItem();
            программаToolStripMenuItem = new ToolStripMenuItem();
            расчитатьToolStripMenuItemToolStripMenuItem = new ToolStripMenuItem();
            настройкаToolStripMenuItem = new ToolStripMenuItem();
            показыватьТаблицуToolStripMenuItem = new ToolStripMenuItem();
            показыватьГрафикToolStripMenuItem = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            textBoxA = new TextBox();
            textBoxDX = new TextBox();
            textBoxXEnd = new TextBox();
            textBoxXStart = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            x = new DataGridViewTextBoxColumn();
            y = new DataGridViewTextBoxColumn();
            pictureBox1 = new PictureBox();
            labelResult = new Label();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, программаToolStripMenuItem, настройкаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { очиститьДанныеТаблицыToolStripMenuItemToolStripMenuItem, сохранитьДанныеТаблицыВФайлToolStripMenuItemToolStripMenuItem, выходToolStripMenuItemToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // очиститьДанныеТаблицыToolStripMenuItemToolStripMenuItem
            // 
            очиститьДанныеТаблицыToolStripMenuItemToolStripMenuItem.Name = "очиститьДанныеТаблицыToolStripMenuItemToolStripMenuItem";
            очиститьДанныеТаблицыToolStripMenuItemToolStripMenuItem.Size = new Size(361, 22);
            очиститьДанныеТаблицыToolStripMenuItemToolStripMenuItem.Text = "очиститьДанныеТаблицыToolStripMenuItem";
            очиститьДанныеТаблицыToolStripMenuItemToolStripMenuItem.Click += очиститьДанныеТаблицыToolStripMenuItemToolStripMenuItem_Click;
            // 
            // сохранитьДанныеТаблицыВФайлToolStripMenuItemToolStripMenuItem
            // 
            сохранитьДанныеТаблицыВФайлToolStripMenuItemToolStripMenuItem.Name = "сохранитьДанныеТаблицыВФайлToolStripMenuItemToolStripMenuItem";
            сохранитьДанныеТаблицыВФайлToolStripMenuItemToolStripMenuItem.Size = new Size(361, 22);
            сохранитьДанныеТаблицыВФайлToolStripMenuItemToolStripMenuItem.Text = "сохранитьДанныеТаблицыВФайлToolStripMenuItem";
            сохранитьДанныеТаблицыВФайлToolStripMenuItemToolStripMenuItem.Click += сохранитьДанныеТаблицыВФайлToolStripMenuItemToolStripMenuItem_Click;
            // 
            // выходToolStripMenuItemToolStripMenuItem
            // 
            выходToolStripMenuItemToolStripMenuItem.Name = "выходToolStripMenuItemToolStripMenuItem";
            выходToolStripMenuItemToolStripMenuItem.Size = new Size(361, 22);
            выходToolStripMenuItemToolStripMenuItem.Text = "выходToolStripMenuItem";
            // 
            // программаToolStripMenuItem
            // 
            программаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { расчитатьToolStripMenuItemToolStripMenuItem });
            программаToolStripMenuItem.Name = "программаToolStripMenuItem";
            программаToolStripMenuItem.Size = new Size(84, 20);
            программаToolStripMenuItem.Text = "Программа";
            // 
            // расчитатьToolStripMenuItemToolStripMenuItem
            // 
            расчитатьToolStripMenuItemToolStripMenuItem.Name = "расчитатьToolStripMenuItemToolStripMenuItem";
            расчитатьToolStripMenuItemToolStripMenuItem.Size = new Size(231, 22);
            расчитатьToolStripMenuItemToolStripMenuItem.Text = "расчитатьToolStripMenuItem";
            расчитатьToolStripMenuItemToolStripMenuItem.Click += расчитатьToolStripMenuItemToolStripMenuItem_Click;
            // 
            // настройкаToolStripMenuItem
            // 
            настройкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { показыватьТаблицуToolStripMenuItem, показыватьГрафикToolStripMenuItem });
            настройкаToolStripMenuItem.Name = "настройкаToolStripMenuItem";
            настройкаToolStripMenuItem.Size = new Size(78, 20);
            настройкаToolStripMenuItem.Text = "Настройка";
            // 
            // показыватьТаблицуToolStripMenuItem
            // 
            показыватьТаблицуToolStripMenuItem.Checked = true;
            показыватьТаблицуToolStripMenuItem.CheckState = CheckState.Checked;
            показыватьТаблицуToolStripMenuItem.Name = "показыватьТаблицуToolStripMenuItem";
            показыватьТаблицуToolStripMenuItem.Size = new Size(286, 22);
            показыватьТаблицуToolStripMenuItem.Text = "показыватьТаблицуToolStripMenuItem";
            показыватьТаблицуToolStripMenuItem.Click += показыватьТаблицуToolStripMenuItemToolStripMenuItem_Click;
            // 
            // показыватьГрафикToolStripMenuItem
            // 
            показыватьГрафикToolStripMenuItem.Checked = true;
            показыватьГрафикToolStripMenuItem.CheckState = CheckState.Checked;
            показыватьГрафикToolStripMenuItem.Name = "показыватьГрафикToolStripMenuItem";
            показыватьГрафикToolStripMenuItem.Size = new Size(286, 22);
            показыватьГрафикToolStripMenuItem.Text = "показыватьГрафикToolStripMenuItem";
            показыватьГрафикToolStripMenuItem.Click += показыватьГрафикToolStripMenuItemToolStripMenuItem_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBoxA);
            groupBox1.Controls.Add(textBoxDX);
            groupBox1.Controls.Add(textBoxXEnd);
            groupBox1.Controls.Add(textBoxXStart);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(24, 73);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(305, 214);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // textBoxA
            // 
            textBoxA.Location = new Point(47, 143);
            textBoxA.Name = "textBoxA";
            textBoxA.Size = new Size(100, 23);
            textBoxA.TabIndex = 7;
            // 
            // textBoxDX
            // 
            textBoxDX.Location = new Point(47, 97);
            textBoxDX.Name = "textBoxDX";
            textBoxDX.Size = new Size(100, 23);
            textBoxDX.TabIndex = 6;
            // 
            // textBoxXEnd
            // 
            textBoxXEnd.Location = new Point(47, 54);
            textBoxXEnd.Name = "textBoxXEnd";
            textBoxXEnd.Size = new Size(100, 23);
            textBoxXEnd.TabIndex = 5;
            // 
            // textBoxXStart
            // 
            textBoxXStart.Location = new Point(47, 16);
            textBoxXStart.Name = "textBoxXStart";
            textBoxXStart.Size = new Size(100, 23);
            textBoxXStart.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 100);
            label4.Name = "label4";
            label4.Size = new Size(24, 15);
            label4.TabIndex = 3;
            label4.Text = "dX:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 146);
            label3.Name = "label3";
            label3.Size = new Size(18, 15);
            label3.TabIndex = 2;
            label3.Text = "А:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 57);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 1;
            label2.Text = "X кон:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 19);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 0;
            label1.Text = "X нач:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { x, y });
            dataGridView1.Location = new Point(368, 41);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(352, 198);
            dataGridView1.TabIndex = 2;
            // 
            // x
            // 
            x.HeaderText = "x";
            x.Name = "x";
            // 
            // y
            // 
            y.HeaderText = "y";
            y.Name = "y";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(456, 303);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(264, 135);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(27, 303);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(69, 15);
            labelResult.TabIndex = 4;
            labelResult.Text = "результат...";
            labelResult.Click += labelResult_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelResult);
            Controls.Add(pictureBox1);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem очиститьДанныеТаблицыToolStripMenuItemToolStripMenuItem;
        private ToolStripMenuItem сохранитьДанныеТаблицыВФайлToolStripMenuItemToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItemToolStripMenuItem;
        private ToolStripMenuItem программаToolStripMenuItem;
        private ToolStripMenuItem расчитатьToolStripMenuItemToolStripMenuItem;
        private ToolStripMenuItem настройкаToolStripMenuItem;
        private ToolStripMenuItem показыватьТаблицуToolStripMenuItem;
        private ToolStripMenuItem показыватьГрафикToolStripMenuItem;
        private GroupBox groupBox1;
        private TextBox textBoxA;
        private TextBox textBoxDX;
        private TextBox textBoxXEnd;
        private TextBox textBoxXStart;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn x;
        private DataGridViewTextBoxColumn y;
        private PictureBox pictureBox1;
        private Label labelResult;
    }
}
