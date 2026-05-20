using System;
using System.Drawing;
using System.Windows.Forms;

namespace KnightMovesApp
{
    public partial class Form1 : Form
    {
        private Button[,] boardButtons;
        private int[,] moveNumbers;
        private int currentMove = 1;
        private int currentRow, currentCol;
        private Random random = new Random();
        private bool isRunning = false;

        public Form1()
        {
            InitializeComponent();
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            boardButtons = new Button[8, 8];
            moveNumbers = new int[8, 8];
            
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Button btn = new Button();
                    btn.Size = new Size(60, 60);
                    btn.Location = new Point(j * 60, i * 60);
                    btn.Font = new Font("Arial", 12, FontStyle.Bold);
                    btn.BackColor = (i + j) % 2 == 0 ? Color.Beige : Color.Brown;
                    btn.Text = "";
                    btn.Tag = new Point(i, j);
                    btn.Click += BoardButton_Click;
                    
                    boardButtons[i, j] = btn;
                    panelBoard.Controls.Add(btn);
                }
            }
        }

        private void BoardButton_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                MessageBox.Show("Ход уже выполняется! Нажмите 'Сброс' для новой игры.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            Button clickedBtn = (Button)sender;
            Point pos = (Point)clickedBtn.Tag;
            
            StartKnightMove(pos.X, pos.Y);
        }

        private void StartKnightMove(int startRow, int startCol)
        {
            ResetBoard();
            
            currentRow = startRow;
            currentCol = startCol;
            currentMove = 1;
            
            moveNumbers[currentRow, currentCol] = currentMove;
            boardButtons[currentRow, currentCol].Text = currentMove.ToString();
            boardButtons[currentRow, currentCol].BackColor = Color.Yellow;
            
            isRunning = true;
            buttonReset.Enabled = true;
            
            // Запускаем ходы с небольшой задержкой для наглядности
            Timer timer = new Timer();
            timer.Interval = 500;
            timer.Tick += (s, e) => {
                if (!MakeNextMove())
                {
                    timer.Stop();
                    isRunning = false;
                    MessageBox.Show($"Игра закончена! Сделано {currentMove} ходов.", "Результат", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            timer.Start();
        }

        private bool MakeNextMove()
        {
            // Возможные ходы коня (8 направлений)
            int[] deltaRow = { -2, -2, -1, -1, 1, 1, 2, 2 };
            int[] deltaCol = { -1, 1, -2, 2, -2, 2, -1, 1 };
            
            // Собираем все возможные ходы
            var possibleMoves = new System.Collections.Generic.List<(int row, int col)>();
            
            for (int i = 0; i < 8; i++)
            {
                int newRow = currentRow + deltaRow[i];
                int newCol = currentCol + deltaCol[i];
                
                // Проверяем, что клетка в пределах доски и еще не посещена
                if (newRow >= 0 && newRow < 8 && newCol >= 0 && newCol < 8)
                {
                    if (moveNumbers[newRow, newCol] == 0)
                    {
                        possibleMoves.Add((newRow, newCol));
                    }
                }
            }
            
            // Если нет возможных ходов - игра окончена
            if (possibleMoves.Count == 0)
            {
                return false;
            }
            
            // Выбираем случайный ход
            var randomMove = possibleMoves[random.Next(possibleMoves.Count)];
            
            // Обновляем текущую позицию
            currentRow = randomMove.row;
            currentCol = randomMove.col;
            currentMove++;
            
            // Записываем номер хода
            moveNumbers[currentRow, currentCol] = currentMove;
            boardButtons[currentRow, currentCol].Text = currentMove.ToString();
            
            // Меняем цвет для наглядности
            boardButtons[currentRow, currentCol].BackColor = Color.LightGreen;
            
            // Если сделано 64 хода - победа!
            if (currentMove == 64)
            {
                return false;
            }
            
            return true;
        }

        private void ResetBoard()
        {
            // Очищаем все клетки
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    moveNumbers[i, j] = 0;
                    boardButtons[i, j].Text = "";
                    boardButtons[i, j].BackColor = (i + j) % 2 == 0 ? Color.Beige : Color.Brown;
                }
            }
            
            currentMove = 0;
            isRunning = false;
        }

        private void ButtonReset_Click(object sender, EventArgs e)
        {
            ResetBoard();
            buttonReset.Enabled = false;
            MessageBox.Show("Доска очищена. Выберите начальную клетку для нового хода коня.", "Новая игра", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ButtonAutoMove_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                MessageBox.Show("Ход уже выполняется! Нажмите 'Сброс' для новой игры.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            // Случайная начальная позиция
            Random rand = new Random();
            int startRow = rand.Next(8);
            int startCol = rand.Next(8);
            
            StartKnightMove(startRow, startCol);
        }
    }
}