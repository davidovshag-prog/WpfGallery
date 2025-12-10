using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfGallery
{
    /// <summary>
    /// Interaction logic for ImageViewerWindow.xaml
    /// </summary>
    public partial class ImageViewerWindow : Window
    {
        public ImageViewerWindow(string imagePage)
        {
            InitializeComponent();
            LoadImage(imagePage);
        }
        private void LoadImage(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return;

            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();

                FullImageViewer.Source = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не вдалося завантажити зображення: {ex.Message}", "Помилка завантаження", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
        }
    }
}
