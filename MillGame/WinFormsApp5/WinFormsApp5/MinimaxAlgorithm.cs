using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp5;

namespace WinFormsApp5
{

    public class MinimaxAlgorithm
    {
        private Form1 form;
        public int MinMaxbestScore;
        const int cellSize = 50;
        public Button BestMoveMinMax;
        public Button BestFromMinMax;

        public MinimaxAlgorithm(Form1 form)
        {
            this.form = form;
        }

        public Move GetBestMoveMinimax(int player, Button[] board)
        {
            int depth = 2;
            int bestValue = int.MinValue;
            Move bestMove = null;
            List<Move> possibleMoves = form.gameLogic.GetAllPossibleMoves(player, board);

            foreach (var move in possibleMoves)
            {
                Button[] newBoard = form.MakeArrCopy(board);
                Button to = newBoard.First(_ => _.Location == move.to.Location);
                Button from = newBoard.First(_ => _.Location == move.from.Location);

                form.gameLogic.ApplyMove(to, from, player);
                form.gameLogic.CheckMill(player, to, newBoard);

                if (form.gameLogic.isMill)
                {
                    Button[] opps = newBoard.Where(but => but.Tag != null).Where(but => int.Parse(but.Tag.ToString()) == ((player == 1) ? 2 : 1)).ToArray();
                    if (opps.Length > 0) { form.RemoveOpponentPiece(opps[0], player); }
                    if (player == 2) { form.found = true; }
                    form.gameLogic.isMill = false;
                }
                if (form.gameLogic.CheckGameOver(newBoard, player)) { 
                    return move; 
                }
                int moveValue = Minimax(depth - 1, player==1? 2:1, newBoard, false);

                if (moveValue > bestValue)
                {
                    bestValue = moveValue;
                    bestMove = move;
                }
            }


            return bestMove;
        }

        public int Minimax(int depth, int player, Button[] btns, bool maximizingPlayer)
        {
            if (depth == 0 || form.gameLogic.CheckGameOver(btns))
            {
                return form.gameLogic.Evaluate(btns, player);
            }

            List<Move> possibleMoves = form.gameLogic.GetAllPossibleMoves(player, btns);

            if (maximizingPlayer)
            {
                int maxEval = int.MinValue;
                foreach (var move in possibleMoves)
                {
                    Button[] newBoard = form.MakeArrCopy(btns);
                    Button to = newBoard.First(_ => _.Location == move.to.Location);
                    Button from = newBoard.First(_ => _.Location == move.from.Location);

                    form.gameLogic.ApplyMove(to, from, player);
                    form.gameLogic.CheckMill(player, to, newBoard);

                    if (form.gameLogic.isMill)
                    {
                        Button[] opps = newBoard.Where(but => but.Tag != null).Where(but => int.Parse(but.Tag.ToString()) == ((player == 1) ? 2 : 1)).ToArray();
                        if (opps.Length > 0) { form.RemoveOpponentPiece(opps[0], player); }
                        if (player == 2) { form.found = true; }
                        form.gameLogic.isMill = false;
                    }
                    int eval = Minimax(depth - 1, player==1? 2:1, newBoard, false);
                    maxEval = Math.Max(maxEval, eval);
                }
                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;
                foreach (var move in possibleMoves)
                {
                    Button[] newBoard = form.MakeArrCopy(btns);
                    Button to = newBoard.First(_ => _.Location == move.to.Location);
                    Button from = newBoard.First(_ => _.Location == move.from.Location);

                    form.gameLogic.ApplyMove(to, from, player);
                    form.gameLogic.CheckMill(player, to, newBoard);

                    if (form.gameLogic.isMill)
                    {
                        Button[] opps = newBoard.Where(but => but.Tag != null).Where(but => int.Parse(but.Tag.ToString()) == ((player == 1) ? 2 : 1)).ToArray();
                        if (opps.Length > 0) { form.RemoveOpponentPiece(opps[0], player); }
                        if (player == 2) { form.found = true; }
                        form.gameLogic.isMill = false;
                    }
                    int eval = Minimax(depth - 1, player == 1 ? 2 : 1, newBoard, true);
                    minEval = Math.Min(minEval, eval);
                }
                return minEval;
            }
        }

    }
}
