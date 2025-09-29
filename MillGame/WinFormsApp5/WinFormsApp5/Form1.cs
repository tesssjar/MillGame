// Mlyn 
// Herasymov Ivan, II. roñnik 
// zimni semestr 2023 / 24 
// Programovani NPRG031 

using System.Dynamic;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using static System.Formats.Asn1.AsnWriter;

namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        public int currentPlayer;
        public Button prevButton;
        public bool isMoving;
        public int stage = 0;
        public Image white;
        public Image black;
        public GameBoard gameBoard;
        public GameLogic gameLogic;
        public BotLogic botLogic;
        public MinimaxAlgorithm minimaxAlgorithm;
        public AlphaBetaAlgorithm alphaBetaAlgorithm;

        const int mapSize = 7;
        public const int cellSize = 50;
        const int gridSize = 100;
        public static int[,] grid = { { 0, 3 }, { 0, 6 }, { 1, 3 }, { 1, 5 }, { 2, 3 }, { 2, 4 }, { 3, 4 }, { 3, 5 }, { 3, 6 } };
        List<int> playerMillsX = new List<int>();
        List<int> playerMillsY = new List<int>();
        bool rowx1 = false;
        bool rowy1 = false;
        bool rowx2 = false;
        bool rowy2 = false;
        public bool undoRemov = false;
        public List<Button> removed1st = new List<Button>();
        public List<Button> removed2nd = new List<Button>();

        public Point[][] mills = new Point[][]
        {
            new Point[] { new Point(0, 0), new Point(300, 0), new Point(600, 0) },
            new Point[] { new Point(100, 100), new Point(300, 100), new Point(500, 100) },
            new Point[] { new Point(200, 200), new Point(300, 200), new Point(400, 200) },
            new Point[] { new Point(0, 300), new Point(100, 300), new Point(200, 300) },
            new Point[] { new Point(400, 300), new Point(500, 300), new Point(600, 300) },
            new Point[] { new Point(200, 400), new Point(300, 400), new Point(400, 400) },
            new Point[] { new Point(100, 500), new Point(300, 500), new Point(500, 500) },
            new Point[] { new Point(0, 600), new Point(300, 600), new Point(600, 600) },
            new Point[] { new Point(0, 0), new Point(0, 300), new Point(0, 600) },
            new Point[] { new Point(100, 100), new Point(100, 300), new Point(100, 500) },
            new Point[] { new Point(200, 200), new Point(200, 300), new Point(200, 400) },
            new Point[] { new Point(300, 0), new Point(300, 100), new Point(300, 200) },
            new Point[] { new Point(300, 400), new Point(300, 500), new Point(300, 600) },
            new Point[] { new Point(400, 200), new Point(400, 300), new Point(400, 400) },
            new Point[] { new Point(500, 100), new Point(500, 300), new Point(500, 500) },
            new Point[] { new Point(600, 0), new Point(600, 300), new Point(600, 600) },
        };

        public bool found = false;

        string path = Environment.CurrentDirectory;

        public Form1()
        {
            InitializeComponent();
            if (MenuForm.GameMode == 1) { this.Text = "Player vs MiniMax"; } else if (MenuForm.GameMode == 2) { this.Text = "Player vs AlphaBeta"; } else if (MenuForm.GameMode == 3) { this.Text = "MiniMax vs AlphaBeta"; }
            gameBoard = new GameBoard(this);
            gameLogic = new GameLogic(this);
            botLogic = new BotLogic(this);
            minimaxAlgorithm = new MinimaxAlgorithm(this);
            alphaBetaAlgorithm = new AlphaBetaAlgorithm(this);

            white = new Bitmap(new Bitmap(Environment.CurrentDirectory + @"..\\..\\..\\..\\sprites\\w.png"), new Size(40, 40));  
            black = new Bitmap(new Bitmap(Environment.CurrentDirectory + @"..\\..\\..\\..\\sprites\\b.png"), new Size(40, 40));
            Init();
        }

        public void Init()
        {
            
            if (MenuForm.GameMode == 1) { this.Text = "PvM"; } else if (MenuForm.GameMode == 2) { this.Text = "PvA"; } else if (MenuForm.GameMode == 3) { this.Text = "MvA"; }
            currentPlayer = 1;
            isMoving = false;

            gameBoard.CreateBoard();
            //if (MenuForm.GameMode == 3) { gameLogic.AiVsAi(); }
        }

        public void MakeAiMove(object sender, EventArgs e) {
            if (stage < 18) { botLogic.MakeBotPlace(); }
            else if (currentPlayer == 1) { 
                botLogic.MakeBotMove(true);
                gameLogic.CheckWinner();
            } else if (currentPlayer == 2) { 
                botLogic.MakeBotMove(false);
                gameLogic.CheckWinner();
            }
        }

        public void onPress(object sender, EventArgs e)
        {
            if (MenuForm.GameMode == 1)
            {
                Button pressedButton = sender as Button;
                if (gameLogic.isMill)
                {
                    if (pressedButton.Tag != null)
                    {
                        if (int.Parse(pressedButton.Tag.ToString()) == currentPlayer)
                        {
                            pressedButton.Tag = null;
                            pressedButton.Image = null;
                            gameLogic.isMill = false;
                            if (stage < 18) { botLogic.MakeBotPlace(); }
                            else { botLogic.MakeBotMove(true); }
                        }
                    }
                }
                else
                if (pressedButton.Tag == null && stage < 18)
                {
                    pressedButton.Tag = currentPlayer;
                    pressedButton.Image = currentPlayer == 1 ? white : black;
                    gameLogic.CheckMill(currentPlayer, pressedButton);
                    gameLogic.SwitchPlayer();
                    stage++;
                }
                else if (stage >= 18)
                {
                    if (isMoving)
                    {
                        if (pressedButton.Tag == null && gameLogic.IsAround(pressedButton, prevButton))
                        {
                            if (prevButton != null)
                            {
                                pressedButton.Tag = prevButton.Tag;
                                pressedButton.Image = prevButton.Image;
                                prevButton.Image = null;
                                prevButton.Tag = null;
                                isMoving = false;
                                gameLogic.CheckMill(currentPlayer, pressedButton);
                                gameLogic.SwitchPlayer();
                            }
                        }
                        else { isMoving = false; }
                    }
                    else if (pressedButton.Tag != null)
                    {
                        if (int.Parse(pressedButton.Tag.ToString()) == currentPlayer)
                        {
                            prevButton = pressedButton;
                            isMoving = true;
                        }
                    }
                }
                if (!isMoving)
                {
                    gameLogic.CheckMill(currentPlayer == 1 ? 2 : 1, pressedButton);
                    gameLogic.CheckWinner();
                }
            } else if (MenuForm.GameMode == 2)
            {
                Button pressedButton = sender as Button;
                if (gameLogic.isMill)
                {
                    if (pressedButton.Tag != null)
                    {
                        if (int.Parse(pressedButton.Tag.ToString()) == currentPlayer)
                        {
                            pressedButton.Tag = null;
                            pressedButton.Image = null;
                            gameLogic.isMill = false;
                            if (stage < 18) { botLogic.MakeBotPlace(); }
                            else { botLogic.MakeBotMove(false); }
                        }
                    }
                }
                else
                if (pressedButton.Tag == null && stage < 18)
                {
                    pressedButton.Tag = currentPlayer;
                    pressedButton.Image = currentPlayer == 1 ? white : black;
                    gameLogic.CheckMill(currentPlayer, pressedButton);
                    gameLogic.SwitchPlayer();
                    stage++;
                }
                else if (stage >= 18)
                {
                    if (isMoving)
                    {
                        if (pressedButton.Tag == null && gameLogic.IsAround(pressedButton, prevButton))
                        {
                            if (prevButton != null)
                            {
                                pressedButton.Tag = prevButton.Tag;
                                pressedButton.Image = prevButton.Image;
                                prevButton.Image = null;
                                prevButton.Tag = null;
                                isMoving = false;
                                gameLogic.CheckMill(currentPlayer, pressedButton);
                                gameLogic.SwitchPlayer();
                            }
                        }
                        else { isMoving = false; }
                    }
                    else if (pressedButton.Tag != null)
                    {
                        if (int.Parse(pressedButton.Tag.ToString()) == currentPlayer)
                        {
                            prevButton = pressedButton;
                            isMoving = true;
                        }
                    }
                }
                if (!isMoving)
                {
                    gameLogic.CheckMill(currentPlayer == 1 ? 2 : 1, pressedButton);
                    gameLogic.CheckWinner();
                }
            }
        }

        

        public Button[] GetAvailableMoves(Button but, Button[] buttons = null)
        {
            if (buttons == null)
            {
                return Controls.OfType<Button>().Where(_ => _.Tag == null && gameLogic.IsAround(but, _)).ToArray();
            }
            else
            {
                return buttons.Where(_ => _.Tag == null && gameLogic.IsAround(but, _)).ToArray();
            }
        }

        public void RemoveOpponentPiece(Button pressedButton, int player)
        {
            if (pressedButton.Tag != null)
            {
                int opponentPlayer = (player == 1) ? 2 : 1;

                if (int.Parse(pressedButton.Tag.ToString()) == opponentPlayer)
                {
                    pressedButton.Tag = null;
                    pressedButton.Image = null;
                    if (stage >= 18) { if (opponentPlayer == 1) { removed1st.Add(pressedButton); } else removed2nd.Add(pressedButton); }
                    gameLogic.isMill = false;

                }
            }
        }

        public List<Button> MakeListCopy(List<Button> list)
        {
            List<Button> copy = new List<Button>();
            foreach (Button button in list)
            {
                Button butcopy = new Button();
                butcopy.Location = new Point(button.Location.X, button.Location.Y);
                button.Size = new Size(cellSize, cellSize);
                butcopy.Tag = button.Tag;
                butcopy.Image = button.Image;
                 butcopy.Click += onPress;
                copy.Add(butcopy);
            }
            return copy;
        }

        public Button[] MakeArrCopy(Button[] list)
        {
            Button[] copy = new Button[list.Length];
            int i = 0;
            foreach (Button button in list)
            {
                copy[i] = new Button();
                copy[i].Location = new Point(button.Location.X, button.Location.Y);
                copy[i].Size = new Size(cellSize, cellSize);
                copy[i].Tag = button.Tag;
                copy[i].Image = button.Image;
                copy[i].Click += onPress;
                i++;
            }
            return copy;
        }

        public void MakeButtonCopy(Button to, Button from)
        {
            to = new Button();

            to.Location = new Point(from.Location.X, from.Location.Y);
            to.Size = new Size(cellSize, cellSize);
            to.Tag = from.Tag;
            to.Image = from.Image;
            to.Click += onPress;
        }
    }
}