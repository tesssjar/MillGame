using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp5
{
    public class AlphaBetaAlgorithm
    {
        public Button BestMove =new Button();
        public Button BestFrom = new Button();
        private int maxEval = int.MinValue;
        private int minEval = int.MaxValue;
        private Form1 form;
        public AlphaBetaAlgorithm(Form1 form)
        {
            this.form = form;
        }
        public Move GetBestMoveAlphaBeta(int player, Button[] board)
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
                if (form.gameLogic.CheckGameOver(newBoard, player)) { return move; }
                int moveValue = AlphaBeta(newBoard, depth - 1, int.MinValue, int.MaxValue, false, player == 1 ? 2 : 1);

                if (moveValue > bestValue)
                {
                    bestValue = moveValue;
                    bestMove = move;
                }
            }


            return bestMove;
        }

        private int AlphaBeta(Button[] board, int depth, int alpha, int beta, bool maximizingPlayer, int player)
        {
            if (depth == 0 || form.gameLogic.CheckGameOver(board))
            {
                return form.gameLogic.Evaluate(board, player);
            }

            List<Move> possibleMoves = form.gameLogic.GetAllPossibleMoves(player, board);

            if (maximizingPlayer)
            {
                int maxEval = int.MinValue;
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
                    int eval = AlphaBeta(newBoard, depth - 1, alpha, beta, false, player == 1 ? 2:1) ;
                    maxEval = Math.Max(maxEval, eval);
                    alpha = Math.Max(alpha, eval);
                    if (beta <= alpha)
                    {
                        break;
                    }
                }
                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;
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
                    int eval = AlphaBeta(newBoard, depth - 1, alpha, beta, true, player == 1 ? 2 : 1);
                    minEval = Math.Min(minEval, eval);
                    beta = Math.Min(beta, eval);
                    if (beta <= alpha)
                    {
                        break;
                    }
                }
                return minEval;
            }
        }

    }
}
