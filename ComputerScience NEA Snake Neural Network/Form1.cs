using System.Diagnostics;

namespace ComputerScience_NEA_Snake_Neural_Network
{
    public partial class Form1 : Form
    {
        //Variables
        Graphics g;
        protected int direction = 1;// initial direction is west
        protected int existingDirection = 1;
        private SnakeGame Game = new SnakeGame();//makes a new snake game
        public Rectangle recta = new Rectangle();// this acts as a way to store the shape and location the canvas draws as a "square" in the grid
        public Pen pen = new Pen(Brushes.Gray);

        public NeuralNetworkManager OverLord = new NeuralNetworkManager();
        
        public Form1()
        {
            InitializeComponent();
            resetScreen();

            // creating the ability to draw to "canvas" - my picture box and setting the square size
            g = canvas.CreateGraphics();

            // a timer that runs a function every x ms
            gameTimer.Interval = 150;
            gameTimer.Tick += new EventHandler(updateScreen);// creates a function that runs every frame

            NeuralNetwork bobby = new NeuralNetwork();
            



        }

        public void updateScreen(object sender, EventArgs e) // this function updates every frame
        {
            if (Game.getGameOver() == true)// if the game is over it stops updating the game
            {
                gameTimer.Stop();
            }
            Game.moveSnake(direction);// moves snake in the direction of the input
            drawGameBoard(Game.getGameState());// draws the game board
            ScoreLabel.Text = "Score : " + Game.getScore().ToString();// this displays your score on a label           
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)// gets the user input whenever a key is pressed
        {

            if (e.KeyCode == Keys.Right)// it cant go west if it is already moving east
            {
                direction = 1;// these directions link to the directions used in the moveSnake() function in the SnakeGame class
            }
            else if (e.KeyCode == Keys.Left)
            {
                direction = 3;
            }
            else if (e.KeyCode == Keys.Up)
            {
                direction = 0;
            }
            else if (e.KeyCode == Keys.Down)
            {
                direction = 2;
            }
            if (e.KeyCode == Keys.Space)
            {
                gameTimerNN.Stop();

            }
            if (e.KeyCode == Keys.C)
            {

                gameTimerNN.Start();
            }


        }
        public void drawGameBoard(int[,] gameBoard)
        {
            recta.X = 0;
            recta.Y = 0;
            recta.Width = 25;
            recta.Height = 25;
            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 17; j++)
                {
                    recta.X = j * 25;// getting the position of the board relative to the canvas as the board to canvas ratio is 1 square:25 pixles we multiple by 25
                    recta.Y = i * 25;

                    if (gameBoard[j, i] == 0)// 0 represents empty space
                    {
                        g.FillRectangle(Brushes.DarkGray, recta);


                    }
                    else if (gameBoard[j, i] == 1)// 1 represents snake
                    {
                        g.FillRectangle(Brushes.LimeGreen, recta);

                    }
                    else if (gameBoard[j, i] == 2)// 2 represents apple
                    {
                        g.FillRectangle(Brushes.Red, recta);
                    }


                }
            }

            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 17; j++)
                {
                    g.DrawLine(pen, (i + 1) * 25, 0 * 25, (i + 1) * 25, 15 * 25);
                    g.DrawLine(pen, 0 * 25, (j) * 25, 17 * 25, (j) * 25);
                }
            }
            g.DrawLine(pen, (16) * 25, 0 * 25, (16) * 25, 15 * 25);


        }

        public void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            resetScreen();
            gameTimer.Tick += new EventHandler(updateScreen);
            Game = new SnakeGame();
            direction = 1;// initial direction is west
            gameTimer.Start();// starts the game timer
        }
        public void updateScreenNN(object sender, EventArgs e) // this function updates every frame
        {
             
            Lgeneration.Show();
            LFitness.Show();

            OverLord.Learning();



                Lgeneration.Text = "Generation:" + OverLord.generationNumber.ToString();
            
            

                

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        public void trainNeuralNetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gameTimerNN.Interval = 1;
            gameTimerNN.Tick += new EventHandler(updateScreenNN);
            gameTimerNN.Start();


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void resetScreen()
        {
            Lgeneration.Hide();

        }

        public void button2_Click(object sender, EventArgs e)
        {

            gameTimerNN.Stop();
            NeuralNetwork Hamster = OverLord.GetBestNN();
            Hamster.nnGame = new SnakeGame();
            while (Hamster.nnGame.getGameOver() == false)
            {
                Hamster.playGame(true);

                drawGameBoard(Hamster.nnGame.getGameState());
            }
            gameTimerNN.Start();
        }
    }
}
