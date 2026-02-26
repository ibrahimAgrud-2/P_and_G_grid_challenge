using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Threading;

namespace P___G_Grid_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/ibrahimAgrud-2");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        //[EN]
        //Generates a random number within a given range using a single static Random instance
        //------------------------------
        //[TR]
        //Generate Random number
        //______________________________
        private static Random random;
        private static void Init()
        {
            if (random == null) random = new Random();
        }
        public static int Random(int min, int max)
        {
            Init();
            return random.Next(min, max);
        }
        //______________________________



        /*[EN]
        //To prevent overlapping and clustering, only predefined X points are allowed and selected randomly
        //------------------------------
        //[TR]
        //Normalde her box için konumu panel1'de rastgele seçtirecektim ancak rastgele seçmede çok fazla üst üste veya kümelenme oluyor. Bu
        //yüzden rastgele seçmek yerine, ben bazı çakışmayacak X-Y noktaları belirledim, program oradan rastgele seçsin. Önce hem X hem de Y
        //koordinatlarını ayrı ayrı listeye ekledim. Listeye koordinatları hiçbir şekilde çakışmayacak formatta hesaplayarak ekledim. Sonra
        //program o koordinatlardan rastgele bir X ve rastgele bir Y sayısı seçip oraya box yerleştirdi. Ama sonra fark ettim ki Y
        //koordinatları rastgele seçilse de neredeyse hiç üst üste gelmiyor. Bu yüzden sadece X koordinatlarını ben belirledim.
        */
        List<int> Xs = new List<int> { 1, 29, 57, 85, 113, 141, 169, 197, 225, 253, 281, 309, 337,
            365, 393, 421, 449, 477, 505, 533, 561, 589, 617, 645, 673, 701, 729, 757, 785, 813, 841,
            869, 897, 925, 953, 981, 1009, 1037, 1065, 1093, 1110 };

        //[EN]
        //Selects a random X coordinate from the predefined list and removes it to prevent reuse
        //------------------------------
        //[TR]
        //Panel1 sınırları içinden seçilmiş X koordinatları listesinde rastgele bir X noktası seç ve seçtiğin elemanı listeden çıkar
        int getXPoint()
        {
            int var = Xs[Random(0, Xs.Count)];
            Xs.Remove(var);

            return var;
        }


        //[EN]
        //Selects a random Y coordinate within the panel boundaries
        //------------------------------
        //[TR]
        //Panel1 sınırları içinde rastgele Y noktası seç
        int getYPoint()
        {
            int var = Random(9, 420);
            return var;
        }


        //[EN]
        //Creates a checkbox with the desired visual format and random position
        //------------------------------
        //[TR]
        //İstediğim formatta bir box üret
        //Create a single checkbox


        //______________________________********************____________________________________________
       
        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            Guna2CustomCheckBox cb =  (Guna2CustomCheckBox)sender;
            if (cb.Checked & gameInfo.allowUserToCheck)
            {
                gameInfo.userSelectedBoxNumber++;
                if (gameInfo.userSelectedBoxNumber!=Convert.ToInt32(cb.Tag))
                {
                    gameInfo.checkingBoxesResult = false;
                }
            }

        }
        Guna2CustomCheckBox createCheckbox()
        {
            Guna2CustomCheckBox cb = new Guna2CustomCheckBox();

            //----Create checkboxes------
            cb.CheckedState.FillColor = System.Drawing.Color.White;
            cb.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(64, 0, 0);
            cb.AutoSize = false;
            cb.Size = new System.Drawing.Size(22, 22);
            cb.Tag = 0;
            cb.CheckedChanged += CheckBox_CheckedChanged;
            //---------------------------------


            cb.Location = new Point(getXPoint(), getYPoint());

            return cb;
        }

        //[EN]
        //Places the created checkboxes randomly into the panel
        //------------------------------
        //[TR]
        //Oluşturulan box'ları bu kısımda rastgele panel'e yerleştirdik.
        void placeCreatedCheckbox()
        {
            for (int i = 0; i < 30; i++)
            {
                pnlCheckBoxes.Controls.Add(createCheckbox());

            }


        }


        //[TR]
        //Programda kullandığımız değişkenleri bu struct'a toplayalım
        private struct stGameInfo
        {
            //[EN]
            //Stores selected boxes in a list for later use
            //------------------------------
            //[TR]
            //Seçilen box'lar daha sonra kullanacağımız için onları listeye ekledim.

            public  byte RandomSelectedBoxNumber;
            public byte counter;
            public bool allowUserToCheck;
            public byte userSelectedBoxNumber;
            public bool checkingBoxesResult;



        }

        stGameInfo gameInfo = new stGameInfo();
      


        /*[EN]
        //Selects a random checkbox from the placed boxes and marks it as selected
        //------------------------------
        //[TR]
        //placeCreatedCheckbox fonksiyonu ile yerleştirilen box'lardan rastgele birini seçme fonksiyonu*/
        private Guna2CustomCheckBox selectRandomCheckbox()
        {
            if (pnlCheckBoxes.Controls.Count > 0)
            {
                Guna2CustomCheckBox cb = (Guna2CustomCheckBox)pnlCheckBoxes.Controls[Random(0, pnlCheckBoxes.Controls.Count)];
                while (Convert.ToInt32(cb.Tag)!=0)
                {

                    cb = (Guna2CustomCheckBox)pnlCheckBoxes.Controls[Random(0, pnlCheckBoxes.Controls.Count)];
                }
                gameInfo.RandomSelectedBoxNumber++;
                
                cb.Tag = gameInfo.RandomSelectedBoxNumber ;
                cb.Checked = true;
        
                
                return cb;
            }
            return null;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            gameInfo.RandomSelectedBoxNumber = 0;
            gameInfo.counter = 0;
            gameInfo.allowUserToCheck = false;
            pnlCheckBoxes.Enabled = false;
            gameInfo.checkingBoxesResult = true;
            placeCreatedCheckbox();
            timer1.Start();


        }



        //[EN]
        //Unselects previously selected boxes before selecting a new one
        //------------------------------
        //[TR]
        //Bir box seçildi. Daha sonra bir sonraki seçilmeden önceki unselect yapılmalı. Bu fonksiyon o işlevi görür.
        void unselectBoxes()
        {
            Guna2CustomCheckBox cb;

            foreach (Control item in pnlCheckBoxes.Controls)
            {
                cb = (Guna2CustomCheckBox)item;

                if (cb.Checked)
                {
                    cb.Checked = false;
                }
               
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
            /*[EN]
            //First, unselect the previously selected boxes, then select a new one
            //Selection logic: [Select → wait → unselect]
            //Waiting time is determined by the timer tick interval
            //------------------------------
            //[TR]
            //İlk önce seçilmiş olan box'ları unselect yap, sonra diğerini seç.
            //Box seçme mantığı şu şekilde ilerler: [Seç - bekle - seçileni kaldır]
            //Bekleme süresi timer'ın tick süresine göre belirlenir*/
           
            unselectBoxes();

            /*[EN]
            //Stop selecting if 3 boxes have been selected
            //------------------------------
            //[TR]
            //Eğer 3 buton seçilmişse seçme işlemini durdur*/
          
            if (gameInfo.RandomSelectedBoxNumber == 3)
            {
                timer2.Stop(); 
                timer1.Stop();
                // gameInfo.RandomSelectedBoxNumber = 0;
                gameInfo.allowUserToCheck = true;
                label1.Visible = true;
                pnlCheckBoxes.Enabled = true;
                guna2Button1.Visible = true;
                return;
            }
            selectRandomCheckbox();

            //[TR]
            //Timer2 daha hızlı olduğu için timer1 daha önce durması lazım. Yani timer1 box seçildikten hemen sonra duruyor. Timer2 ise progress bar durduktan sonra duruyor. Bu ayarlamalar denenerek en iyi hali bulundu. Bunda önce fazlaca farklı seneryo denedim en kesin çalışan bu.
            timer1.Stop();
            timer2.Start();
          


        }
        void selectRandomImage()
        {

            if (imageList1.Images.Count != 0)
            {
                byte imageIndex = (byte)Random(0, imageList1.Images.Count);
                pictureBox1.Image = imageList1.Images[imageIndex];
                imageList1.Images.RemoveAt(imageIndex);
            }
            else
            {
                MessageBox.Show("No image left");
                this.Close();
            }


        }


        //Rasgele seçme işlemi bittiğinde yani kullanıcını seçme vasılına geçtiğinde bu ayarlar yapılacak



        private void timer2_Tick(object sender, EventArgs e)
        {
            gameInfo.counter++;
            guna2ProgressBar1.Value = gameInfo.counter;

            if (gameInfo.counter == guna2ProgressBar1.Maximum)
            {

                gameInfo.counter = 0;
                guna2ProgressBar1.Value = 0;
                pnlImages.Visible = true;
                selectRandomImage();
                timer2.Stop();
            }
        }


        private void btnYes_Click(object sender, EventArgs e)
        {
            pnlImages.Visible = false;
         
            //[TR]
            //Timer1 durduğu için image unselect erken duruyor. Bu yüzden burada bu fonksyion çağırdık. Bu fonksiyonu commant out yapınca istediğimi anlarsın.
            unselectBoxes();
            timer1.Start();
            if (pictureBox1.Image.)
            {

            }

        }


        //_______________________________________________

        //Adım adım gidelim. 
        //1) Önce seçilen box'lar ile sonradan seçilen box'lar uyuşuyor mu kontol edeim.
        //RUn esnasında seçilenin tag'i A sonradan tahmin için seçilnelerin TAG'ı B olabilir

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (gameInfo.checkingBoxesResult)
            {
                MessageBox.Show("Successfully");
            }
            else
            {
                MessageBox.Show("Lose");
            }
        }


    }
}
