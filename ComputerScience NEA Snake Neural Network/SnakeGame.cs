using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Text;
using System.Linq;
using System.Net.Security;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


namespace ComputerScience_NEA_Snake_Neural_Network
{
    public class SnakeGame
    {

        // setting up all of the variables I will need for the game
        // get/set functions are useful for ease of access
        // they are protected because I want to avoid any problems with crossing over of variables because I will be running multiple games at once
        protected int[,] gameBoard = new int[17, 15];
        protected int score;
        protected int length;
        protected int headX;
        protected int headY;
        protected int appleX;
        protected int appleY;
        protected bool gameOver;
        protected int moveNum;
        protected int stamina;
        protected int existingDirection;

        protected Queue<int> SnakePosX = new Queue<int>();
        protected Queue<int> SnakePosY = new Queue<int>();

        //counter/ unrelated variables
        

        // constructor
        public SnakeGame()
        {

            // all  of these values are the same values used in the google snake variant
            this.score = 0;
            this.length = 4;
            this.headX = 4;
            this.headY = 7;
            this.appleX = 12;
            this.appleY = 7;
            this.gameOver = false;
            this.existingDirection = 1;
            this.moveNum = 1;

            // setting the gameboard to the defult board
            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 17; j++)
                {

                    this.gameBoard[j, i] = 0;// 0 represents empty space

                }
            }
            // starting apple
            this.gameBoard[12, 7] = 2;
            // snake
            this.gameBoard[4, 7] = 1;// head
            this.gameBoard[3, 7] = 1;// body
            this.gameBoard[2, 7] = 1;// body
            this.gameBoard[1, 7] = 1;// tail

