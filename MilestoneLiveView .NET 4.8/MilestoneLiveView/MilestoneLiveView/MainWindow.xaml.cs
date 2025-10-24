using System;
using System.Linq;
using System.Net;
using System.Windows;
using VideoOS.Platform;
using VideoOS.Platform.Login;
using VideoOS.Platform.Messaging;
using VideoOS.Platform.SDK.Platform;

namespace MilestoneLiveView
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Inicializar entorno
                VideoOS.Platform.SDK.Environment.Initialize();

                // Conexión al servidor
                var uri = new Uri("https://mi-servidor.xprotect.com:8081");
                string user = "miUsuario";
                string pass = "miPassword";

                var credential = new NetworkCredential(user, pass);
                var loginSettings = new LoginSettings(uri, credential, AuthenticationType.Basic);

                Environment.Login(loginSettings);

                if (!Environment.IsLoggedIn)
                {
                    MessageBox.Show("Error al conectar al servidor.");
                    return;
                }

                // Obtener cámaras
                var cameras = Configuration.Instance.GetItemsByKind(Kind.Camera);
                var camera = cameras.FirstOrDefault();
                if (camera == null)
                {
                    MessageBox.Show("No se encontraron cámaras.");
                    return;
                }

                string rtspUrl = $"rtsp://{user}:{pass}@{uri.Host}:554/live/{camera.FQID.ObjectId}";
                MessageBox.Show($"RTSP: {rtspUrl}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
