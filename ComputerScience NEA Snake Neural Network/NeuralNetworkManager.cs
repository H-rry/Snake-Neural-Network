using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms.Design;

namespace ComputerScience_NEA_Snake_Neural_Network
{
    public class NeuralNetworkManager 
    {
        //attributes
        protected int generationSize = 1000;//population size
        protected NeuralNetwork[] Generation = new NeuralNetwork[1000];     
        public int generationNumber;

        public NeuralNetworkManager() 
        {
            for (int i = 0; i < generationSize; i++)
            {
                Generation[i] = new NeuralNetwork();
                Generation[i].InitLayers();
            }
            generationNumber = 1;
        }



        public void Learning()
        {
            for (int i = 0; i < generationSize; i++)
            {
                this.Generation[i].playGame();
            }
            this.Generation = NewGeneration(Generation);

        }
        
        private NeuralNetwork[] NewGeneration(NeuralNetwork[] G)
        {
            NeuralNetwork[] Output = new NeuralNetwork[1000];
            for (int i = 0; i < generationSize; i++)
            {
                Output[i] = new NeuralNetwork();

            }


            NeuralNetwork[] prevGeneration = G;
            int[] Top = GetTopNNIndex(prevGeneration);

            Random rnd = new Random();
            int parent = 0;
            NeuralNetwork n = GetBestNN();
            
            
                Output[0] = n;
            

            for (int i = 1; i < generationSize; i++)
            {
                int placeHolder = rnd.Next(1, 101);
                if (placeHolder <= 25)
                {
                    parent = 0;
                    Output[i].InitLayers(prevGeneration[Top[parent]]);
                }
                else if(placeHolder>25 && placeHolder <= 45)
                {
                    parent = 1;
                    Output[i].InitLayers(prevGeneration[Top[parent]]);
                }
                else if (placeHolder > 45 && placeHolder <= 60)
                {
                    parent = 2;
                    Output[i].InitLayers(prevGeneration[Top[parent]]);
                }
                else if (placeHolder > 60 && placeHolder <= 95)
                {
                    parent = rnd.Next(3,5);
                    Output[i].InitLayers(prevGeneration[Top[parent]]);
                }
                else if (placeHolder > 95)
                {
                    Output[i].InitLayers();

                }

                
            }            
            generationNumber++;
            return Output;
        }
        private int[] GetTopNNIndex(NeuralNetwork[] G)
        {
            int[] output = new int[generationSize/10];
            double[,] fitness = new double[2, generationSize];
            for (int i = 0; i < generationSize; i++)
            {
                fitness[0,i] = G[i].fitness;
                fitness[1, i] = i;
            }
            //bubble sort
            for (int j = 0; j < generationSize; j++)
            {
                for (int i = 0; i < generationSize-1; i++)
                {
                    if (fitness[0, i] < fitness[0, i+1])
                    {
                        (fitness[0, i], fitness[0, i + 1]) = (fitness[0, i + 1],  fitness[0, i]);
                        (fitness[1, i], fitness[1, i + 1]) = (fitness[1, i+1], fitness[1, i]);
                    }
                }
            }
            for (int i = 0;i< generationSize/10; i++)
            {
                output[i] = (int)fitness[1, i];
            }
            return output;
        }

        public int GetHighestScore()// returns the score of the fittest neural network
        {
            NeuralNetwork[] prevGeneration = Generation;
            int[] Top = GetTopNNIndex(prevGeneration);
            Generation[Top[0]].nnGame.getScore();

            return Generation[Top[0]].nnGame.getScore();
        }
        public NeuralNetwork GetBestNN()// returns the score of the fittest neural network
        {
            NeuralNetwork[] prevGeneration = Generation;
            int[] Top = GetTopNNIndex(prevGeneration);


            return Generation[Top[0]];
        }

    }
}
