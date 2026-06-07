using System;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Mario
{
    public partial class MainWindow : Window
    {
        private BitmapImage spriteSheet;
        private DispatcherTimer timer;

        private int frameIndex = 0;

      
        private const int Columns = 6;
        private const int TotalFrames = 9;

        private int frameWidth;
        private int frameHeight;

        public MainWindow()
        {
            InitializeComponent();

            spriteSheet = new BitmapImage(
                new Uri(@"C:\Users\Lenovo\Desktop\Logistiks\Mario\Mario\Resource\mario.png", UriKind.Absolute));

          
            frameWidth = spriteSheet.PixelWidth / Columns;
            frameHeight = spriteSheet.PixelHeight / 2;

            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(120)
            };

            timer.Tick += Timer_Tick;
            timer.Start();

            ShowFrame();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            frameIndex++;

            if (frameIndex >= TotalFrames)
                frameIndex = 0;

            ShowFrame();
        }

        private void ShowFrame()
        {
            int x;
            int y;

            if (frameIndex < 6)
            {
                
                x = frameIndex * frameWidth;
                y = 0;
            }
            else
            {
               
                x = (frameIndex - 6) * frameWidth;
                y = frameHeight;
            }

            if (x + frameWidth > spriteSheet.PixelWidth || y + frameHeight > spriteSheet.PixelHeight)
            {
                return;
            }

            spriteImage.Source = new CroppedBitmap(spriteSheet, new Int32Rect(x, y, frameWidth, frameHeight));
        }
    }
}