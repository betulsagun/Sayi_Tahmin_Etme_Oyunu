namespace Sayi_Tahmin_Etme_Oyunu
{
    public partial class Form1 : Form
    {
        int sayi;
        int tahmin;
        string soru0, soru1;
        int s = 5, t = 3,a=2;
        
        public Form1()
        {
            InitializeComponent();
        }

        public void Form1_Load(object sender, EventArgs e)
        {
            Random secilen_sayi = new Random();
            sayi = secilen_sayi.Next(0, 100);
            label1.Text = "0 ve 100 arasýnda bir sayý tuttum.\nBakalým sayýyý kaç tahminde bulabileceksin?\n3 tahmin ve 5 soru sorma hakkýn var";
            label6.Text = "SORU KÖÞESÝ\nSormak istediðiniz soruyu\nlisteden seçin ve týklayýn";
            label5.Text = "Belirlediðiniz X veya Y\nsayýsýný buraya yazýn.";
            label9.Text = t.ToString();
            label10.Text = s.ToString();

           

            string[] Sorular = new string[2];

            Sorular[0] = "Sayý X sayýsýna bölünüyor mu?";
            Sorular[1] = "Sayý Y sayýsýndan büyük mü?";
            soru0 = Sorular[0];
            soru1 = Sorular[1];

            System.Collections.IEnumerator i = Sorular.GetEnumerator();

            while (i.MoveNext())
            {
                listBox1.Items.Add(i.Current);
            }
        }

        private void tahmin_Button_Click(object sender, EventArgs e)
        {
            int int_tahmin = Convert.ToInt32(tahmin_textBox.Text);

            if (a == 0)
            {
                t--;
                MessageBox.Show($"Tahmin hakkýnýz bitti, oyun sona erdi.\nBilgisayarýn tuttuðu sayý : {sayi}");
            }

            else if ((int_tahmin > 100 || int_tahmin < 0) && int_tahmin!=sayi)
                label3.Text = "Lütfen 0 ile 100 arasýnda bir sayý girin!";

            else if ((int_tahmin <= 100 || int_tahmin >= 0 ) && int_tahmin != sayi && a > 0)
            {
                label3.Text = "Yanlýþ tahmin!\nBana soru köþesinden\nsoru sorabilirsin! :)";
                --a;
                --t;
            }

            else if (int_tahmin == sayi )
            { 
                label3.Text = "Tebrikler! Sayýyý buldun!";
                --a;
                --t;
            }

            label9.Text = t.ToString();
        }



        private void Sor_Button_Click(object sender, EventArgs e)
        {
            
            int x = Convert.ToInt32(x_y.Text);

            if (listBox1.SelectedItem == soru0 && s!=0)
            {
                if (sayi % x == 0)
                {
                    richTextBox1.AppendText($"Sayý {x} sayýsýna kalansýz bölünüyor\n");
                }

                else
                    richTextBox1.AppendText($"Sayý {x} sayýsýna kalanlý bölünüyor\n");
            }

            else if (listBox1.SelectedItem == soru1 && s!=0)
            {
                if (sayi > x)
                    richTextBox1.AppendText($"Sayý {x} sayýsýndan büyük\n");

                else
                    richTextBox1.AppendText($"Sayý {x} sayýsýndan büyük deðil\n");
            }


            if (x_y.Text != null && s > 0)
                s--;

            else if (x_y.Text != null && s == 0)
                MessageBox.Show("Soru hakkýnýz kalmamýþtýr.");

                label10.Text = s.ToString();

        }

       
    }
}
