using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows;
using System.Windows.Media.Imaging;
using VideoOS.Platform;

namespace MilestoneLiveViewNet8
{
    public partial class MainWindow : Window
    {
        private Thread _streamThread;
        private bool _running;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Closed += OnClosed;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // Aquí usaremos MJPEG por HTTP
            StartMjpegStream("https://mi-servidor.xprotect.com:8081", "usuario", "password", "cam1");
        }

        private void StartMjpegStream(string baseUrl, string user, string pass, string cameraId)
        {
            _running = true;
            _streamThread = new Thread(() =>
            {
                string url = $"{baseUrl}/mjpeg/{cameraId}";
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Credentials = new NetworkCredential(user, pass);

                using var response = request.GetResponse();
                using var stream = response.GetResponseStream();
                var boundary = response.ContentType.Split('=')[1];
                var reader = new BinaryReader(stream);

                while (_running)
                {
                    try
                    {
                        // Leer el contenido del frame JPEG
                        MemoryStream frame = new MemoryStream();
                        int b;
                        while ((b = reader.ReadByte()) >= 0)
                        {
                            frame.WriteByte((byte)b);
                            if (frame.Length > 2 &&
                                frame.GetBuffer()[frame.Length - 2] == 0xFF &&
                                frame.GetBuffer()[frame.Length - 1] == 0xD9) // fin del JPEG
                            {
                                frame.Position = 0;
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    BitmapImage img = new BitmapImage();
                                    img.BeginInit();
                                    img.CacheOption = BitmapCacheOption.OnLoad;
                                    img.StreamSource = frame;
                                    img.EndInit();
                                    videoImage.Source = img;
                                });
                                frame = new MemoryStream();
                            }
                        }
                    }
                    catch { break; }
                }
            });
            _streamThread.Start();
        }

        private void OnClosed(object sender, EventArgs e)
        {
            _running = false;
            _streamThread?.Join();
        }
    }
}
