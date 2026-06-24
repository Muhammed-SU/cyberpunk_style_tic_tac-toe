namespace TicTacToe
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnRestartGame = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTurn = new System.Windows.Forms.Label();
            this.lblWinner = new System.Windows.Forms.Label();
            this.pB2 = new System.Windows.Forms.PictureBox();
            this.pB1 = new System.Windows.Forms.PictureBox();
            this.pB3 = new System.Windows.Forms.PictureBox();
            this.pB4 = new System.Windows.Forms.PictureBox();
            this.pB5 = new System.Windows.Forms.PictureBox();
            this.pB6 = new System.Windows.Forms.PictureBox();
            this.pB7 = new System.Windows.Forms.PictureBox();
            this.pB8 = new System.Windows.Forms.PictureBox();
            this.pB9 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pB2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB9)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("ROG Fonts", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Cyan;
            this.label1.Location = new System.Drawing.Point(541, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(460, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tic-Tac-Toe Game";
            // 
            // btnRestartGame
            // 
            this.btnRestartGame.BackColor = System.Drawing.Color.Transparent;
            this.btnRestartGame.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestartGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestartGame.Font = new System.Drawing.Font("ROG Fonts", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestartGame.ForeColor = System.Drawing.Color.Yellow;
            this.btnRestartGame.Location = new System.Drawing.Point(62, 506);
            this.btnRestartGame.Name = "btnRestartGame";
            this.btnRestartGame.Size = new System.Drawing.Size(238, 55);
            this.btnRestartGame.TabIndex = 1;
            this.btnRestartGame.Text = "Restart Game";
            this.btnRestartGame.UseVisualStyleBackColor = false;
            this.btnRestartGame.Click += new System.EventHandler(this.btnRestartGame_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("ROG Fonts", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label2.Location = new System.Drawing.Point(757, 114);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "Turn";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("ROG Fonts", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label3.Location = new System.Drawing.Point(748, 212);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 29);
            this.label3.TabIndex = 3;
            this.label3.Text = "Winner";
            // 
            // lblTurn
            // 
            this.lblTurn.AutoSize = true;
            this.lblTurn.BackColor = System.Drawing.Color.Transparent;
            this.lblTurn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTurn.Font = new System.Drawing.Font("ROG Fonts", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTurn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblTurn.Location = new System.Drawing.Point(737, 162);
            this.lblTurn.Name = "lblTurn";
            this.lblTurn.Size = new System.Drawing.Size(154, 29);
            this.lblTurn.TabIndex = 4;
            this.lblTurn.Text = "Player 1";
            // 
            // lblWinner
            // 
            this.lblWinner.AutoSize = true;
            this.lblWinner.BackColor = System.Drawing.Color.Transparent;
            this.lblWinner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblWinner.Font = new System.Drawing.Font("ROG Fonts", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWinner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblWinner.Location = new System.Drawing.Point(737, 251);
            this.lblWinner.Name = "lblWinner";
            this.lblWinner.Size = new System.Drawing.Size(218, 29);
            this.lblWinner.TabIndex = 5;
            this.lblWinner.Text = "In Progress";
            // 
            // pB2
            // 
            this.pB2.BackColor = System.Drawing.Color.Transparent;
            this.pB2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pB2.Image = global::TicTacToe.Properties.Resources.question_mark;
            this.pB2.Location = new System.Drawing.Point(460, 140);
            this.pB2.Name = "pB2";
            this.pB2.Size = new System.Drawing.Size(95, 90);
            this.pB2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pB2.TabIndex = 6;
            this.pB2.TabStop = false;
            this.pB2.Tag = "?";
            this.pB2.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pB1
            // 
            this.pB1.BackColor = System.Drawing.Color.Transparent;
            this.pB1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pB1.Image = global::TicTacToe.Properties.Resources.question_mark;
            this.pB1.Location = new System.Drawing.Point(340, 140);
            this.pB1.Name = "pB1";
            this.pB1.Size = new System.Drawing.Size(95, 90);
            this.pB1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pB1.TabIndex = 7;
            this.pB1.TabStop = false;
            this.pB1.Tag = "?";
            this.pB1.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pB3
            // 
            this.pB3.BackColor = System.Drawing.Color.Transparent;
            this.pB3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pB3.Image = global::TicTacToe.Properties.Resources.question_mark;
            this.pB3.Location = new System.Drawing.Point(577, 140);
            this.pB3.Name = "pB3";
            this.pB3.Size = new System.Drawing.Size(95, 90);
            this.pB3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pB3.TabIndex = 8;
            this.pB3.TabStop = false;
            this.pB3.Tag = "?";
            this.pB3.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pB4
            // 
            this.pB4.BackColor = System.Drawing.Color.Transparent;
            this.pB4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pB4.Image = global::TicTacToe.Properties.Resources.question_mark;
            this.pB4.Location = new System.Drawing.Point(340, 264);
            this.pB4.Name = "pB4";
            this.pB4.Size = new System.Drawing.Size(95, 90);
            this.pB4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pB4.TabIndex = 9;
            this.pB4.TabStop = false;
            this.pB4.Tag = "?";
            this.pB4.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pB5
            // 
            this.pB5.BackColor = System.Drawing.Color.Transparent;
            this.pB5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pB5.Image = global::TicTacToe.Properties.Resources.question_mark;
            this.pB5.Location = new System.Drawing.Point(460, 264);
            this.pB5.Name = "pB5";
            this.pB5.Size = new System.Drawing.Size(95, 90);
            this.pB5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pB5.TabIndex = 10;
            this.pB5.TabStop = false;
            this.pB5.Tag = "?";
            this.pB5.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pB6
            // 
            this.pB6.BackColor = System.Drawing.Color.Transparent;
            this.pB6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pB6.Image = global::TicTacToe.Properties.Resources.question_mark;
            this.pB6.Location = new System.Drawing.Point(577, 264);
            this.pB6.Name = "pB6";
            this.pB6.Size = new System.Drawing.Size(95, 90);
            this.pB6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pB6.TabIndex = 11;
            this.pB6.TabStop = false;
            this.pB6.Tag = "?";
            this.pB6.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pB7
            // 
            this.pB7.BackColor = System.Drawing.Color.Transparent;
            this.pB7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pB7.Image = global::TicTacToe.Properties.Resources.question_mark;
            this.pB7.Location = new System.Drawing.Point(340, 378);
            this.pB7.Name = "pB7";
            this.pB7.Size = new System.Drawing.Size(95, 90);
            this.pB7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pB7.TabIndex = 12;
            this.pB7.TabStop = false;
            this.pB7.Tag = "?";
            this.pB7.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pB8
            // 
            this.pB8.BackColor = System.Drawing.Color.Transparent;
            this.pB8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pB8.Image = global::TicTacToe.Properties.Resources.question_mark;
            this.pB8.Location = new System.Drawing.Point(460, 378);
            this.pB8.Name = "pB8";
            this.pB8.Size = new System.Drawing.Size(95, 90);
            this.pB8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pB8.TabIndex = 13;
            this.pB8.TabStop = false;
            this.pB8.Tag = "?";
            this.pB8.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pB9
            // 
            this.pB9.BackColor = System.Drawing.Color.Transparent;
            this.pB9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pB9.Image = global::TicTacToe.Properties.Resources.question_mark;
            this.pB9.Location = new System.Drawing.Point(577, 378);
            this.pB9.Name = "pB9";
            this.pB9.Size = new System.Drawing.Size(95, 90);
            this.pB9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pB9.TabIndex = 14;
            this.pB9.TabStop = false;
            this.pB9.Tag = "?";
            this.pB9.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::TicTacToe.Properties.Resources._623d2824af832020684950e6a1151ae6;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1013, 670);
            this.Controls.Add(this.pB9);
            this.Controls.Add(this.pB8);
            this.Controls.Add(this.pB7);
            this.Controls.Add(this.pB6);
            this.Controls.Add(this.pB5);
            this.Controls.Add(this.pB4);
            this.Controls.Add(this.pB3);
            this.Controls.Add(this.pB1);
            this.Controls.Add(this.pB2);
            this.Controls.Add(this.lblWinner);
            this.Controls.Add(this.lblTurn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnRestartGame);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Tic-Tac-Toe Game";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint_1);
            ((System.ComponentModel.ISupportInitialize)(this.pB2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pB9)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRestartGame;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTurn;
        private System.Windows.Forms.Label lblWinner;
        private System.Windows.Forms.PictureBox pB2;
        private System.Windows.Forms.PictureBox pB1;
        private System.Windows.Forms.PictureBox pB3;
        private System.Windows.Forms.PictureBox pB4;
        private System.Windows.Forms.PictureBox pB5;
        private System.Windows.Forms.PictureBox pB6;
        private System.Windows.Forms.PictureBox pB7;
        private System.Windows.Forms.PictureBox pB8;
        private System.Windows.Forms.PictureBox pB9;
    }
}

