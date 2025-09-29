using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp5
{
    public class GameLogic
    {
        private Form1 form;
        public bool isMill = false;

        public GameLogic(Form1 form)
        {
            this.form = form;
        }

        public Button[] GetEmptyButtons(Button[] btns)
        {
            return btns.Where(but => but.Tag == null).ToArray();
        }

        public void SwitchPlayer()
        {
            form.currentPlayer = form.currentPlayer == 1 ? 2 : 1;
            if (MenuForm.GameMode != 3)
            {
                if ((form.currentPlayer == 2) && (form.stage >= 18) && (!isMill))
                {
                    if (MenuForm.GameMode == 1) { form.botLogic.MakeBotMove(true); }
                    else if (MenuForm.GameMode == 2) { form.botLogic.MakeBotMove(false); }
                }
                if ((form.currentPlayer == 2) && (form.stage < 18) && (!isMill)) { form.botLogic.MakeBotPlace(); }
            }
        }
        public List<Move> GetAllPossibleMoves(int player, Button[] gameState)
        {
            List<Move> possibleMoves = new List<Move>();

            Button[] playerButtons = gameState.Where(but => but.Tag != null && int.Parse(but.Tag.ToString()) == player).ToArray();

            foreach (Button fromButton in playerButtons)
            {
                // Get all available moves for this button
                Button[] availableMoves = form.GetAvailableMoves(fromButton);

                // Create Move objects for each possible "from" and "to" combination
                foreach (Button toButton in availableMoves)
                {
                    // Add the move to the list of possible moves
                    possibleMoves.Add(new Move(fromButton, toButton));
                }
            }

            return possibleMoves;
        }



        public bool IsAround(Button b1, Button b2)
        {
            if ((Math.Abs(b1.Location.X - b2.Location.X) == 100 && Math.Abs(b1.Location.Y - b2.Location.Y) == 0) || (Math.Abs(b1.Location.X - b2.Location.X) == 0 && Math.Abs(b1.Location.Y - b2.Location.Y) == 100)) { return true; }
            else if ((((b1.Location.X == 0) || (b1.Location.X == 600)) && (b1.Location.Y != 300)) || (((b1.Location.Y == 0) || (b1.Location.Y == 600)) && (b1.Location.X != 300)))
            {
                if ((Math.Abs(b1.Location.X - b2.Location.X) == 300 && Math.Abs(b1.Location.Y - b2.Location.Y) == 0) || (Math.Abs(b1.Location.X - b2.Location.X) == 0 && Math.Abs(b1.Location.Y - b2.Location.Y) == 300)) { return true; }
                else if ((b1.Location.X == b2.Location.X) && (Math.Abs(b1.Location.Y - b2.Location.Y) != 200) && (Math.Abs(b1.Location.Y - b2.Location.Y) != 600)) { return true; }
            }
            else if ((((b2.Location.X == 0) || (b2.Location.X == 600)) && (b2.Location.Y != 300)) || (((b2.Location.Y == 0) || (b2.Location.Y == 600)) && (b2.Location.X != 300)))
            {
                if ((Math.Abs(b1.Location.X - b2.Location.X) == 300 && Math.Abs(b1.Location.Y - b2.Location.Y) == 0) || (Math.Abs(b1.Location.X - b2.Location.X) == 0 && Math.Abs(b1.Location.Y - b2.Location.Y) == 300)) { return true; }
                else if ((b1.Location.X == b2.Location.X) && (Math.Abs(b1.Location.Y - b2.Location.Y) != 200) && (Math.Abs(b1.Location.Y - b2.Location.Y) != 600)) { return true; }
            }
            else if ((b1.Location.X == 100) || (b1.Location.X == 500))
            {
                if ((Math.Abs(b1.Location.X - b2.Location.X) == 200 && Math.Abs(b1.Location.Y - b2.Location.Y) == 0) || (Math.Abs(b1.Location.X - b2.Location.X) == 0 && Math.Abs(b1.Location.Y - b2.Location.Y) == 200)) { return true; }
            }
            else if ((b2.Location.X == 100) || (b2.Location.X == 500))
            {
                if ((Math.Abs(b1.Location.X - b2.Location.X) == 200 && Math.Abs(b1.Location.Y - b2.Location.Y) == 0) || (Math.Abs(b1.Location.X - b2.Location.X) == 0 && Math.Abs(b1.Location.Y - b2.Location.Y) == 200)) { return true; }
            }
            return false;
        }

        public Button FindAlmostMill(Button[] playerBtns, Button[] freeBtns) {
            foreach (Point[] mill in form.mills)
            {
                Button b1 = playerBtns.FirstOrDefault(b => b.Location == mill[0]);
                Button b2 = playerBtns.FirstOrDefault(b => b.Location == mill[1]);
                Button b3 = playerBtns.FirstOrDefault(b => b.Location == mill[2]);

                if (b1 != null && b2 != null && b3 == null)
                {
                    Button b = freeBtns.FirstOrDefault(fb => fb.Location == mill[2]);
                    if (b != null) return b;
                }
                if (b1 != null && b2 == null && b3 != null)
                {
                    Button b = freeBtns.FirstOrDefault(fb => fb.Location == mill[1]);
                    if (b != null) return b;
                }
                if (b1 == null && b2 != null && b3 != null)
                {
                    Button b = freeBtns.FirstOrDefault(fb => fb.Location == mill[0]);
                    if (b != null) return b;
                }
            }

            return null;
        }

        public Button FindAlmostMillToDelete(Button[] playerBtns, Button[] freeBtns)
        {
            foreach (Point[] mill in form.mills)
            {
                Button b1 = playerBtns.FirstOrDefault(b => b.Location == mill[0]);
                Button b2 = playerBtns.FirstOrDefault(b => b.Location == mill[1]);
                Button b3 = playerBtns.FirstOrDefault(b => b.Location == mill[2]);

                if (b1 != null && b2 != null && b3 == null)
                {
                    Button b = playerBtns.FirstOrDefault(fb => fb.Location == mill[0]);
                    if (b != null) return b;
                }
                if (b1 != null && b2 == null && b3 != null)
                {
                    Button b = playerBtns.FirstOrDefault(fb => fb.Location == mill[2]);
                    if (b != null) return b;
                }
                if (b1 == null && b2 != null && b3 != null)
                {
                    Button b = playerBtns.FirstOrDefault(fb => fb.Location == mill[1]);
                    if (b != null) return b;
                }
            }

            return null;
        }

        public void CheckMill(int player, Button move, Button[] butns = null)
        {
            if (butns == null)
            {
                butns = form.Controls.OfType<Button>().Where(but => but.Tag != null).ToArray();
            }
            foreach (var mill in form.mills)
            {
                if (mill.Contains(move.Location))
                {
                    bool isMillFormed = true;

                    foreach (var point in mill)
                    {
                        Button button = butns.FirstOrDefault(b => b.Location == point);

                        if (button == null || button.Tag == null || int.Parse(button.Tag.ToString()) != player)
                        {
                            isMillFormed = false;
                            break;
                        }
                    }

                    if (isMillFormed)
                    {
                        form.gameLogic.isMill = true;
                        return;
                    }
                }
            }

            isMill = false;
        }

        public void ApplyMove(Button to, Button from, int player, Button[] butns = null)
        {
            to.Tag = from.Tag;
            to.Image = from.Image;
            from.Tag = null;
            from.Image = null;
        }

        public void CheckWinner()
        {
            if (form.stage >= 18)
            {
                Button[] buttons = form.Controls.OfType<Button>().Where(but => but.Tag != null).ToArray();
                Button[] player1But = buttons.Where(but => int.Parse(but.Tag.ToString()) == 1).ToArray();
                Button[] player2But = buttons.Where(but => int.Parse(but.Tag.ToString()) == 2).ToArray();

                bool isMoves1 = false;
                bool isMoves2 = false;

                foreach (Button but in player1But)
                {
                    if (form.GetAvailableMoves(but).Length > 0) { isMoves1 = true; break; }
                }

                foreach (Button but in player2But)
                {
                    if (form.GetAvailableMoves(but).Length > 0) { isMoves2 = true; break; }
                }

                if ((player1But.Length < 3) || (!isMoves1)) { if (MenuForm.GameMode == 3) MessageBox.Show("AlphaBeta Wins!"); else MessageBox.Show("Bot Wins!"); }
                if ((player2But.Length < 3) || (!isMoves2)) { if (MenuForm.GameMode == 3) MessageBox.Show("MiniMax Wins!"); else MessageBox.Show("Player Wins!"); }
            }
        }

        public bool CheckGameOver(Button[] btns, int player)
        {
            Button[] buttons = btns.Where(but => but.Tag != null).ToArray();
            Button[] opBut = buttons.Where(but => int.Parse(but.Tag.ToString()) == ((player == 1) ? 2 : 1)).ToArray();

            bool isMoves = false;

            foreach (Button but in opBut)
            {
                if (form.GetAvailableMoves(but, btns).Length > 0) { isMoves = true; break; }
            }

            if ((opBut.Length < 3) || (!isMoves)) { return true; }
            return false;
        }

        public int Evaluate(Button[] gameState, int currentPlayer)
        {
            int score = 0;
            int opponentPlayer = (currentPlayer == 1) ? 2 : 1;

            // 1. Number of Pieces
            int currentPlayerPieces = gameState.Count(b => b.Tag != null && int.Parse(b.Tag.ToString()) == currentPlayer);
            int opponentPieces = gameState.Count(b => b.Tag != null && int.Parse(b.Tag.ToString()) == opponentPlayer);

            score += (currentPlayerPieces - opponentPieces) * 100; // Higher weight for more pieces

            int currentPlayerAlmostMills = CountAlmostMills(gameState, currentPlayer);
            int opponentAlmostMills = CountAlmostMills(gameState, opponentPlayer);

            score += (currentPlayerAlmostMills - opponentAlmostMills) * 50; // Moderate weight for almost mills
            //if (CheckGameOver(gameState, 1)) return int.MaxValue;
            //if (CheckGameOver(gameState, 2)) return int.MinValue;
            //if (CheckGameOver(gameState, currentPlayer)) { return int.MinValue; }
            //if (CheckGameOver(gameState, (currentPlayer == 1) ? 2 : 1)) { return int.MaxValue; }
            return score;
        }

        public  bool CheckGameOver(Button[] btns)
        {
            Button[] buttons = btns.Where(but => but.Tag != null).ToArray();
            Button[] player1But = buttons.Where(but => int.Parse(but.Tag.ToString()) == 1).ToArray();
            Button[] player2But = buttons.Where(but => int.Parse(but.Tag.ToString()) == 2).ToArray();

            bool isMoves1 = false;
            bool isMoves2 = false;

            foreach (Button but in player1But)
            {
                if (form.GetAvailableMoves(but, btns).Length > 0) { isMoves1 = true; break; }
            }

            foreach (Button but in player2But)
            {
                if (form.GetAvailableMoves(but, btns).Length > 0) { isMoves2 = true; break; }
            }

            if ((player1But.Length < 3) || (player2But.Length < 3) || (!isMoves1) || (!isMoves2)) { return true; }
            return false;
        }

        public int CountMills(Button[] gameState, int player)
        {
            int millsCount = 0;

            // Iterate through each mill combination
            foreach (Point[] mill in form.mills)
            {
                int countPlayerPieces = 0;

                foreach (Point point in mill)
                {
                    // Find button at the current point
                    Button button = gameState.FirstOrDefault(b => b.Location == point);

                    if (button != null && button.Tag != null && int.Parse(button.Tag.ToString()) == player)
                    {
                        countPlayerPieces++;
                    }
                }

                // Check if this is a complete mill
                if (countPlayerPieces == 3)
                {
                    millsCount++;
                }
            }

            return millsCount;
        }

        public int CountAlmostMills(Button[] gameState, int player)
        {
            int almostMills = 0;
            foreach (Point[] mill in form.mills)
            {
                int countPlayerPieces = 0;
                int countEmptySpaces = 0;

                foreach (Point point in mill)
                {
                    // Find button at the current point
                    Button button = gameState.FirstOrDefault(b => b.Location == point);

                    if (button != null)
                    {
                        if (button.Tag != null && int.Parse(button.Tag.ToString()) == player)
                        {
                            countPlayerPieces++;
                        }
                        else if (button.Tag == null)
                        {
                            countEmptySpaces++;
                        }
                    }
                }

                // Check if this is an "almost mill"
                if (countPlayerPieces == 2 && countEmptySpaces == 1)
                {
                    almostMills++;
                }
            }

            return almostMills;
        }
    }
}