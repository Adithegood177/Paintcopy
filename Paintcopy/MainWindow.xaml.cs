using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Paintcopy
{
    public partial class MainWindow : Window
    {
        private bool isDrawing = false;
        private Random rnd = new Random();

        public MainWindow()
        {
            InitializeComponent();
            UpdateColor();
        }

        
        private void ColorSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (previewBorder == null || txtRgb == null || txtHex == null) return;
            UpdateColor();
        }

        private void UpdateColor()
        {
            byte r = (byte)slRed.Value;
            byte g = (byte)slGreen.Value;
            byte b = (byte)slBlue.Value;

            
            Color currentColor = Color.FromRgb(r, g, b);

            previewBorder.Background = new SolidColorBrush(currentColor);

            txtRgb.Text = $"RGB: ({r}, {g}, {b})";
            txtHex.Text = $"HEX: #{r:X2}{g:X2}{b:X2}";
        }

        private void Lock_Changed(object sender, RoutedEventArgs e)
        {
            if (slRed == null) return;

            slRed.IsEnabled = chkLockRed.IsChecked != true;
            slGreen.IsEnabled = chkLockGreen.IsChecked != true;
            slBlue.IsEnabled = chkLockBlue.IsChecked != true;
        }

        
        private void BtnRandom_Click(object sender, RoutedEventArgs e)
        {
            
            if (chkLockRed.IsChecked != true) slRed.Value = rnd.Next(0, 256);
            if (chkLockGreen.IsChecked != true) slGreen.Value = rnd.Next(0, 256);
            if (chkLockBlue.IsChecked != true) slBlue.Value = rnd.Next(0, 256);
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            if (chkLockRed.IsChecked != true) slRed.Value = 125;
            if (chkLockGreen.IsChecked != true) slGreen.Value = 220;
            if (chkLockBlue.IsChecked != true) slBlue.Value = 90;
        }

        private void BtnClearCanvas_Click(object sender, RoutedEventArgs e)
        {
     
            drawingCanvas.Children.Clear();
        }

       
        private void Canvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            isDrawing = true;
            DrawShape(e.GetPosition(drawingCanvas)); //AI segített
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                DrawShape(e.GetPosition(drawingCanvas));
            }
        }

        private void Canvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            isDrawing = false;
        }

        private void Canvas_MouseLeave(object sender, MouseEventArgs e)
        {
            isDrawing = false; 
        }

        private void DrawShape(Point currentPosition)
        {
            Shape brushShape;
            double size = slBrushSize.Value;

            
            if (rbCircle.IsChecked == true)
            {
                brushShape = new Ellipse();
            }
            else
            {
                brushShape = new Rectangle();
            }

           
            brushShape.Width = size;
            brushShape.Height = size;
            brushShape.Fill = previewBorder.Background;

            Canvas.SetLeft(brushShape, currentPosition.X - (size / 2));
            Canvas.SetTop(brushShape, currentPosition.Y - (size / 2));

            drawingCanvas.Children.Add(brushShape);
        }
    }
}