namespace progetto_conti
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
            this.lbl_1 = new System.Windows.Forms.Label();
            this.lst_Nome = new System.Windows.Forms.ListBox();
            this.lst_Numero = new System.Windows.Forms.ListBox();
            this.lst_Saldo = new System.Windows.Forms.ListBox();
            this.btn_1 = new System.Windows.Forms.Button();
            this.btn_2 = new System.Windows.Forms.Button();
            this.btn_3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_1
            // 
            this.lbl_1.AutoSize = true;
            this.lbl_1.Font = new System.Drawing.Font("Modern No. 20", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_1.ForeColor = System.Drawing.Color.Navy;
            this.lbl_1.Location = new System.Drawing.Point(282, 9);
            this.lbl_1.Name = "lbl_1";
            this.lbl_1.Size = new System.Drawing.Size(248, 29);
            this.lbl_1.TabIndex = 0;
            this.lbl_1.Text = "CONTI CORRENTI";
            // 
            // lst_Nome
            // 
            this.lst_Nome.FormattingEnabled = true;
            this.lst_Nome.Location = new System.Drawing.Point(98, 146);
            this.lst_Nome.Name = "lst_Nome";
            this.lst_Nome.Size = new System.Drawing.Size(120, 95);
            this.lst_Nome.TabIndex = 1;
            // 
            // lst_Numero
            // 
            this.lst_Numero.FormattingEnabled = true;
            this.lst_Numero.Location = new System.Drawing.Point(318, 146);
            this.lst_Numero.Name = "lst_Numero";
            this.lst_Numero.Size = new System.Drawing.Size(120, 95);
            this.lst_Numero.TabIndex = 2;
            // 
            // lst_Saldo
            // 
            this.lst_Saldo.FormattingEnabled = true;
            this.lst_Saldo.Location = new System.Drawing.Point(530, 146);
            this.lst_Saldo.Name = "lst_Saldo";
            this.lst_Saldo.Size = new System.Drawing.Size(120, 95);
            this.lst_Saldo.TabIndex = 3;
            // 
            // btn_1
            // 
            this.btn_1.Location = new System.Drawing.Point(98, 96);
            this.btn_1.Name = "btn_1";
            this.btn_1.Size = new System.Drawing.Size(120, 23);
            this.btn_1.TabIndex = 7;
            this.btn_1.Text = "PREMI NOME";
            this.btn_1.UseVisualStyleBackColor = true;
            this.btn_1.Click += new System.EventHandler(this.btn_1_Click);
            // 
            // btn_2
            // 
            this.btn_2.Location = new System.Drawing.Point(318, 99);
            this.btn_2.Name = "btn_2";
            this.btn_2.Size = new System.Drawing.Size(120, 20);
            this.btn_2.TabIndex = 8;
            this.btn_2.Text = "PREMI NUMERO";
            this.btn_2.UseVisualStyleBackColor = true;
            this.btn_2.Click += new System.EventHandler(this.btn_2_Click);
            // 
            // btn_3
            // 
            this.btn_3.Location = new System.Drawing.Point(530, 99);
            this.btn_3.Name = "btn_3";
            this.btn_3.Size = new System.Drawing.Size(120, 23);
            this.btn_3.TabIndex = 9;
            this.btn_3.Text = "PREMI SALDO";
            this.btn_3.UseVisualStyleBackColor = true;
            this.btn_3.Click += new System.EventHandler(this.btn_3_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_3);
            this.Controls.Add(this.btn_2);
            this.Controls.Add(this.btn_1);
            this.Controls.Add(this.lst_Saldo);
            this.Controls.Add(this.lst_Numero);
            this.Controls.Add(this.lst_Nome);
            this.Controls.Add(this.lbl_1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_1;
        private System.Windows.Forms.ListBox lst_Nome;
        private System.Windows.Forms.ListBox lst_Numero;
        private System.Windows.Forms.ListBox lst_Saldo;
        private System.Windows.Forms.Button btn_1;
        private System.Windows.Forms.Button btn_2;
        private System.Windows.Forms.Button btn_3;
    }
}