            SnakePosX.Enqueue(1); SnakePosY.Enqueue(7);// storing the snake values in the snakepos queues
            SnakePosX.Enqueue(2); SnakePosY.Enqueue(7);
            SnakePosX.Enqueue(3); SnakePosY.Enqueue(7);
            SnakePosX.Enqueue(4); SnakePosY.Enqueue(7);
        }
        public void moveSnake(int direction)// The snake will be able to move in four cardinal directions: North 0, West 1, South 2, East 3
        {
            if (this.gameOver == false)
            {
                if (direction == (existingDirection + 2) % 4)
                {
                    direction = existingDirection;
                }
                if (direction == 0)// north
                {
                    if (this.headY == 0)
                    {
                        this.gameOver = true;
                    }
                    else if (this.gameBoard[this.headX, this.headY - 1] == 2) // head moves but tail doesnt because an apple is eaten
                    {
                        this.headY--;
                        this.SnakePosX.Enqueue(this.headX); this.SnakePosY.Enqueue(this.headY);
                        this.gameBoard[this.headX, this.headY] = 1;
                        spawnApple();
                        this.score++;
                    }
                    else if (this.gameBoard[this.headX, this.headY - 1] == 0 ^ ((this.headY - 1 == SnakePosY.Peek() )&& (this.headX == SnakePosX.Peek())))// head and tail move
                    {
                        this.headY--;
                        this.SnakePosX.Enqueue(this.headX); this.SnakePosY.Enqueue(this.headY);
                        this.gameBoard[SnakePosX.Dequeue(), this.SnakePosY.Dequeue()] = 0; // setting the previous tail value to 0
                        this.gameBoard[this.headX, this.headY] = 1;
                    }
                    else
                    {
                        this.gameOver = true;
                    }
                }
                else if (direction == 1)// east
                {
                    if (this.headX == 16)
                    {
                        this.gameOver = true;
                    }
                    else if (this.gameBoard[this.headX + 1, this.headY] == null)
                    {
                        this.gameOver = true;
                    }
                    else if (this.gameBoard[this.headX + 1, this.headY] == 2)
                    {
                        this.headX++;
                        this.SnakePosX.Enqueue(this.headX); this.SnakePosY.Enqueue(this.headY);
                        this.gameBoard[this.headX, this.headY] = 1;
                        spawnApple();
                        this.score++;

                    }
                    else if (this.gameBoard[this.headX + 1, this.headY] == 0 ^ ((this.headY == SnakePosY.Peek()) && (this.headX + 1 == SnakePosX.Peek())))
                    {
                        this.headX++;
                        this.SnakePosX.Enqueue(this.headX); this.SnakePosY.Enqueue(this.headY);
                        this.gameBoard[this.SnakePosX.Dequeue(), this.SnakePosY.Dequeue()] = 0;
                        this.gameBoard[this.headX, this.headY] = 1;
                    }
                    else
                    {
                        this.gameOver = true;
                    }
                }
                else if (direction == 2)// south
                {
                    if (this.headY == 14)
                    {
                        this.gameOver = true;
                    }
                    else if (this.gameBoard[this.headX, this.headY + 1] == 2)
                    {
                        this.headY++;
                        this.SnakePosX.Enqueue(this.headX); this.SnakePosY.Enqueue(this.headY);
                        this.gameBoard[this.headX, this.headY] = 1;
                        spawnApple();
                        this.score++;
                    }
                    else if (this.gameBoard[this.headX, this.headY + 1] == 0 ^ ((this.headY + 1 == SnakePosY.Peek()) && (this.headX == SnakePosX.Peek())))
                    {
                        this.headY++;
                        this.SnakePosX.Enqueue(this.headX); this.SnakePosY.Enqueue(this.headY);
                        this.gameBoard[this.SnakePosX.Dequeue(), this.SnakePosY.Dequeue()] = 0;
                        this.gameBoard[this.headX, this.headY] = 1;
                    }
                    else
                    {
                        this.gameOver = true;
                    }
                }
                else if (direction == 3)// west
                {
                    if (this.headX == 0)
                    {
                        this.gameOver = true;
                    }
                    else if (this.gameBoard[this.headX - 1, this.headY] == 2)
                    {
                        this.headX--;
                        this.SnakePosX.Enqueue(this.headX); this.SnakePosY.Enqueue(this.headY);
                        this.gameBoard[this.headX, this.headY] = 1;
                        spawnApple();
                        this.score++;
                    }
                    else if (this.gameBoard[this.headX - 1, this.headY] == 0 ^ ((this.headY == SnakePosY.Peek()) && (this.headX - 1 == SnakePosX.Peek())))
                    {
                        this.headX--;
                        this.SnakePosX.Enqueue(this.headX); this.SnakePosY.Enqueue(this.headY);
                        this.gameBoard[this.SnakePosX.Dequeue(), this.SnakePosY.Dequeue()] = 0;
                        this.gameBoard[this.headX, this.headY] = 1;
                    }
                    else
                    {
                        this.gameOver = true;
                    }
                }
                this.existingDirection = direction;
            }
            if (this.gameOver == false)
            {
                this.moveNum++;
                this.stamina++;
                if (stamina == 300)
                {
                    this.gameOver = true;
                }
            }
        }
        public int getScore() { return this.score; }
        public int[,] getGameState() { return this.gameBoard; }
        public bool getGameOver() { return this.gameOver; }
        public int getAppleX() { return this.appleX; }
        public int getAppleY() { return this.appleY; }
        public int getHeadX() { return this.headX; }
        public int getHeadY() { return this.headY; }
        public int getTailX() { int T = 0; SnakePosX.TryPeek(out T); return T; }
        public int getTailY() { int T = 0; SnakePosY.TryPeek(out T); return T; }
        private void spawnApple()
        {
            Random rnd = new Random();
            int i = 0;
            int j = 0;
            bool NotSpawned = true;
            while (NotSpawned) // while the apple isn't spawned try again
            {
                i = rnd.Next(0, 15);
                j = rnd.Next(0, 17);
                if (this.gameBoard[j, i] == 0)
                {
                    this.gameBoard[j, i] = 2;
                    appleX = j;
                    appleY = i;
                    NotSpawned = false;
                }
            }
            stamina = 0; 
        }
        public double fitness()// fitness function of snake
        {
         

            return moveNum;
        }
        
        public double[] vision()// returns what the snake can see 
        {
            // i will order it; NorthWallDistance,NorthAppleDistance,NorthBodyDistance ... NorthWestBodyDistance
            double[] visionArray = new double[24];
            foreach( int k in visionArray) {
                visionArray[k] = -1;
            }
            int i=1;// these values represent the distance from the snake head
            int j = 1;//^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
            int placeHolder=0;// I will use this value to store what is in the location gameboard[j,i] when searching the snake body to know if it found or not



            //North

            // wall distance
            visionArray[0] = headY;
            //apple distance
            if (headX == appleX && headY > appleY)// if they are in line AND the head is below the apple
            {
                visionArray[1] = headY - appleY-1;
            }
            else
            {
                visionArray[1] = -1;

            }
            i = 1;
            while (placeHolder !=1 )
            {
                if (i <= headY)
                {
                    placeHolder = this.gameBoard[headX, headY - i];
                }
                else 
                {
                    visionArray[2] = -1;
                    break;
                }
                if(placeHolder == 1)
                {
                    visionArray[2] = i-1;
                }

                i++;
            }

            //East

            // wall distance
            visionArray[6] = 16 - headX; // the error here was that 17 wasnt zero based and HeadX is
            //apple distance
            if (headY == appleY && headX < appleX)// if they are in line AND the head is to the left of the apple
            {
                visionArray[7] = appleX - headX-1;
            }
            else
            {
                visionArray[7] = -1;

            }
            i = 1;
            placeHolder = 0;
            while (placeHolder != 1)
            {
                if (i <= 16-headX)
                {
                    placeHolder = this.gameBoard[headX+i, headY];
                }
                else
                {
                    visionArray[8] = -1;
                    break;
                }
                if (placeHolder == 1)
                {
                    visionArray[8] = i-1;
                }

                i++;
            }

            //South

            // wall distance
            visionArray[12] = 14 - headY;
            //apple distance
            if (headX == appleX && headY < appleY)// if they are in line AND the head is to the left of the apple
            {
                visionArray[13] = appleY - headY - 1;
            }
            else
            {
                visionArray[13] = -1;

            }
            i = 1;
            placeHolder = 0;
            while (placeHolder != 1)
            {
                if (i <= 14 - headY)
                {
                    placeHolder = this.gameBoard[headX, headY+i];
                }
                else
                {
                    visionArray[14] = -1;
                    break;
                }
                if (placeHolder == 1)
                {
                    visionArray[14] = i-1;
                }

                i++;
            }

            //west

            // wall distance
            visionArray[18] = headX;
            //apple distance
            if (headY == appleY && headX < appleX)// if they are in line AND the head is to the left of the apple
            {
                visionArray[19] = appleY - headY-2;
            }
            else
            {
                visionArray[19] = -1;

            }
            i = 1;
            placeHolder = 0;
            while (placeHolder != 1)
            {
                if (i <= headX)
                {
                    placeHolder = this.gameBoard[headX-i, headY];
                }
                else
                {
                    visionArray[20] = -1;
                    break;
                }
                if (placeHolder == 1)
                {
                    visionArray[20] = i-1;
                }

                i++;
            }
            bool Done = false;

            // this next bit of code will be used to determine what is there in the diagonal directions
            // I will be doing all of the distances as part of a single while loop

            //North East
            i = headX;
            j = headY;
            while (!Done)
            {
                i++;
                j--;

                if (i == 17 | j == -1)// outside the bounds of the grid so if the head starts in the corner it doesn't break
                {
                    visionArray[3] = (i - headX) + (headY-j)-2;// the distance in X + the distance in Y
                    Done = true; // we check if the wall has been checked because the wall will always come last
                }

                if (i == appleX && j == appleY && Done == false)
                {
                    visionArray[4] = (appleX - headX) + (headY - appleY);// the signs on these things will be different for each on so we dont have negative values

                }
              
                if (Done == false && visionArray[5] == -1 && gameBoard[i, j] == 1)
                {
                    visionArray[5] = (i - headX) + (headY - j);//^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
                }
                if (visionArray[4] == 0 )
                {
                    visionArray[4] = -1;
                }
                if (visionArray[5] == 0 )
                {
                    visionArray[5] = -1;
                }

            }
            //south East
            Done = false;
            i = headX;
            j = headY;
            while (!Done)
            {
                i++;
                j++;

                if (i == 17 | j == 15)
                {
                    visionArray[9] = (i - headX) + (j-headY)-2;// the distance in X + the distance in Y
                    Done = true; // we check if the wall has been checked because the wall will always come last
                }
                if (i == appleX && j == appleY)
                {
                    visionArray[10] = (appleX - headX) + (-headY + appleY);
                }
                if (Done == false && visionArray[8] == -1 && gameBoard[i, j] == 1)
                {
                    visionArray[11] = (i - headX) + (-headY + j);
                }
                if (visionArray[10] == 0)
                {
                    visionArray[10] = -1;
                }
                if (visionArray[11] == 0)
                {
                    visionArray[11] = -1;
                }


            }
            //south West
            Done = false;
            i = headX;
            j = headY;
            while (!Done)
            {
                i--;
                j++;

                if (i == -1 | j == 15)
                {
                    visionArray[15] = ( headX-i) + (j - headY)-2;// the distance in X + the distance in Y
                    Done = true; // we check if the wall has been checked because the wall will always come last
                }
                if (i == appleX && j == appleY)
                {
                    visionArray[16] = (-appleX + headX) + (-headY + appleY);
                }
                if (Done == false && visionArray[17] == -1 && gameBoard[i, j] == 1)
                {

                        visionArray[17] = (-i + headX) + (-headY + j);
                }
                if (visionArray[16] == 0)
                {
                    visionArray[16] = -1;
                }
                if (visionArray[17] == 0)
                {
                    visionArray[17] = -1;
                }


            }
            //north West
            Done = false;
            i = headX;
            j = headY;
            while (!Done)
            {
                i--;
                j--;

                if (i == -1 | j == -1)
                {
                    visionArray[21] = (-i + headX) + (-j +headY)-2;// the distance in X + the distance in Y
                    Done = true; // we check if the wall has been checked because the wall will always come last
                }
                if (i == appleX && j == appleY)
                {
                    visionArray[22] = (-appleX + headX) + (headY - appleY);
                }
                if (Done == false && visionArray[23] == -1 && gameBoard[i, j] == 1)
                {
                    visionArray[23] = (-i + headX) + (headY - j);
                }
                if (visionArray[22] == 0)
                {
                    visionArray[22] = -1;
                }
                if (visionArray[23] == 0)
                {
                    visionArray[23] = -1;
                }


            }
            return visionArray;
        }
        
    }
}
