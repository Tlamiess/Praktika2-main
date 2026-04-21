namespace Praktika
{
    partial class Metod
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
            this.PolDel = new System.Windows.Forms.Button();
            this.Hord = new System.Windows.Forms.Button();
            this.Nyton = new System.Windows.Forms.Button();
            this.Iteraction = new System.Windows.Forms.Button();
            this.Onas = new System.Windows.Forms.Button();
            this.Back = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // PolDel
            // 
            this.PolDel.BackColor = System.Drawing.Color.Silver;
            this.PolDel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PolDel.Location = new System.Drawing.Point(11, 15);
            this.PolDel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.PolDel.Name = "PolDel";
            this.PolDel.Size = new System.Drawing.Size(348, 49);
            this.PolDel.TabIndex = 0;
            this.PolDel.Text = "Метод половинного деления";
            this.PolDel.UseVisualStyleBackColor = false;
            this.PolDel.Click += new System.EventHandler(this.PolDel_Click);
            // 
            // Hord
            // 
            this.Hord.BackColor = System.Drawing.Color.Silver;
            this.Hord.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Hord.Location = new System.Drawing.Point(11, 71);
            this.Hord.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Hord.Name = "Hord";
            this.Hord.Size = new System.Drawing.Size(348, 49);
            this.Hord.TabIndex = 1;
            this.Hord.Text = "Метод хорд";
            this.Hord.UseVisualStyleBackColor = false;
            this.Hord.Click += new System.EventHandler(this.Hord_Click);
            // 
            // Nyton
            // 
            this.Nyton.BackColor = System.Drawing.Color.Silver;
            this.Nyton.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Nyton.Location = new System.Drawing.Point(11, 128);
            this.Nyton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Nyton.Name = "Nyton";
            this.Nyton.Size = new System.Drawing.Size(348, 49);
            this.Nyton.TabIndex = 2;
            this.Nyton.Text = "Метод Ньютона";
            this.Nyton.UseVisualStyleBackColor = false;
            this.Nyton.Click += new System.EventHandler(this.Nyton_Click);
            // 
            // Iteraction
            // 
            this.Iteraction.BackColor = System.Drawing.Color.Silver;
            this.Iteraction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Iteraction.Location = new System.Drawing.Point(11, 185);
            this.Iteraction.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Iteraction.Name = "Iteraction";
            this.Iteraction.Size = new System.Drawing.Size(348, 49);
            this.Iteraction.TabIndex = 3;
            this.Iteraction.Text = "Метод итераций";
            this.Iteraction.UseVisualStyleBackColor = false;
            this.Iteraction.Click += new System.EventHandler(this.Iteraction_Click);
            // 
            // Onas
            // 
            this.Onas.BackColor = System.Drawing.Color.Silver;
            this.Onas.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Onas.Location = new System.Drawing.Point(11, 242);
            this.Onas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Onas.Name = "Onas";
            this.Onas.Size = new System.Drawing.Size(117, 36);
            this.Onas.TabIndex = 4;
            this.Onas.Text = "О нас";
            this.Onas.UseVisualStyleBackColor = false;
            this.Onas.Click += new System.EventHandler(this.Onas_Click);
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.Silver;
            this.Back.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Back.Location = new System.Drawing.Point(241, 242);
            this.Back.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(117, 36);
            this.Back.TabIndex = 5;
            this.Back.Text = "Назад";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // Metod
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(375, 293);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.Onas);
            this.Controls.Add(this.Iteraction);
            this.Controls.Add(this.Nyton);
            this.Controls.Add(this.Hord);
            this.Controls.Add(this.PolDel);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Metod";
            this.Text = "Методы решения";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button PolDel;
        private System.Windows.Forms.Button Hord;
        private System.Windows.Forms.Button Nyton;
        private System.Windows.Forms.Button Iteraction;
        private System.Windows.Forms.Button Onas;
        private System.Windows.Forms.Button Back;
    }
}