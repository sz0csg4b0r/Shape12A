using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Shape12A
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static int animCounter = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void myRectangle_MouseDown(object sender, MouseButtonEventArgs e)
        {
            animCounter++;
            if (animCounter % 2 == 1)
            {
                Rectangle rectangle = sender as Rectangle;
                RotateTransform rt = rectangle.RenderTransform as RotateTransform;
                DoubleAnimation anim = new DoubleAnimation()
                {
                    From = 0,
                    To = 360,
                    Duration = TimeSpan.FromSeconds(2),
                };
                rt.BeginAnimation(RotateTransform.AngleProperty, anim);
            }
            else
            {
                Rectangle rectangle = sender as Rectangle;
                RotateTransform rt = rectangle.RenderTransform as RotateTransform;
                DoubleAnimation anim = new DoubleAnimation()
                {
                    From = 0,
                    To = -360,
                    Duration = TimeSpan.FromSeconds(2),
                };
                rt.BeginAnimation(RotateTransform.AngleProperty, anim);
            }
        }
    }
}