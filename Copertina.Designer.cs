namespace progetto_gioco
{
    partial class Copertina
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
            this.btn_4 = new System.Windows.Forms.Button();
            this.pct_2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pct_2)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_4
            // 
            this.btn_4.BackColor = System.Drawing.Color.ForestGreen;
            this.btn_4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_4.Location = new System.Drawing.Point(645, 354);
            this.btn_4.Name = "btn_4";
            this.btn_4.Size = new System.Drawing.Size(152, 95);
            this.btn_4.TabIndex = 0;
            this.btn_4.Text = "PLAY";
            this.btn_4.UseVisualStyleBackColor = false;
            this.btn_4.Click += new System.EventHandler(this.button1_Click);
            // 
            // pct_2
            // 
            this.pct_2.Image = global::progetto_gioco.Properties.Resources.images;
            this.pct_2.Location = new System.Drawing.Point(3, 0);
            this.pct_2.Name = "pct_2";
            this.pct_2.Size = new System.Drawing.Size(803, 449);
            this.pct_2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_2.TabIndex = 1;
            this.pct_2.TabStop = false;
            // 
            // Copertina
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_4);
            this.Controls.Add(this.pct_2);
            this.Name = "Copertina";
            this.Text = "Copertina";
            ((System.ComponentModel.ISupportInitialize)(this.pct_2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_4;
        private System.Windows.Forms.PictureBox pct_2;
    }
}