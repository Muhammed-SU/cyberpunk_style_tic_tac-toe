using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TicTacToe.Properties;

namespace TicTacToe
{
    public partial class Form1 : Form
    {
       
        stGameStatus GameStatus;
        enPlayer PlayerTurn= enPlayer.Player1;
        enum enPlayer
        {
            Player1,
            Player2
        }

        enum enWinner
        {
            Player1,
            Player2,    
            Draw,
            GameInProgress
        }

        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;
        }

        private void RestPictureBox(PictureBox pb)
        {
            pb.Image = Resources.question_mark;
            pb.Tag = "?";
            pb.BackColor = Color.Transparent;

        }

        public bool CheckValues(PictureBox pb1, PictureBox pb2, PictureBox pb3)
        {
            if(pb1.Tag.ToString() != "?" && pb1.Tag.ToString() == pb2.Tag.ToString() && pb1.Tag.ToString() == pb3.Tag.ToString())
            {
                pb1.BackColor = Color.GreenYellow;
                pb2.BackColor = Color.GreenYellow;
                pb3.BackColor = Color.GreenYellow;
                

                if (pb1.Tag.ToString() == "X")
                {
                    GameStatus.Winner = enWinner.Player1;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
            }

            GameStatus.GameOver = false;
            return false;
        }

        public void CheckWinner()
        {
            if(CheckValues(pB1, pB2, pB3))
                return;
            if (CheckValues(pB4, pB5, pB6))
                return;
            if (CheckValues(pB7, pB8, pB9))
                return;
            if (CheckValues(pB1, pB4, pB7))
                return;
            if (CheckValues(pB2, pB5, pB8))
                return;
            if (CheckValues(pB3, pB6, pB9))
                return;
            if (CheckValues(pB1, pB5, pB9))
                return;
            if (CheckValues(pB3, pB5, pB7))
                return;

        }

        public void ChangeImage(PictureBox pBox)
        {
            if(pBox.Tag.ToString() == "?")
            {
                switch(PlayerTurn)
                {
                    case enPlayer.Player1:
                        pBox.Image = Resources.letter_x;
                        PlayerTurn = enPlayer.Player2;
                        lblTurn.Text="Player 2";
                        GameStatus.PlayCount++;
                        pBox.Tag = "X";
                        CheckWinner();
                        break;

                        case enPlayer.Player2:  
                        pBox.Image = Resources.letter_o;
                        PlayerTurn = enPlayer.Player1;
                        lblTurn.Text="Player 1";
                        GameStatus.PlayCount++;
                        pBox.Tag = "O";
                        CheckWinner();
                        break;
                }
            }
            else
            {
                               MessageBox.Show("Wrong Choice", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }

            if(GameStatus.PlayCount==9 )
            {
                GameStatus.GameOver = true;
                GameStatus.Winner = enWinner.Draw;
                EndGame();
            }
        }

        void EndGame()
        {
            lblTurn.Text="Game Over";
            switch(GameStatus.Winner)
            {
                case enWinner.Player1:
                   
                    lblWinner.Text="Player 1";
                    break;

                case enWinner.Player2:
                    
                    lblWinner.Text="Player 2";
                    break;

                default:
                    lblWinner.Text="Draw";
                    break;
            }
        }

        private void RestartGame()
        {
            RestPictureBox(pB1);
            RestPictureBox(pB2);
            RestPictureBox(pB3);
            RestPictureBox(pB4);
            RestPictureBox(pB5);
            RestPictureBox(pB6);
            RestPictureBox(pB7);
            RestPictureBox(pB8);
            RestPictureBox(pB9);
            GameStatus.GameOver = false;
            GameStatus.PlayCount = 0;
            GameStatus.Winner = enWinner.GameInProgress;
            PlayerTurn = enPlayer.Player1;
            lblTurn.Text="Player 1";
            lblWinner.Text="In Progress";
        }



        public Form1()
        {
            InitializeComponent();
        }

        
        public void PictureBox_Click(object sender, EventArgs e)
        {
            ChangeImage((PictureBox)sender);
        }


        private void Form1_Paint_1(object sender, PaintEventArgs e)
        {

            Color White = Color.FromArgb(255, 255, 255);
            Pen WhitePen = new Pen(White);
            WhitePen.Width = 5;

            WhitePen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            WhitePen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(WhitePen, 446, 148, 446, 478);
            e.Graphics.DrawLine(WhitePen, 565, 148, 565, 478);
            e.Graphics.DrawLine(WhitePen, 328, 254, 682, 254);
            e.Graphics.DrawLine(WhitePen, 328, 366, 682, 366);
        }

        

        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            RestartGame();
        }
    }
}
