using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Game2048WPF
{
    public enum Direction { Left, Right, Up, Down }
    public enum Difficulty { Easy, Medium, Hard }
    public enum GameMode { SinglePlayer, TwoPlayer }

    public class GameViewModel : INotifyPropertyChanged
    {
        private Tile[,] _boardPlayer1;
        private Tile[,] _boardPlayer2;
        private int _scorePlayer1;
        private int _scorePlayer2;
        private int _bestScore;
        private Difficulty _currentDifficulty = Difficulty.Medium;
        private GameMode _currentMode = GameMode.SinglePlayer;
        private int _currentPlayer = 1;
        private Random _random = new Random();

        public ObservableCollection<Tile> TilesPlayer1 { get; private set; }
        public ObservableCollection<Tile> TilesPlayer2 { get; private set; }

        public int ScorePlayer1
        {
            get => _scorePlayer1;
            set { _scorePlayer1 = value; OnPropertyChanged(); }
        }

        public int ScorePlayer2
        {
            get => _scorePlayer2;
            set { _scorePlayer2 = value; OnPropertyChanged(); }
        }

        public int BestScore
        {
            get => _bestScore;
            set { _bestScore = value; OnPropertyChanged(); }
        }

        public int CurrentPlayer
        {
            get => _currentPlayer;
            set { _currentPlayer = value; OnPropertyChanged(); }
        }

        public bool IsTwoPlayerMode => _currentMode == GameMode.TwoPlayer;

        public GameViewModel()
        {
            TilesPlayer1 = new ObservableCollection<Tile>();
            TilesPlayer2 = new ObservableCollection<Tile>();
            LoadBestScore();
            InitializeGame();
        }

        public int GetBoardSize()
        {
            if (_currentDifficulty == Difficulty.Hard)
                return 5;
            return 4;
        }

        private float GetSpawnFourProbability()
        {
            if (_currentDifficulty == Difficulty.Easy)
                return 0.3f;
            return 0.1f;
        }

        public void InitializeGame()
        {
            int size = GetBoardSize();
            _boardPlayer1 = new Tile[size, size];
            _boardPlayer2 = new Tile[size, size];

            TilesPlayer1.Clear();
            TilesPlayer2.Clear();

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    _boardPlayer1[i, j] = new Tile();
                    _boardPlayer2[i, j] = new Tile();
                    TilesPlayer1.Add(_boardPlayer1[i, j]);
                    TilesPlayer2.Add(_boardPlayer2[i, j]);
                }
            }

            NewGame();
        }

        public void NewGame()
        {
            int size = GetBoardSize();

            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                {
                    _boardPlayer1[i, j].Value = 0;
                    _boardPlayer2[i, j].Value = 0;
                }

            ScorePlayer1 = 0;
            ScorePlayer2 = 0;
            CurrentPlayer = 1;

            AddRandomTile(_boardPlayer1, size);
            AddRandomTile(_boardPlayer1, size);
            AddRandomTile(_boardPlayer2, size);
            AddRandomTile(_boardPlayer2, size);
        }

        private void AddRandomTile(Tile[,] board, int size)
        {
            var emptyCells = new System.Collections.Generic.List<(int, int)>();
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    if (board[i, j].Value == 0)
                        emptyCells.Add((i, j));

            if (emptyCells.Count == 0) return;

            var (row, col) = emptyCells[_random.Next(emptyCells.Count)];
            int value = _random.NextDouble() < GetSpawnFourProbability() ? 4 : 2;
            board[row, col].Value = value;
        }

        private Tile[,] GetCurrentBoard()
        {
            if (IsTwoPlayerMode && CurrentPlayer == 2)
                return _boardPlayer2;
            return _boardPlayer1;
        }

        public bool Move(Direction direction)
        {
            var board = GetCurrentBoard();
            int size = GetBoardSize();
            bool moved = false;

            switch (direction)
            {
                case Direction.Left: moved = MoveLeft(board, size); break;
                case Direction.Right: moved = MoveRight(board, size); break;
                case Direction.Up: moved = MoveUp(board, size); break;
                case Direction.Down: moved = MoveDown(board, size); break;
            }

            if (moved)
            {
                AddRandomTile(board, size);
                UpdateScores();

                if (!IsTwoPlayerMode && ScorePlayer1 > BestScore)
                    BestScore = ScorePlayer1;

                CheckGameEnd();
            }

            return moved;
        }

        private void UpdateScores()
        {
            int size = GetBoardSize();
            ScorePlayer1 = CalculateScore(_boardPlayer1, size);
            ScorePlayer2 = CalculateScore(_boardPlayer2, size);
        }

        private int CalculateScore(Tile[,] board, int size)
        {
            int score = 0;
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    if (board[i, j].Value > 2)
                        score += board[i, j].Value;
            return score;
        }

        private bool MoveLeft(Tile[,] board, int size)
        {
            bool moved = false;
            for (int i = 0; i < size; i++)
            {
                var row = new int[size];
                int pos = 0;
                for (int j = 0; j < size; j++)
                {
                    int val = board[i, j].Value;
                    if (val != 0)
                    {
                        if (pos > 0 && row[pos - 1] == val)
                        {
                            row[pos - 1] *= 2;
                            moved = true;
                        }
                        else
                        {
                            row[pos] = val;
                            pos++;
                        }
                    }
                }
                for (int j = 0; j < size; j++)
                {
                    if (board[i, j].Value != row[j]) moved = true;
                    board[i, j].Value = row[j];
                }
            }
            return moved;
        }

        private bool MoveRight(Tile[,] board, int size)
        {
            RotateBoard(board, size);
            RotateBoard(board, size);
            bool moved = MoveLeft(board, size);
            RotateBoard(board, size);
            RotateBoard(board, size);
            return moved;
        }

        private bool MoveUp(Tile[,] board, int size)
        {
            RotateBoard(board, size);
            RotateBoard(board, size);
            RotateBoard(board, size);
            bool moved = MoveLeft(board, size);
            RotateBoard(board, size);
            return moved;
        }

        private bool MoveDown(Tile[,] board, int size)
        {
            RotateBoard(board, size);
            bool moved = MoveLeft(board, size);
            RotateBoard(board, size);
            RotateBoard(board, size);
            RotateBoard(board, size);
            return moved;
        }

        private void RotateBoard(Tile[,] board, int size)
        {
            var rotated = new Tile[size, size];
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    rotated[j, size - 1 - i] = board[i, j];
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    board[i, j] = rotated[i, j];
        }

        private void CheckGameEnd()
        {
            int size = GetBoardSize();
            bool player1Won = HasWon(_boardPlayer1, size);
            bool player2Won = HasWon(_boardPlayer2, size);

            if (player1Won)
            {
                MessageBox.Show("Игрок 1 победил! Достигнуто 2048!", "Победа!");
            }
            else if (player2Won)
            {
                MessageBox.Show("Игрок 2 победил! Достигнуто 2048!", "Победа!");
            }
            else if (!IsTwoPlayerMode && IsGameEndedForBoard(_boardPlayer1, size))
            {
                MessageBox.Show($"Игра окончена! Ваш счёт: {ScorePlayer1}", "Game Over");
            }
            else if (IsTwoPlayerMode && IsGameEndedForBoard(_boardPlayer1, size) && IsGameEndedForBoard(_boardPlayer2, size))
            {
                string winner = ScorePlayer1 > ScorePlayer2 ? "Игрок 1" : "Игрок 2";
                MessageBox.Show($"Игра окончена! Победил {winner} со счётом {(ScorePlayer1 > ScorePlayer2 ? ScorePlayer1 : ScorePlayer2)}!", "Game Over");
            }
        }

        // Публичный метод для проверки окончания игры 
        public bool IsGameEnded()
        {
            int size = GetBoardSize();
            return IsGameEndedForBoard(_boardPlayer1, size) && IsGameEndedForBoard(_boardPlayer2, size);
        }

        private bool IsGameEndedForBoard(Tile[,] board, int size)
        {
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    if (board[i, j].Value == 0) return false;

            for (int i = 0; i < size; i++)
                for (int j = 0; j < size - 1; j++)
                    if (board[i, j].Value == board[i, j + 1].Value || board[j, i].Value == board[j + 1, i].Value)
                        return false;
            return true;
        }

        private bool HasWon(Tile[,] board, int size)
        {
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    if (board[i, j].Value >= 2048)
                        return true;
            return false;
        }

        public void SetDifficulty(Difficulty difficulty)
        {
            _currentDifficulty = difficulty;
            InitializeGame();
        }

        public void SetGameMode(GameMode mode)
        {
            _currentMode = mode;
            InitializeGame();
        }



        private void LoadBestScore()
        {
            int loaded = Properties.Settings.Default.BestScore;
            BestScore = loaded;
        }


        public void SaveBestScore()
        {
            if (IsTwoPlayerMode)
            {
                int maxScore = Math.Max(ScorePlayer1, ScorePlayer2);
                if (maxScore > BestScore)
                {
                    BestScore = maxScore;
                    Properties.Settings.Default.BestScore = maxScore;
                    Properties.Settings.Default.Save();
                }
            }
            else
            {
                if (ScorePlayer1 > BestScore)
                {
                    BestScore = ScorePlayer1;
                    Properties.Settings.Default.BestScore = ScorePlayer1;
                    Properties.Settings.Default.Save();
                }
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}

