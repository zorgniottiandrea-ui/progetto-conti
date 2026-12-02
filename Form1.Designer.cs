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
            this.btn_4 = new System.Windows.Forms.Button();
            this.lst_contiN = new System.Windows.Forms.ListBox();
            this.lbl_2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_5 = new System.Windows.Forms.Button();
            this.lst_contiP = new System.Windows.Forms.ListBox();
            this.lst_media = new System.Windows.Forms.ListBox();
            this.btn_6 = new System.Windows.Forms.Button();
            this.lbl_4 = new System.Windows.Forms.Label();
            this.btn_7 = new System.Windows.Forms.Button();
            this.lst_ordineC = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_1
            // 
            this.lbl_1.AutoSize = true;
            this.lbl_1.BackColor = System.Drawing.Color.DodgerBlue;
            this.lbl_1.Font = new System.Drawing.Font("Modern No. 20", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_1.ForeColor = System.Drawing.Color.Navy;
            this.lbl_1.Location = new System.Drawing.Point(258, 9);
            this.lbl_1.Name = "lbl_1";
            this.lbl_1.Size = new System.Drawing.Size(248, 29);
            this.lbl_1.TabIndex = 0;
            this.lbl_1.Text = "CONTI CORRENTI";
            // 
            // lst_Nome
            // 
            this.lst_Nome.FormattingEnabled = true;
            this.lst_Nome.Location = new System.Drawing.Point(12, 107);
            this.lst_Nome.Name = "lst_Nome";
            this.lst_Nome.Size = new System.Drawing.Size(120, 95);
            this.lst_Nome.TabIndex = 1;
            // 
            // lst_Numero
            // 
            this.lst_Numero.FormattingEnabled = true;
            this.lst_Numero.Location = new System.Drawing.Point(204, 104);
            this.lst_Numero.Name = "lst_Numero";
            this.lst_Numero.Size = new System.Drawing.Size(120, 95);
            this.lst_Numero.TabIndex = 2;
            // 
            // lst_Saldo
            // 
            this.lst_Saldo.FormattingEnabled = true;
            this.lst_Saldo.Location = new System.Drawing.Point(396, 107);
            this.lst_Saldo.Name = "lst_Saldo";
            this.lst_Saldo.Size = new System.Drawing.Size(120, 95);
            this.lst_Saldo.TabIndex = 3;
            // 
            // btn_1
            // 
            this.btn_1.Location = new System.Drawing.Point(12, 78);
            this.btn_1.Name = "btn_1";
            this.btn_1.Size = new System.Drawing.Size(120, 23);
            this.btn_1.TabIndex = 7;
            this.btn_1.Text = "PREMI NOME";
            this.btn_1.UseVisualStyleBackColor = true;
            this.btn_1.Click += new System.EventHandler(this.btn_1_Click);
            // 
            // btn_2
            // 
            this.btn_2.Location = new System.Drawing.Point(204, 78);
            this.btn_2.Name = "btn_2";
            this.btn_2.Size = new System.Drawing.Size(120, 20);
            this.btn_2.TabIndex = 8;
            this.btn_2.Text = "PREMI NUMERO";
            this.btn_2.UseVisualStyleBackColor = true;
            this.btn_2.Click += new System.EventHandler(this.btn_2_Click);
            // 
            // btn_3
            // 
            this.btn_3.Location = new System.Drawing.Point(396, 78);
            this.btn_3.Name = "btn_3";
            this.btn_3.Size = new System.Drawing.Size(120, 23);
            this.btn_3.TabIndex = 9;
            this.btn_3.Text = "PREMI SALDO";
            this.btn_3.UseVisualStyleBackColor = true;
            this.btn_3.Click += new System.EventHandler(this.btn_3_Click_1);
            // 
            // btn_4
            // 
            this.btn_4.Location = new System.Drawing.Point(12, 292);
            this.btn_4.Name = "btn_4";
            this.btn_4.Size = new System.Drawing.Size(132, 42);
            this.btn_4.TabIndex = 10;
            this.btn_4.Text = "Premi qua per vedere chi ha il saldo negativo";
            this.btn_4.UseVisualStyleBackColor = true;
            this.btn_4.Click += new System.EventHandler(this.btn_4_Click);
            // 
            // lst_contiN
            // 
            this.lst_contiN.FormattingEnabled = true;
            this.lst_contiN.Location = new System.Drawing.Point(12, 340);
            this.lst_contiN.Name = "lst_contiN";
            this.lst_contiN.Size = new System.Drawing.Size(132, 95);
            this.lst_contiN.TabIndex = 11;
            // 
            // lbl_2
            // 
            this.lbl_2.AutoSize = true;
            this.lbl_2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_2.Location = new System.Drawing.Point(164, 61);
            this.lbl_2.Name = "lbl_2";
            this.lbl_2.Size = new System.Drawing.Size(14, 380);
            this.lbl_2.TabIndex = 12;
            this.lbl_2.Text = "|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(349, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 380);
            this.label1.TabIndex = 13;
            this.label1.Text = "|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|";
            // 
            // btn_5
            // 
            this.btn_5.Location = new System.Drawing.Point(204, 293);
            this.btn_5.Name = "btn_5";
            this.btn_5.Size = new System.Drawing.Size(120, 44);
            this.btn_5.TabIndex = 14;
            this.btn_5.Text = "Premi per vedere chi\r\n ha il saldo più alto";
            this.btn_5.UseVisualStyleBackColor = true;
            this.btn_5.Click += new System.EventHandler(this.btn_5_Click);
            // 
            // lst_contiP
            // 
            this.lst_contiP.FormattingEnabled = true;
            this.lst_contiP.Location = new System.Drawing.Point(204, 340);
            this.lst_contiP.Name = "lst_contiP";
            this.lst_contiP.Size = new System.Drawing.Size(120, 95);
            this.lst_contiP.TabIndex = 15;
            // 
            // lst_media
            // 
            this.lst_media.FormattingEnabled = true;
            this.lst_media.Location = new System.Drawing.Point(396, 340);
            this.lst_media.Name = "lst_media";
            this.lst_media.Size = new System.Drawing.Size(120, 95);
            this.lst_media.TabIndex = 16;
            // 
            // btn_6
            // 
            this.btn_6.Location = new System.Drawing.Point(396, 298);
            this.btn_6.Name = "btn_6";
            this.btn_6.Size = new System.Drawing.Size(106, 28);
            this.btn_6.TabIndex = 17;
            this.btn_6.Text = "Calcola la media";
            this.btn_6.UseVisualStyleBackColor = true;
            this.btn_6.Click += new System.EventHandler(this.btn_6_Click);
            // 
            // lbl_4
            // 
            this.lbl_4.AutoSize = true;
            this.lbl_4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_4.Location = new System.Drawing.Point(557, 61);
            this.lbl_4.Name = "lbl_4";
            this.lbl_4.Size = new System.Drawing.Size(14, 380);
            this.lbl_4.TabIndex = 18;
            this.lbl_4.Text = "|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|";
            // 
            // btn_7
            // 
            this.btn_7.Location = new System.Drawing.Point(610, 61);
            this.btn_7.Name = "btn_7";
            this.btn_7.Size = new System.Drawing.Size(131, 40);
            this.btn_7.TabIndex = 19;
            this.btn_7.Text = "Premi per vedere i nomi in ordine crescente";
            this.btn_7.UseVisualStyleBackColor = true;
            this.btn_7.Click += new System.EventHandler(this.btn_7_Click);
            // 
            // lst_ordineC
            // 
            this.lst_ordineC.FormattingEnabled = true;
            this.lst_ordineC.Location = new System.Drawing.Point(610, 107);
            this.lst_ordineC.Name = "lst_ordineC";
            this.lst_ordineC.Size = new System.Drawing.Size(120, 95);
            this.lst_ordineC.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(-9, 223);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(812, 25);
            this.label2.TabIndex = 21;
            this.label2.Text = "- - - - - - - - - - - - - - - - - - - - - - - - - - - - -- - - - - - -- - - - - -" +
    " - - - -  - - - - - - - - - - - - - - - - \r\n";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DodgerBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lst_ordineC);
            this.Controls.Add(this.btn_7);
            this.Controls.Add(this.lbl_4);
            this.Controls.Add(this.btn_6);
            this.Controls.Add(this.lst_media);
            this.Controls.Add(this.lst_contiP);
            this.Controls.Add(this.btn_5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_2);
            this.Controls.Add(this.lst_contiN);
            this.Controls.Add(this.btn_4);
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
        private System.Windows.Forms.Button btn_4;
        private System.Windows.Forms.ListBox lst_contiN;
        private System.Windows.Forms.Label lbl_2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_5;
        private System.Windows.Forms.ListBox lst_contiP;
        private System.Windows.Forms.ListBox lst_media;
        private System.Windows.Forms.Button btn_6;
        private System.Windows.Forms.Label lbl_4;
        private System.Windows.Forms.Button btn_7;
        private System.Windows.Forms.ListBox lst_ordineC;
        private System.Windows.Forms.Label label2;
    }
}

