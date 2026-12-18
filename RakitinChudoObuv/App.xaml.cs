using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace RakitinChudoObuv
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            EventManager.RegisterClassHandler(typeof(Window), Window.LoadedEvent, new RoutedEventHandler((sender, _) =>
            {
                if (sender is Window win && win.Icon == null)
                {
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    string[] iconNames = { "ChudoObuv.ico", "ChudoObuv.png" };
                    
                    foreach (var name in iconNames)
                    {
                        string path = Path.Combine(baseDir, "Images", name);
                        if (File.Exists(path))
                        {
                            win.Icon = new BitmapImage(new Uri(path, UriKind.Absolute));
                            break;
                        }
                    }
                }
            }));
        }
    }
}