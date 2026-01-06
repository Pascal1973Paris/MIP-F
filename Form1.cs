using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace lireunevideodans2fenetredifferente_le__3_01_2026_15h00
{
    public partial class Form1 : Form
    {


        //private string videoPath;



        //public LibVLC libVLC;
        //public Media media;
        //public MediaPlayer player1;

        private VideoView videoView1;   

        public static LibVLC Vlc;
        public static MediaPlayer Player1; // Form1
        public static MediaPlayer Player2; // Form2

        public Form1()
        {
            InitializeComponent();

            videoView1 = new VideoView
            {
            //   Dock = DockStyle.Fill,
                MediaPlayer = VideoCore.Player1
            };
            panel1.Controls.Add(videoView1);

        
            videoView1.Height = panel1.Height;
            videoView1.Width = panel1.Width;
            var f2 = new Form2();
            f2.Show();
        }



        private void btnOpen_Click(object sender, EventArgs e)
        {
         
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Vidéos|*.mp4;*.mkv;*.avi;*.mov|Tous|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    VideoCore.LoadAndPlay(ofd.FileName);
                 //   MessageBox.Show("Vidéo chargée et en lecture dans les deux fenêtres." + ofd.FileName);
                    label2.Text = "Vidéo chargée et en lecture dans les deux fenêtres." +  ofd.FileName;

                }
            }
            //   videoView1.MediaPlayer = VideoCore.Player;

          

            VideoCore.Player1.Stop();
            VideoCore.Player2.Stop();
        }           // btnOpen_Click

        private void btnPlay_Click(object sender, EventArgs e)
        {
            VideoCore.Player1.Play();
            VideoCore.Player2.Play();
           
            var t = VideoCore.Player1.Time;  // pour la synchro
            VideoCore.SyncTime(t);
            
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            //  VideoCore.Player.Pause();
            VideoCore.Player1.Pause();
            VideoCore.Player2.Pause();
            //    VideoCore.SyncTime(t);
            var t = VideoCore.Player1.Time;  // pour la synchro
            VideoCore.SyncTime(t);
        }

        private void btnForward_Click(object sender, EventArgs e)
        {
            // Avance de 5 secondes
            var t = VideoCore.Player1.Time + 5000;
            VideoCore.SyncTime(t);
        }

    

        private void btnOpenForm2_Click(object sender, EventArgs e)
        {
          //  var f2 = new Form2();
          //  f2.Show();
        }



        public static class VideoCore
        {
            public static LibVLC Vlc;
            public static MediaPlayer Player1; // Form1
            public static MediaPlayer Player2; // Form2

            static VideoCore()
            {
                Core.Initialize();
                Vlc = new LibVLC();
                Player1 = new MediaPlayer(Vlc);
                Player2 = new MediaPlayer(Vlc);
            }

            public static void LoadAndPlay(string path)
            {
                var media = new Media(Vlc, path, FromType.FromPath);

                Player1.Media = media;
                Player2.Media = media.Duplicate(); // important : dupliquer le media

                Player1.Play();
                Player2.Play();
            }

            public static void SyncTime(long timeMs)
            {
                Player1.Time = timeMs;
                Player2.Time = timeMs;
            }
        }

        private void timer2_Tick(object sender, EventArgs e)  // pour afficher le temps
        {
            var t = VideoCore.Player1.Time;  // pour la synchro
            if (t<0) t = 0;             // éviter les valeurs négatives au début
            label1.Text = t.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)  // pour la synchro
        {
            //var t = VideoCore.Player1.Time;  // pour la synchro
            //VideoCore.SyncTime(t);
        }

        private void btnBackward_Click(object sender, EventArgs e)
        {
            var t = VideoCore.Player1.Time - 5000;
            VideoCore.SyncTime(t);
        }

        private void Form1_AutoSizeChanged(object sender, EventArgs e)
        {

              

        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            //panel1.Height = this.Height - 150;
            //panel1.Width = this.Width - 150;
            //videoView1.Height = panel1.Height;
            //videoView1.Width = panel1.Width;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }



        //---------------------------------------------------
    }       // public partial class Form1 : Form
}           // namespace lireunevideodans2fenetredifferente_le__3_01_2026_15h00

