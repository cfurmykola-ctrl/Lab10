using System;
using System.Windows.Forms;

namespace Lab10 {
    public partial class Form1 : Form {
        bool createButton = true;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Динамічне створення елементів";
            this.Width = 800;
            this.Height = 500;

            this.MouseDown += Form1_MouseDown;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (createButton)
                {
                    Button button = new Button();
                    button.Text = "Кнопка";
                    button.Left = e.X;
                    button.Top = e.Y;
                    button.Width = 100;
                    button.Height = 30;

                    this.Controls.Add(button);
                }
                else
                {
                    TextBox textBox = new TextBox();
                    textBox.Left = e.X;
                    textBox.Top = e.Y;
                    textBox.Width = 150;

                    this.Controls.Add(textBox);
                }

                createButton = !createButton;
            }
            else if (e.Button == MouseButtons.Right)
            {
                this.Controls.Clear();
            }
        }
    }
}