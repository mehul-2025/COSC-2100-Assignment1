/*
 * COSC2100 - Assignment 1: Tic Tac Toe
 * Student: Mehul yadav
 * Date: 2025-Oct-05
 * Description: A two-player Tic Tac Toe game with score 
 */

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TicTacToe
{
    public partial class MainWindow : Window
    {
        bool isPlayer1Turn = true;   // true = X, false = O
        int score1 = 0;
        int score2 = 0;
        int moveCount = 0;

        public MainWindow()
        {
            InitializeComponent();
            UpdateTurnDisplay();
            UpdateScoreDisplay();
        }

        // whenever a grid button is clicked
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;

            // Ignore clicks on already marked buttons
            if (btn.Content != null && btn.Content.ToString() != "") return;

            // Mark button with current player's symbol
            btn.Content = isPlayer1Turn ? "X" : "O";
            btn.Foreground = isPlayer1Turn ? Brushes.Blue : Brushes.Red;

            moveCount++;

            // Check for winner
            if (CheckWinner())
            {
                string winner = isPlayer1Turn ? txtPlayer1.Text : txtPlayer2.Text;
                MessageBox.Show($"{winner} wins!", "Game Over");

                if (isPlayer1Turn) score1++;
                else score2++;

                UpdateScoreDisplay();
                ResetBoard();
                return;
            }

            // Check for draw
            if (moveCount == 9)
            {
                MessageBox.Show("It's a draw!", "Game Over");
                ResetBoard();
                return;
            }

            // Switch turns
            isPlayer1Turn = !isPlayer1Turn;
            UpdateTurnDisplay();
        }

        // Check all win possibilities
        private bool CheckWinner()
        {
            return Check(btn00, btn01, btn02) || Check(btn10, btn11, btn12) || Check(btn20, btn21, btn22) ||
                   Check(btn00, btn10, btn20) || Check(btn01, btn11, btn21) || Check(btn02, btn12, btn22) ||
                   Check(btn00, btn11, btn22) || Check(btn02, btn11, btn20);
        }

        // Helper: checks if 3 buttons have the same mark
        private bool Check(Button a, Button b, Button c)
        {
            string s1 = a.Content?.ToString();
            string s2 = b.Content?.ToString();
            string s3 = c.Content?.ToString();

            if (!string.IsNullOrEmpty(s1) && s1 == s2 && s2 == s3)
            {
                a.Background = b.Background = c.Background = Brushes.Gold;
                return true;
            }
            return false;
        }

        // Update which player's turn it is
        private void UpdateTurnDisplay()
        {
            if (isPlayer1Turn)
            {
                txtCurrentPlayer.Text = $"{txtPlayer1.Text} (X)";
                txtCurrentPlayer.Foreground = Brushes.Blue;
            }
            else
            {
                txtCurrentPlayer.Text = $"{txtPlayer2.Text} (O)";
                txtCurrentPlayer.Foreground = Brushes.Red;
            }
        }

        // Update score display
        private void UpdateScoreDisplay()
        {
            txtScore1.Text = $"{txtPlayer1.Text}: {score1}";
            txtScore2.Text = $"{txtPlayer2.Text}: {score2}";
        }

        // Reset the 3×3 board only
        private void ResetBoard()
        {
            Button[] buttons = { btn00, btn01, btn02, btn10, btn11, btn12, btn20, btn21, btn22 };

            foreach (Button b in buttons)
            {
                b.Content = "";
                b.Background = Brushes.White;
            }

            moveCount = 0;
            isPlayer1Turn = true;
            UpdateTurnDisplay();
        }

        // Reset Game (no score reset)
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            ResetBoard();
        }

        // Reset both scores and board
        private void ResetScoreButton_Click(object sender, RoutedEventArgs e)
        {
            score1 = 0;
            score2 = 0;
            UpdateScoreDisplay();
            ResetBoard();
        }

        // Exit program
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Exit game?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                Application.Current.Shutdown();
        }
    }
}
