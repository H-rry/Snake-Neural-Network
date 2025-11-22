namespace ComputerScience_NEA_Snake_Neural_Network
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            canvas = new PictureBox();
            gameTimer = new System.Windows.Forms.Timer(components);
            ScoreLabel = new Label();
            menuStrip1 = new MenuStrip();
            newGameToolStripMenuItem = new ToolStripMenuItem();
            trainNeuralNetToolStripMenuItem = new ToolStripMenuItem();
            Lgeneration = new Label();
            LFitness = new Label();
            gameTimerNN = new System.Windows.Forms.Timer(components);
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)canvas).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // canvas
            // 
            canvas.BackColor = Color.White;
            canvas.BackgroundImageLayout = ImageLayout.None;
            canvas.Location = new Point(595, 33);
            canvas.Name = "canvas";
            canvas.Size = new Size(425, 375);
            canvas.TabIndex = 0;
            canvas.TabStop = false;
            // 
            // ScoreLabel
            // 
            ScoreLabel.AutoSize = true;
            ScoreLabel.BackColor = Color.Gray;
            ScoreLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            ScoreLabel.Location = new Point(595, 15);
            ScoreLabel.Name = "ScoreLabel";
            ScoreLabel.Size = new Size(53, 15);
            ScoreLabel.TabIndex = 2;
            ScoreLabel.Text = "Score : 0";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { newGameToolStripMenuItem, trainNeuralNetToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1032, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // newGameToolStripMenuItem
            // 
            newGameToolStripMenuItem.Name = "newGameToolStripMenuItem";
            newGameToolStripMenuItem.Size = new Size(72, 20);
            newGameToolStripMenuItem.Text = "PlayGame";
            newGameToolStripMenuItem.Click += newGameToolStripMenuItem_Click;
            // 
            // trainNeuralNetToolStripMenuItem
            // 
            trainNeuralNetToolStripMenuItem.Name = "trainNeuralNetToolStripMenuItem";
            trainNeuralNetToolStripMenuItem.Size = new Size(101, 20);
            trainNeuralNetToolStripMenuItem.Text = "Train NeuralNet";
            trainNeuralNetToolStripMenuItem.Click += trainNeuralNetToolStripMenuItem_Click;
            // 
            // Lgeneration
            // 
            Lgeneration.AutoSize = true;
            Lgeneration.Location = new Point(12, 33);
            Lgeneration.Name = "Lgeneration";
            Lgeneration.Size = new Size(68, 15);
            Lgeneration.TabIndex = 4;
            Lgeneration.Text = "Generation:";
            Lgeneration.Click += label1_Click;
            // 
            // LFitness
            // 
            LFitness.AutoSize = true;
            LFitness.Location = new Point(12, 68);
            LFitness.Name = "LFitness";
            LFitness.Size = new Size(144, 15);
            LFitness.TabIndex = 5;
            LFitness.Text = "Highest Generation Score:";
            // 
            // button2
            // 
            button2.Location = new Point(317, 290);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 7;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1032, 556);
            Controls.Add(button2);
            Controls.Add(LFitness);
            Controls.Add(Lgeneration);
            Controls.Add(ScoreLabel);
            Controls.Add(canvas);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)canvas).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Timer gameTimer;
        private PictureBox canvas;
        private Label ScoreLabel;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem newGameToolStripMenuItem;
        private ToolStripMenuItem trainNeuralNetToolStripMenuItem;
        private Label Lgeneration;
        private Label LFitness;
        private System.Windows.Forms.Timer gameTimerNN;
        private Button button2;
    }
}