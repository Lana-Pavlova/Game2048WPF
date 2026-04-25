using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Game2048WPF
{
    public partial class MainWindow : Window
    {
        private GameViewModel _viewModel;
        private bool _isWaitingForSwitch = false;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new GameViewModel();
            DataContext = _viewModel;

            if (gameBoard != null)
                gameBoard.ItemsSource = _viewModel.TilesPlayer1;

            if (lblPlayer1Score != null)
            {
                lblPlayer1Score.DataContext = _viewModel;
                lblPlayer1Score.SetBinding(TextBlock.TextProperty, "ScorePlayer1");
            }

            if (_viewModel != null)
                _viewModel.PropertyChanged += ViewModel_PropertyChanged;

            UpdateTitle();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }

        private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_viewModel.ScorePlayer1))
            {
                AnimateScore(lblPlayer1Score);
            }
            else if (e.PropertyName == nameof(_viewModel.ScorePlayer2))
            {
                AnimateScore(lblPlayer2Score);
            }
            else if (e.PropertyName == nameof(_viewModel.BestScore)) 
            {
                UpdateTitle();  // Обновляем заголовок при новом рекорде
            }
            else if (e.PropertyName == nameof(_viewModel.IsTwoPlayerMode) ||
                     e.PropertyName == nameof(_viewModel.CurrentPlayer))
            {
                UpdateUITwoPlayerMode();
            }
        }



        private void UpdateUITwoPlayerMode()
        {
            if (_viewModel == null) return;

            if (_viewModel.IsTwoPlayerMode)
            {
                if (borderPlayer2 != null) borderPlayer2.Visibility = Visibility.Visible;
                if (lblPlayer2Score != null)
                {
                    lblPlayer2Score.DataContext = _viewModel;
                    lblPlayer2Score.SetBinding(TextBlock.TextProperty, "ScorePlayer2");
                }
                if (lblCurrentPlayer != null)
                {
                    lblCurrentPlayer.Visibility = Visibility.Visible;
                    lblCurrentPlayer.Text = $"Ход: Игрок {_viewModel.CurrentPlayer}";
                    AnimateTextBlock(lblCurrentPlayer);
                }
                if (gameBoard != null)
                {
                    gameBoard.ItemsSource = _viewModel.CurrentPlayer == 1 ?
                        _viewModel.TilesPlayer1 : _viewModel.TilesPlayer2;
                }
            }
            else
            {
                if (borderPlayer2 != null) borderPlayer2.Visibility = Visibility.Collapsed;
                if (lblCurrentPlayer != null) lblCurrentPlayer.Visibility = Visibility.Collapsed;
                if (gameBoard != null) gameBoard.ItemsSource = _viewModel.TilesPlayer1;
            }
        }

        private void AnimateTextBlock(TextBlock textBlock)
        {
            if (textBlock == null) return;

            var animation = new DoubleAnimation
            {
                From = 1.0,
                To = 1.2,
                Duration = TimeSpan.FromMilliseconds(150),
                AutoReverse = true
            };

            var scaleTransform = new ScaleTransform(1, 1);
            textBlock.RenderTransform = scaleTransform;
            textBlock.RenderTransformOrigin = new Point(0.5, 0.5);

            scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
            scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
        }

        private async Task AnimatePlayerSwitch()
        {
            if (gameBoard == null) return;

            var fadeOut = new DoubleAnimation(1, 0.3, TimeSpan.FromMilliseconds(200));
            gameBoard.BeginAnimation(UIElement.OpacityProperty, fadeOut);

            await Task.Delay(200);

            var fadeIn = new DoubleAnimation(0.3, 1, TimeSpan.FromMilliseconds(200));
            gameBoard.BeginAnimation(UIElement.OpacityProperty, fadeIn);
        }

        private async void MakeMoveWithDelay(Direction direction)
        {
            if (_viewModel == null) return;
            if (_isWaitingForSwitch) return;

            bool wasTwoPlayerMode = _viewModel.IsTwoPlayerMode;
            int currentPlayerBefore = _viewModel.CurrentPlayer;

            bool moved = _viewModel.Move(direction);

            if (!moved) return;

            if (wasTwoPlayerMode)
            {
                gameBoard.ItemsSource = currentPlayerBefore == 1 ?
                    _viewModel.TilesPlayer1 : _viewModel.TilesPlayer2;

                await Task.Delay(50);

                _isWaitingForSwitch = true;
                await Task.Delay(800);

                await AnimatePlayerSwitch();

                if (_viewModel.IsTwoPlayerMode && !_viewModel.IsGameEnded())
                {
                    _viewModel.CurrentPlayer = currentPlayerBefore == 1 ? 2 : 1;

                    gameBoard.ItemsSource = _viewModel.CurrentPlayer == 1 ?
                        _viewModel.TilesPlayer1 : _viewModel.TilesPlayer2;
                    lblCurrentPlayer.Text = $"Ход: Игрок {_viewModel.CurrentPlayer}";
                    AnimateTextBlock(lblCurrentPlayer);
                }

                _isWaitingForSwitch = false;
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (_viewModel == null) return;
            if (_isWaitingForSwitch) return;

            Direction? direction = null;

            if (e.Key == Key.Left)
            {
                direction = Direction.Left;
                e.Handled = true;
            }
            else if (e.Key == Key.Right)
            {
                direction = Direction.Right;
                e.Handled = true;
            }
            else if (e.Key == Key.Up)
            {
                direction = Direction.Up;
                e.Handled = true;
            }
            else if (e.Key == Key.Down)
            {
                direction = Direction.Down;
                e.Handled = true;
            }

            if (direction.HasValue)
            {
                MakeMoveWithDelay(direction.Value);
            }
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel == null) return;

            // Анимация нажатия кнопки
            if (sender is Button btn)
            {
                var animation = new DoubleAnimation(0.9, 1, TimeSpan.FromMilliseconds(100));
                btn.BeginAnimation(Button.OpacityProperty, animation);
            }

            _viewModel.NewGame();

            if (gameBoard != null)
            {
                gameBoard.ItemsSource = _viewModel.IsTwoPlayerMode && _viewModel.CurrentPlayer == 2 ?
                    _viewModel.TilesPlayer2 : _viewModel.TilesPlayer1;
            }
            if (lblCurrentPlayer != null)
            {
                lblCurrentPlayer.Text = $"Ход: Игрок {_viewModel.CurrentPlayer}";
            }
        }

        private void GameMode_Changed(object sender, RoutedEventArgs e)
        {
            if (rbTwoPlayer == null || rbSinglePlayer == null) return;
            if (_viewModel == null) return;

            var mode = rbTwoPlayer.IsChecked == true ? GameMode.TwoPlayer : GameMode.SinglePlayer;
            _viewModel.SetGameMode(mode);
        }

        private void Difficulty_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_viewModel == null) return;
            if (cmbDifficulty == null) return;

            var selectedItem = cmbDifficulty.SelectedItem as ComboBoxItem;
            if (selectedItem == null) return;

            string tag = selectedItem.Tag?.ToString();
            Difficulty difficulty;

            if (tag == "Easy") difficulty = Difficulty.Easy;
            else if (tag == "Hard") difficulty = Difficulty.Hard;
            else difficulty = Difficulty.Medium;

            _viewModel.SetDifficulty(difficulty);

            UpdateBoardGrid();
        }

        private void UpdateBoardGrid()
        {
            if (_viewModel == null || gameBoard == null) return;

            int size = _viewModel.GetBoardSize();
            int cellSize = 92;
            int boardSize = size * cellSize;

            var template = new ItemsPanelTemplate();
            var gridFactory = new FrameworkElementFactory(typeof(UniformGrid));
            gridFactory.SetValue(UniformGrid.RowsProperty, size);
            gridFactory.SetValue(UniformGrid.ColumnsProperty, size);
            gridFactory.SetValue(UniformGrid.WidthProperty, (double)boardSize);
            gridFactory.SetValue(UniformGrid.HeightProperty, (double)boardSize);
            template.VisualTree = gridFactory;

            gameBoard.ItemsPanel = template;

            if (_viewModel.IsTwoPlayerMode)
            {
                gameBoard.ItemsSource = _viewModel.CurrentPlayer == 1 ?
                    _viewModel.TilesPlayer1 : _viewModel.TilesPlayer2;
            }
            else
            {
                gameBoard.ItemsSource = _viewModel.TilesPlayer1;
            }
        }
        private void AnimateScore(TextBlock scoreLabel)
        {
            if (scoreLabel == null) return;

            var animation = new DoubleAnimation
            {
                From = 1.0,
                To = 1.3,
                Duration = TimeSpan.FromMilliseconds(100),
                AutoReverse = true
            };

            var scaleTransform = new ScaleTransform(1, 1);
            scoreLabel.RenderTransform = scaleTransform;
            scoreLabel.RenderTransformOrigin = new Point(0.5, 0.5);

            scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
            scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
        }
        
        private void UpdateTitle()
        {
            if(_viewModel != null)
            {
                this.Title = $"2048 - Лучший результат: {_viewModel.BestScore}";
            }
        }
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // Прямое сохранение рекорда из интерфейса
            try
            {
                int currentScore = 0;
                if (lblPlayer1Score != null && int.TryParse(lblPlayer1Score.Text, out int score))
                {
                    currentScore = score;
                }

                int savedBest = Properties.Settings.Default.BestScore;

                if (currentScore > savedBest)
                {
                    Properties.Settings.Default.BestScore = currentScore;
                    Properties.Settings.Default.Save();
                }
            }
            catch { }

            if (_viewModel != null)
            {
                _viewModel.SaveBestScore();
            }

            base.OnClosing(e);
        }


    }

}
