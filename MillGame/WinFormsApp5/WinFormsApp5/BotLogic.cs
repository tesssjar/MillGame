using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp5
{
    
    public class BotLogic
    {
        private Form1 form;
        private Random random = new Random();

        bool found = false;

        public BotLogic(Form1 form)
        {
            this.form = form;
        }

        public void MakeBotPlace()
        {
            Button[] buttons = form.Controls.OfType<Button>().Where(but => but.Tag == null).ToArray();
            Button[] botButtons = form.Controls.OfType<Button>().Where(but => but.Tag != null).Where(but => int.Parse(but.Tag.ToString()) == form.currentPlayer).ToArray();
            Button[] playerButtons = form.Controls.OfType<Button>().Where(but => but.Tag != null).Where(but => int.Parse(but.Tag.ToString()) == ((form.currentPlayer == 1) ? 2 : 1)).ToArray();
            Button playerAlm = form.gameLogic.FindAlmostMill(playerButtons, buttons);
            Button place = form.gameLogic.FindAlmostMill(botButtons, buttons);
            if (place != null)
            {
                place = form.gameLogic.FindAlmostMill(botButtons, buttons);
                place.Tag = form.currentPlayer;
                place.Image = ((form.currentPlayer == 1) ? form.white : form.black);
            } else if (playerAlm != null) {
                playerAlm = form.gameLogic.FindAlmostMill(playerButtons, buttons);
                place = playerAlm;
                playerAlm.Tag = form.currentPlayer;
                playerAlm.Image = ((form.currentPlayer == 1) ? form.white : form.black);
            } else {
                int rndm = random.Next(0, buttons.Length);
                place = buttons[rndm];
                buttons[rndm].Tag = form.currentPlayer;
                buttons[rndm].Image = ((form.currentPlayer == 1) ? form.white : form.black) ;
            }
            form.gameLogic.CheckMill(form.currentPlayer, place);

            if (form.gameLogic.isMill)
            {
                Button[] opps = form.Controls.OfType<Button>().Where(but => but.Tag != null).Where(but => int.Parse(but.Tag.ToString()) == ((form.currentPlayer == 1) ? 2 : 1)).ToArray();
                Button[] free = form.Controls.OfType<Button>().Where(but => but.Tag == null).ToArray();
                Button alm = form.gameLogic.FindAlmostMillToDelete(opps, free);
                if (alm == null) { RemoveOpponentPiece(opps[0], 2); } else { RemoveOpponentPiece(alm, 2); }
                form.gameLogic.isMill = false;
            }
            form.stage++;
            form.gameLogic.SwitchPlayer();
            
        }

        public void MakeBotMove(bool MinAlf)
        {
            if (MinAlf)
            {
                Button[] buttons = form.Controls.OfType<Button>().ToArray();
                Move move = form.minimaxAlgorithm.GetBestMoveMinimax(form.currentPlayer, buttons);
                Button from = form.Controls.OfType<Button>().Where(but => but.Location == move.from.Location).First();
                Button to = form.Controls.OfType<Button>().Where(but => but.Location == move.to.Location).First();
                form.gameLogic.ApplyMove(to, from, form.currentPlayer);
                form.gameLogic.CheckMill(form.currentPlayer, to);
                if (form.gameLogic.isMill)
                {
                    Button[] opps = form.Controls.OfType<Button>().Where(but => but.Tag != null).Where(but => int.Parse(but.Tag.ToString()) == ((form.currentPlayer == 1) ? 2 : 1)).ToArray();
                    Button[] free = form.Controls.OfType<Button>().Where(but => but.Tag == null).ToArray();
                    Button alm = form.gameLogic.FindAlmostMillToDelete(opps, free);
                    if (alm == null) { RemoveOpponentPiece(opps[0], form.currentPlayer); } else { RemoveOpponentPiece(alm, form.currentPlayer); }
                    form.gameLogic.isMill = false;
                }
                form.gameLogic.SwitchPlayer();
            }
            else {
                Button[] buttons = form.Controls.OfType<Button>().ToArray();
                Move move = form.alphaBetaAlgorithm.GetBestMoveAlphaBeta(form.currentPlayer, buttons);
                Button from = form.Controls.OfType<Button>().Where(but => but.Location == move.from.Location).First();
                Button to = form.Controls.OfType<Button>().Where(but => but.Location == move.to.Location).First();
                form.gameLogic.ApplyMove(to, from, form.currentPlayer);
                form.gameLogic.CheckMill(form.currentPlayer, to);
                if (form.gameLogic.isMill)
                {
                    Button[] opps = form.Controls.OfType<Button>().Where(but => but.Tag != null).Where(but => int.Parse(but.Tag.ToString()) == ((form.currentPlayer == 1) ? 2 : 1)).ToArray();
                    Button[] free = form.Controls.OfType<Button>().Where(but => but.Tag == null).ToArray();
                    Button alm = form.gameLogic.FindAlmostMillToDelete(opps, free);
                    if (alm == null) { RemoveOpponentPiece(opps[0], form.currentPlayer); } else { RemoveOpponentPiece(alm, form.currentPlayer); }
                    form.gameLogic.isMill = false;
                }
                form.gameLogic.SwitchPlayer();
                
            }
        }

        private void RemoveOpponentPiece(Button pressedButton, int player)
        {
            if (pressedButton.Tag != null)
            {
                int opponentPlayer = (player == 1) ? 2 : 1;

                if (int.Parse(pressedButton.Tag.ToString()) == opponentPlayer)
                {
                    pressedButton.Tag = null;
                    pressedButton.Image = null;
                    form.gameLogic.isMill = false;

                }
            }
        }
    }
}
