namespace progetto_gioco
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_1 = new System.Windows.Forms.Button();
            this.lbl_1 = new System.Windows.Forms.Label();
            this.pct_4 = new System.Windows.Forms.PictureBox();
            this.pct_3 = new System.Windows.Forms.PictureBox();
            this.pct_2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pct_4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_2)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_1
            // 
            this.btn_1.BackColor = System.Drawing.Color.Black;
            this.btn_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_1.Location = new System.Drawing.Point(12, 177);
            this.btn_1.Name = "btn_1";
            this.btn_1.Size = new System.Drawing.Size(138, 23);
            this.btn_1.TabIndex = 2;
            this.btn_1.Text = "Lancia il dado ";
            this.btn_1.UseVisualStyleBackColor = false;
            this.btn_1.Click += new System.EventHandler(this.btn_1_Click);
            // 
            // lbl_1
            // 
            this.lbl_1.AutoSize = true;
            this.lbl_1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lbl_1.Font = new System.Drawing.Font("MV Boli", 21.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lbl_1.Location = new System.Drawing.Point(5, 9);
            this.lbl_1.Name = "lbl_1";
            this.lbl_1.Size = new System.Drawing.Size(308, 39);
            this.lbl_1.TabIndex = 4;
            this.lbl_1.Text = "SCALE E SERPENTI";
            // 
            // pct_4
            // 
            this.pct_4.Image = global::progetto_gioco.Properties.Resources.Gemini_Generated_Image_9fc3a39d03bbc939;
            this.pct_4.Location = new System.Drawing.Point(75, 278);
            this.pct_4.Name = "pct_4";
            this.pct_4.Size = new System.Drawing.Size(75, 50);
            this.pct_4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_4.TabIndex = 6;
            this.pct_4.TabStop = false;
            // 
            // pct_3
            // 
            this.pct_3.Image = global::progetto_gioco.Properties.Resources.gioco_da_tavolo_scale_e_serpenti_in_legno_bj788_bigjigs1;
            this.pct_3.Location = new System.Drawing.Point(311, -7);
            this.pct_3.Name = "pct_3";
            this.pct_3.Size = new System.Drawing.Size(507, 478);
            this.pct_3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_3.TabIndex = 5;
            this.pct_3.TabStop = false;
            // 
            // pct_2
            // 
            this.pct_2.Image = global::progetto_gioco.Properties.Resources.dice4;
            this.pct_2.Location = new System.Drawing.Point(40, 68);
            this.pct_2.Name = "pct_2";
            this.pct_2.Size = new System.Drawing.Size(110, 103);
            this.pct_2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_2.TabIndex = 3;
            this.pct_2.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pct_4);
            this.Controls.Add(this.pct_3);
            this.Controls.Add(this.lbl_1);
            this.Controls.Add(this.pct_2);
            this.Controls.Add(this.btn_1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pct_4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_1;
        private System.Windows.Forms.PictureBox pct_2;
        private System.Windows.Forms.Label lbl_1;
        private System.Windows.Forms.PictureBox pct_3;
        private System.Windows.Forms.PictureBox pct_4;
    }
}

