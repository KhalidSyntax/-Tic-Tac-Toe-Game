using Game_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Game_Project
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        stGameStatus GameStatus;
        enPlayer PlayerTurn = enPlayer.Player1;

        enum enPlayer
        {
            Player1,
            Player2
        };

        enum enWinner
        {
            Player1,
            Player2,
            Draw,
            GameInProgress
        };

        struct stGameStatus
        {
            public enWinner Winner;
            public short PlayCount;
            public bool GameOver;
        }

        public bool CheckValues(Button btn1, Button btn2, Button btn3)
        {
            if(btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                btn1.BackColor = Color.GreenYellow;
                btn2.BackColor = Color.GreenYellow;
                btn3.BackColor = Color.GreenYellow;

                if (btn1.Tag.ToString() == "X")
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

        public void EndGame()
        {
            lblTurn.Text = "Game Over";

            switch(GameStatus.Winner)
            {
                case enWinner.Player1:
                    lblWinner.Text = "Player-1";
                    break;

                case enWinner.Player2:
                    lblWinner.Text = "Player-2";
                    break;

                default:
                    lblWinner.Text = "Draw";
                    break;
            }

            MessageBox.Show("Game Over", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        public void CheckWinner()
        {
            // Check Rows
            if (CheckValues(btn1, btn2, btn3))
                return;
            if (CheckValues(btn4, btn5, btn6))
                return;
            if (CheckValues(btn7, btn8, btn9))
                return;

            // Check Cols
            if (CheckValues(btn1, btn4, btn7))
                return;
            if (CheckValues(btn2, btn5, btn8))
                return;
            if (CheckValues(btn3, btn6, btn9))
                return;

            // Check Diagonals
            if (CheckValues(btn1, btn5, btn9))
                return;
            if (CheckValues(btn3, btn5, btn7))
                return;
        }

        public void ChangeImage(Button btn)
        {
            if (btn.Tag.ToString() == "?" && GameStatus.GameOver == false) 
            {
                switch(PlayerTurn)
                {
                    case enPlayer.Player1:
                        btn.Image = Resources.X;
                        PlayerTurn = enPlayer.Player2;
                        lblPlayerTurn.Text = "Player-2";
                        GameStatus.PlayCount++;
                        btn.Tag = "X";
                        CheckWinner();
                        break;

                    case enPlayer.Player2:
                        btn.Image = Resources.O;
                        PlayerTurn = enPlayer.Player1;
                        lblPlayerTurn.Text = "Player-1";
                        GameStatus.PlayCount++;
                        btn.Tag = "O";
                        CheckWinner();
                        break;
                }
            }
            else
            {
                MessageBox.Show("Wrong Choice", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (GameStatus.PlayCount == 9 && GameStatus.GameOver == false)
            {
                GameStatus.GameOver = true;
                GameStatus.Winner = enWinner.Draw;
                EndGame();
            }
        }

        private void Mouse_Move(object sender, MouseEventArgs e)
        {
            this.Text = $"X: {e.X}, Y: {e.Y}";
        }

        // Make one Event instead of 9 events
        private void btn_Click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);
        }

        public void ResetButton(Button btn)
        {
            btn.Image = Resources.question_mark_96;
            btn.Tag = "?";
            btn.BackColor = Color.Transparent;
        }

        public void RestartGame()
        {
            for (short i = 1; i <= 9; i++)
            {
                ResetButton((Button)this.Controls["btn" + i]);
            }

            lblPlayerTurn.Text = "Player-1";
            lblWinner.Text = "In Progress";
            PlayerTurn = enPlayer.Player1;

            GameStatus.PlayCount = 0;
            GameStatus.GameOver = false;
            GameStatus.Winner = enWinner.GameInProgress;
        }

        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void Game_Paint(object sender, PaintEventArgs e)
        {
            using (Pen whitePen = new Pen(Color.White, 5))
            {
                e.Graphics.DrawRectangle(whitePen, 300, 100, 300, 300);

                e.Graphics.DrawLine(whitePen, 300, 200, 600, 200);
                e.Graphics.DrawLine(whitePen, 300, 300, 600, 300);

                e.Graphics.DrawLine(whitePen, 400, 100, 400, 400);
                e.Graphics.DrawLine(whitePen, 500, 100, 500, 400);
            }
        }
    }
}
