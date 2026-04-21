namespace Praktika
{
    partial class OMne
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
            this.Back1 = new System.Windows.Forms.Button();
            this.Info = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Back1
            // 
            this.Back1.BackColor = System.Drawing.Color.Silver;
            this.Back1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Back1.Location = new System.Drawing.Point(363, 166);
            this.Back1.Name = "Back1";
            this.Back1.Size = new System.Drawing.Size(106, 35);
            this.Back1.TabIndex = 0;
            this.Back1.Text = "Назад";
            this.Back1.UseVisualStyleBackColor = false;
            this.Back1.Click += new System.EventHandler(this.Back1_Click);
            // 
            // Info
            // 
            this.Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Info.Location = new System.Drawing.Point(12, 9);
            this.Info.Name = "Info";
            this.Info.Size = new System.Drawing.Size(457, 154);
            this.Info.TabIndex = 1;
            this.Info.Text = "Авторы:\r\nСтуденты 2-го курса \"ФПТ\", группы \"ИСПП24 1/9\":\r\nМиняйло М. В.\r\nКовальчу" +
    "к К. А.\r\nАсмолова М. С.\r\nБереза В. П.";
            // 
            // OMne
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(481, 213);
            this.Controls.Add(this.Info);
            this.Controls.Add(this.Back1);
            this.Name = "OMne";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Back1;
        private System.Windows.Forms.Label Info;
    }
}