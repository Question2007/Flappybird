using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Flappybird
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private Random r = new Random();
        private int score = 0;

        private bool inGame = false;


        string selectedLevel;

        private bool passed = false;

        private Rectangle fog = new Rectangle
        {
            Width = 0,
            Height = 0,
            Fill = new SolidColorBrush(Color.FromArgb(150, 200, 200, 200))
        };

        List<Rectangle> pipeTops = new List<Rectangle>();
        List<Rectangle> pipeBottoms = new List<Rectangle>();

        private int start_gap = 800;

        private List<String> levels = new List<string> { "normál", "esős", "ködös" };
        public MainWindow()
        {
            InitializeComponent();
            Pipe_Generate();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(20);
            timer.Tick += Timer_Tick;
            
            this.KeyDown += MainWindow_KeyDown;
            LevelsList.ItemsSource = levels;
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && inGame)
            { 
                double aktualisPoz = Canvas.GetTop(Bird);
                double sebesseg = -70;
                if (selectedLevel == "esős")
                {
                    sebesseg = -50;
                }
                double ujPoz = aktualisPoz + sebesseg;
                if (ujPoz > -20)
                {
                    Canvas.SetTop(Bird, ujPoz);
                    
                }
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            BirdGravity();
          
            Pipe_Move();
            Death();


            if (selectedLevel == "esős" && inGame)
            {
                Rain();
            }
        }

        private void Death()
        {
            bool isdead = false;
            if (((Canvas.GetTop(Bird) < Canvas.GetTop(PipeTop) + PipeTop.Height || Canvas.GetTop(Bird) + Bird.Height < Canvas.GetLeft(PipeBottom)) && Canvas.GetLeft(Bird) + Bird.Width > Canvas.GetLeft(PipeTop) && Canvas.GetLeft(Bird) < Canvas.GetLeft(PipeTop) + PipeTop.Width)
                || Canvas.GetTop(Bird) >= 404)
            {
                inGame = false;
                timer.Stop();
                MessageBox.Show("Game Over!");
                StartBtn.IsEnabled = true;

                Canvas.SetTop(Bird, 200);
                Canvas.SetLeft(PipeBottom, 800);
                Canvas.SetLeft(PipeTop, 800);
                score = 0;
                Levels.Opacity = 1;
                LevelsList.Opacity = 1;

                GameCanvas.Children.Remove(fog);

                isdead = true;
            }


            for (int i = 0; i < pipeTops.Count; i++) {
                if (((Canvas.GetTop(Bird) < Canvas.GetTop(pipeTops[i]) + pipeTops[i].Height || Canvas.GetTop(Bird) + Bird.Height > Canvas.GetTop(pipeBottoms[i])) && Canvas.GetLeft(Bird) + Bird.Width > Canvas.GetLeft(pipeTops[i]) && Canvas.GetLeft(Bird) < Canvas.GetLeft(pipeTops[i]) + pipeTops[i].Width)
        || Canvas.GetTop(Bird) >= 404)
                {
                    isdead = true;
                    break;
                    inGame = false;
                    timer.Stop();
                    MessageBox.Show("Game Over!");
                    StartBtn.IsEnabled = true;

                    Canvas.SetTop(Bird, 200);
                    //Canvas.SetLeft(pipeBottoms[i], 800);
                    //Canvas.SetLeft(pipeTops[i], 800);
                   
                    score = 0;
                    Levels.Opacity = 1;
                    LevelsList.Opacity = 1;

                    GameCanvas.Children.Remove(pipeTops[i]);
                    GameCanvas.Children.Remove(pipeBottoms[i]);
                    GameCanvas.Children.Remove(fog);
                }

                if (isdead)
                {
                    inGame = false;
                    timer.Stop();
                    MessageBox.Show("Game Over!");
                    StartBtn.IsEnabled = true;

                    Canvas.SetTop(Bird, 200);
                    Canvas.SetLeft(PipeBottom, 800);
                    Canvas.SetLeft(PipeTop, 800);
                    score = 0;
                    ScoreText.Text = "Score: " + score;
                    Levels.Opacity = 1;
                    LevelsList.Opacity = 1;

                    for (int k = 0; k < pipeTops.Count; k++)
                    {
                        GameCanvas.Children.Remove(pipeTops[k]);
                        GameCanvas.Children.Remove(pipeBottoms[k]);
                    }

                    pipeTops.Clear();
                    pipeBottoms.Clear();
                    
                    GameCanvas.Children.Remove(fog);
                }
            }

        }

        private void Pipe_Generate()
        {
            for (int i = 0; i < 3; i++)
            {
                Rectangle pipeTop = new Rectangle
                {
                    Width = 50,
                    Height = 250,
                    Fill = Brushes.Green
                };
                Rectangle pipeBottom = new Rectangle
                {
                    Width = 50,
                    Height = 250,
                    Fill = Brushes.Green
                };
 
                pipeTops.Add(pipeTop);
                pipeBottoms.Add(pipeBottom);
                GameCanvas.Children.Add(pipeTop);
                GameCanvas.Children.Add(pipeBottom);

                
            }

            for (int i = 0; i < 3; i++)
            {
                int randTop = r.Next(-50, 0);
                Canvas.SetLeft(pipeTops[i], start_gap);
                Canvas.SetTop(pipeTops[i], randTop);
                Canvas.SetLeft(pipeBottoms[i], start_gap);
                Canvas.SetTop(pipeBottoms[i], randTop + 350);
                start_gap += 300;


            }

            int hatarvonal = -50; 

            if (Canvas.GetLeft(PipeBottom) <= hatarvonal)
            {
                int alsoCsatornaPoz = r.Next(234, 350);
                int felsoCsatornaPoz = alsoCsatornaPoz - 370;
                Canvas.SetTop(PipeBottom, alsoCsatornaPoz);
                Canvas.SetTop(PipeTop, felsoCsatornaPoz);
                Canvas.SetLeft(PipeBottom, 500);
                Canvas.SetLeft(PipeTop, 500);

                passed = false;
            }

        }

        private void Pipe_Move()
        {
            double pipeSpeed = 8;
            double aktualisTopPoz = Canvas.GetLeft(PipeTop);
            double aktualisBottomPoz = Canvas.GetLeft(PipeBottom);
            Canvas.SetLeft(PipeTop, aktualisTopPoz - pipeSpeed);
            Canvas.SetLeft(PipeBottom, aktualisBottomPoz - pipeSpeed);

            for (int i = 0; i < pipeTops.Count; i++) {

                double topKlonPoz = Canvas.GetLeft(pipeTops[i]);
                double bottomKlonPoz = Canvas.GetLeft(pipeBottoms[i]);

                Canvas.SetLeft(pipeTops[i], topKlonPoz - pipeSpeed);
                Canvas.SetLeft(pipeBottoms[i], bottomKlonPoz - pipeSpeed);
                if (topKlonPoz - pipeSpeed <= -50)
                {
                    topKlonPoz = 800;
                    bottomKlonPoz = 800;
                    Canvas.SetLeft(pipeTops[i], topKlonPoz);
                    Canvas.SetLeft(pipeBottoms[i], bottomKlonPoz);
                }

                if (Canvas.GetLeft(pipeTops[i]) + pipeTops[i].Width < Canvas.GetLeft(Bird) - 90 && !passed)
                {
                    score += 1;
                    ScoreText.Text = "Score: " + score;
                    passed = true;
                }
            }


            if (Canvas.GetLeft(PipeTop) + PipeTop.Width < Canvas.GetLeft(Bird) -90 && !passed)
            {
                score += 1;
                ScoreText.Text = "Score: " + score;
                passed = true;
            }
        }

        private void BirdGravity()
        {
            double aktualisPoz = Canvas.GetTop(Bird);
            double sebesseg = 4;
            double ujPoz = aktualisPoz + sebesseg;
            Canvas.SetTop(Bird, ujPoz);
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (LevelsList.SelectedItem != null)
            {
                selectedLevel = LevelsList.SelectedItem.ToString();
                MessageBox.Show($"Selected Level: {selectedLevel}");
                inGame = true;
                score = 0;
                ScoreText.Text = "Score: 0";
                timer.Start();
                StartBtn.IsEnabled = false;
                Levels.Opacity = 0;
                LevelsList.Opacity = 0;

                if (selectedLevel == "esős")
                {
                    GameCanvas.Background = new SolidColorBrush(Color.FromRgb(100, 100, 100));
                    Kod.Visibility = Visibility.Hidden;
                }

                else if (selectedLevel == "ködös")    
                {
                    GameCanvas.Children.Add(fog);
                    fog.Width = GameCanvas.ActualWidth;
                    fog.Height = GameCanvas.ActualHeight;
                    Kod.Visibility = Visibility.Visible;
                    GameCanvas.Background = new SolidColorBrush(Color.FromRgb(100, 100, 100));
                }
                else
                {
                    GameCanvas.Background = new SolidColorBrush(Color.FromRgb(135, 206, 235));
                    Kod.Visibility = Visibility.Hidden;
                }
            }
            else
            {
                MessageBox.Show("Kérlek válassz egy pályát");
            }


        }

        private void Rain()
        {
            if (new Random().Next(0, 100) < 12)
            {
                Rectangle rain = new Rectangle
                {
                    Width = 5,
                    Height = 15,
                    Fill = Brushes.Blue
                };
                Canvas.SetLeft(rain, new Random().Next(0, (int)GameCanvas.ActualWidth));
                Canvas.SetTop(rain, 0);
                GameCanvas.Children.Add(rain);
                DispatcherTimer rainTimer = new DispatcherTimer();
                rainTimer.Interval = TimeSpan.FromMilliseconds(20);
                rainTimer.Tick += (s, args) =>
                {
                    double rainTop = Canvas.GetTop(rain);
                    Canvas.SetTop(rain, rainTop + 5);
                    if (rainTop > GameCanvas.ActualHeight)
                    {
                        GameCanvas.Children.Remove(rain);
                        rainTimer.Stop();
                    }
                };
                rainTimer.Start();
            }
        }
    }
}