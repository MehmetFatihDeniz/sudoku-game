using System;
using System.Collections;

namespace sudokuApplication
{
    public partial class Form1 : Form
    {
        Random rastgele = new Random();




        public Form1()
        {
            InitializeComponent();

            for (int i = 1; i <= 81; i++)
            {
                TextBox textBox = (TextBox)this.Controls["textBox" + i];
                textBox.KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
            }
        }
        private void TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DegerAta();
            buttonBitir.Enabled = false;
            button2.Enabled = false;
        }
        *
        private void btnBasla_Click(object sender, EventArgs e)
        {


        }

        private void btnBasla_Click_1(object sender, EventArgs e)
        {
            button2.Enabled = true;
            for (int i = 1; i <= 81; i++)
            {
                TextBox textBox = (TextBox)this.Controls["textBox" + i];
                textBox.Enabled = true;
            }
            DegerAta();
            labelSure.Text = "00";
            comboBox1.Text = "";
            labelZorluk.Text = comboBox1.Text;
            timer1.Start();
            Temizle();
            btnBasla.Text = "YENÝDEN BAÞLA";
            buttonBitir.Enabled = true;

            if (comboBox1.Text == "")
            {
                MessageBox.Show("Lütfen zorluk seçiniz.");
                btnBasla.Text = "BAÞLA";
                timer1.Stop();
                labelSure.Text = "00";
            }
            else if (comboBox1.Text == "KOLAY")
            {
                for (int i = 1; i <= 66; i++)
                {
                    int asec = rastgele.Next(1, 82);
                    Label label = (Label)this.Controls["label" + asec];
                    TextBox textBox = (TextBox)this.Controls["textBox" + asec];
                    textBox.Text = label.Text;
                    textBox.BackColor = Color.Turquoise;
                    textBox.Enabled = false;
                }

            }
            else if (comboBox1.Text == "ORTA")
            {
                for (int i = 1; i <= 55; i++)
                {
                    int asec = rastgele.Next(1, 82);
                    Label label = (Label)this.Controls["label" + asec];
                    TextBox textBox = (TextBox)this.Controls["textBox" + asec];
                    textBox.Text = label.Text;
                    textBox.BackColor = Color.Turquoise;
                    textBox.Enabled = false;
                }

            }
            else if (comboBox1.Text == "ZOR")
            {
                for (int i = 1; i <= 48; i++)
                {
                    int asec = rastgele.Next(1, 82);
                    Label label = (Label)this.Controls["label" + asec];
                    TextBox textBox = (TextBox)this.Controls["textBox" + asec];
                    textBox.Text = label.Text;
                    textBox.BackColor = Color.Turquoise;
                    textBox.Enabled = false;
                }
            }

        }



        private void buttonCheck_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 81; i++)
            {
                TextBox textBox = (TextBox)this.Controls["textBox" + i];
                Label label = (Label)this.Controls["label" + i];
                if (textBox.Text != "")
                {
                    if (textBox.Text == label.Text && textBox.BackColor != Color.Turquoise)
                    {
                        textBox.BackColor = Color.Green;
                        textBox.Enabled = false;
                    }
                    else
                    {
                        if (textBox.BackColor != Color.Turquoise)
                        {
                            textBox.BackColor = Color.Red;
                        }

                    }
                }
            }
        }

        private void label44_Click(object sender, EventArgs e)
        {

        }


        private void DegerAta()
        {
            int x = rastgele.Next(0, 9);
            int y;
            for (int i = 1; i <= 81; i++)
            {
                Label label = (Label)this.Controls["label" + i];
                y = Convert.ToInt32(label.Text);
                y += x;
                if (y >= 10)
                {
                    y -= 9;
                }
                label.Text = y.ToString();
            }

        }

        private void Temizle()
        {
            for (int i = 1; i <= 81; i++)
            {
                TextBox textBox = (TextBox)this.Controls["textBox" + i];
                textBox.Text = "";
                textBox.BackColor = Color.Silver;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int sayac = Convert.ToInt32(labelSure.Text);
            sayac++;
            labelSure.Text = sayac.ToString();
        }

        private void buttonBitir_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            int sure = Convert.ToInt32(labelSure.Text);
            if (sure < 60)
            {
                DialogResult result = MessageBox.Show("Oyununuz " + sure.ToString() + " saniye sürdü..! Çýkýþ yapmak ister misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    Application.Exit();
                }
                else if (result == DialogResult.No)
                {

                }
            }
            else
            {
                DialogResult result = MessageBox.Show("Oyununuz " + (sure / 60).ToString() + " dakika " + (sure % 60).ToString() + " saniye sürdü..! Çýkýþ yapmak ister misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    Application.Exit();
                }
                else if (result == DialogResult.No)
                {

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();

            for (int i = 1; i <= 81; i++)
            {
                TextBox textBox = (TextBox)this.Controls["textBox" + i];
                Label label = (Label)this.Controls["label" + i];
                if (textBox.BackColor == Color.Silver || textBox.BackColor == Color.Red)
                {
                    textBox.Text = label.Text;
                    textBox.BackColor = Color.HotPink;
                    textBox.Enabled = false;
                }
            }
        }
    }
}
