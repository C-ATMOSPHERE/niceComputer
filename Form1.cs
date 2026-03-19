using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using AxWMPLib;
using WMPLib;

namespace niceComputer
{
    public partial class Form1 : Form
    {
        private const string VideoResourceName = "niceComputer.video.nice.mp4";
        private readonly string _tempVideoPath;

        public Form1()
        {
            InitializeComponent();

            _tempVideoPath = ExtractEmbeddedVideo();
            PlayVideo(_tempVideoPath);

            axWindowsMediaPlayer1.PlayStateChange += OnPlayStateChanged;
        }

        private static string ExtractEmbeddedVideo()
        {
            var tempPath = Path.Combine(Path.GetTempPath(), $"niceComputer_{Guid.NewGuid():N}.mp4");

            using (var resourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(VideoResourceName))
            using (var fileStream = File.Create(tempPath))
            {
                resourceStream.CopyTo(fileStream);
            }

            return tempPath;
        }

        private void PlayVideo(string filePath)
        {
            axWindowsMediaPlayer1.URL = filePath;
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        private void OnPlayStateChanged(object sender, _WMPOCXEvents_PlayStateChangeEvent e)
        {
            if (e.newState == (int)WMPPlayState.wmppsMediaEnded)
            {
                MessageBox.Show("Thannk");
                //CMD.Run("shutdown", "/s /t 2");
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            axWindowsMediaPlayer1.PlayStateChange -= OnPlayStateChanged;
            CleanupTempFile();
            base.OnFormClosed(e);
        }

        private void CleanupTempFile()
        {
            try
            {
                if (File.Exists(_tempVideoPath))
                    File.Delete(_tempVideoPath);
            }
            catch (IOException)
            {
                
            }
        }
    }
}
