using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;

//using LibVLCSharp.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static lireunevideodans2fenetredifferente_le__3_01_2026_15h00.Form1;

namespace lireunevideodans2fenetredifferente_le__3_01_2026_15h00
{


   // private VideoView videoView2;
    public partial class Form2 : Form
    {

        //  public static MediaPlayer SharedPlayer;
        private VideoView videoView2;


        public Form2()
        {
            InitializeComponent();


            videoView2 = new VideoView
            {
                Dock = DockStyle.Fill,
                MediaPlayer = VideoCore.Player2   // même MediaPlayer => synchro parfaite
            };
            panel1.Controls.Add(videoView2);

        }

        private void Form2_Load(object sender, EventArgs e)
        {
        
        }

        private void SyncTime(object sender, MediaPlayerTimeChangedEventArgs e) {}

        private void Form2_Resize(object sender, EventArgs e)
        {
            panel1.Height =this.Height ;
            panel1.Width = this.Width;
            videoView2.Height = panel1.Height;
            videoView2.Width = panel1.Width;
        }
  
    
    
    }



}
