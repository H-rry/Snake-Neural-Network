using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics;
using MathNet.Numerics.Random;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;
using MathNet.Numerics.Data.Text;
using System.Security.Cryptography;
using System.Data;
using System.Xml.Linq;

namespace ComputerScience_NEA_Snake_Neural_Network
{
    public class NeuralNetwork
    {

        Random rnd = new Random();
        System.Random rng = SystemRandomSource.Default;
        
        //builder
        MatrixBuilder<double> M = Matrix<double>.Build;
        VectorBuilder<double> V = Vector<double>.Build;

        // Activation layers
        Matrix<double> W1;
        Vector<double> B1;

        Matrix<double> W2;
        Vector<double> A2;
        Vector<double> B2;

        Matrix<double> W3;
        Vector<double> A3;
        Vector<double> B3;

        Vector<double> A4;

        public double fitness;

        // the NN game
        public SnakeGame nnGame;

        public NeuralNetwork()
        {
            
            
        }

        public void InitLayers()
        {
            nnGame = new SnakeGame();// initialise snake game

            W1 = M.Random(8, 24);// assigning random weights and biases
            B1 = V.Random(8);

            W2 = M.Random(8, 8);
            B2 = V.Random(8);

            W3 = M.Random(4, 8);
            B3 = V.Random(4);

            Vector<double> A2 = Vector<double>.Build.Dense(8, 0);// initialising activation arrays
            Vector<double> A3 = Vector<double>.Build.Dense(8, 0);
            Vector<double> A4 = Vector<double>.Build.Dense(4, 0);
        }
        public void InitLayers(NeuralNetwork n)
        {
            for(int i = 0; i<8; i++)// mutating 2D matrix with two for loops
            {
                for (int j = 0; j < 24; j++)
                {
                    W1[i, j] = n.W1[i, j]* rng.NextDouble() + 0.5;// NextDouble gets a double between 0-1 yet adding 0.5 puts it betweeen 0.5-1.5 so im not multiplying by 0
                    if (j < 8)
                    {
                        W2[i, j] = n.W2[i, j] * rng.NextDouble() + 0.5;
                        if (i < 4)
                        {
                            W3[i, j] = n.W3[i, j] * rng.NextDouble() + 0.5;
                        }
                    }
                    
                    
                }
            }

            for (int i = 0; i < 8; i++)// mutating the biases, only need one for loop as they are one-dimensional
            {
                B1[i] = n.B1[i] * rng.NextDouble() + 0.5;
                B2[i] = n.B2[i] * rng.NextDouble() + 0.5;
                if (i < 4)
                {
                    B3[i] = n.B3[i] * rng.NextDouble() + 0.5;

                }
                
            }

            //n.W1.Map(x => x * (rnd.Next(950, 1050) / 1000), this.W1, Zeros.AllowSkip);
            //n.W2.Map(x => x * (rnd.Next(950, 1050) / 1000), this.W2, Zeros.AllowSkip);
            //n.W3.Map(x => x * (rnd.Next(950, 1050) / 1000), this.W3, Zeros.AllowSkip);
            //n.B1.Map(x => x * (rnd.Next(950, 1050) / 1000), this.B1, Zeros.AllowSkip);
            //n.B2.Map(x => x * (rnd.Next(950, 1050) / 1000), this.B2, Zeros.AllowSkip);
            //n.B3.Map(x => x * (rnd.Next(950, 1050) / 1000), this.B3, Zeros.AllowSkip);
        }
        public void playGame()
        {
            while (nnGame.getGameOver() == false)
            {
                nnGame.moveSnake(getInput());// runs the snake game with the input of the neural network until the snake loses.
            }
            fitness = nnGame.fitness();
        }

        public void playGame(bool Iterative)
        {
            if (nnGame.getGameOver() == false)
            {
                nnGame.moveSnake(getInput());
            }
            fitness = nnGame.fitness();


        }
        private int getInput()
        {
            WeightedSum();// gets the final output value.
            double placeHolder = 0;
            placeHolder = A4[0];// we need a placeholder value that stores the current node it thinks it is the highest
            int input = 0;
            for (int i = 0; i < 4; i++)// this works by iterating through every node and comparing the one it thinks is the highest(placeholder) with each of the other nodes
            {
                if (i<3 && placeHolder < A4[i + 1])// if it finds another one is higher it swaps them
                {
                    placeHolder = A4[i + 1];
                    input = i+1;// then it sets the input to the location of the node because they correspond with the directions the snake can move
                }
            }
            return input;
        }
        private void WeightedSum()
        {

            this.A2 = ((W1 * V.DenseOfArray(nnGame.vision())) + B1).PointwiseTanh();// output of first layer
            this.A3 = ((W2 * A2) + B2).PointwiseTanh();// output of second layer
            this.A4 = ((W3 * A3) + B3).PointwiseTanh();// final output
        }

        public void StoreNN()
        {
            //DelimitedWriter.Write("C:\\Users\\Harry\\source\\repos\\ComputerScience NEA Snake Neural Network\\NN\\" + "W1" + ".csv", W1, ",");
            //DelimitedWriter.Write("C:\\Users\\Harry\\source\\repos\\ComputerScience NEA Snake Neural Network\\NN\\" + "W2" + ".csv", W2, ",");
            //DelimitedWriter.Write("C:\\Users\\Harry\\source\\repos\\ComputerScience NEA Snake Neural Network\\NN\\" + "W3" + ".csv", W3, ",");

            //Matrix<double> Temp1 = M.Dense(8, 1, (i, j) => B1[i]);
            //Matrix<double> Temp2 = M.Dense(8, 1, (i, j) => B2[i]);
            //Matrix<double> Temp3 = M.Dense(4, 1, (i, j) => B3[i]);


            //DelimitedWriter.Write("C:\\Users\\Harry\\source\\repos\\ComputerScience NEA Snake Neural Network\\NN\\" + "B1" + ".csv", Temp1, ",");// solution is to make a matrix and temp write the vector to the new matrix and use previously mentioned matrix in the writer. Next step is to test and then we need to write a function in program to run these puppies
            //DelimitedWriter.Write("C:\\Users\\Harry\\source\\repos\\ComputerScience NEA Snake Neural Network\\NN\\" + "B2" + ".csv", Temp2, ",");
            //DelimitedWriter.Write("C:\\Users\\Harry\\source\\repos\\ComputerScience NEA Snake Neural Network\\NN\\" + "B3" + ".csv", Temp3, ",");


        }
    }



}
