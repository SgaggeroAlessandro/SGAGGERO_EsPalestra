namespace EsAllenamentiAtleta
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
            this.txtBMinuti = new System.Windows.Forms.TextBox();
            this.lBDati = new System.Windows.Forms.ListBox();
            this.txtLuogo = new System.Windows.Forms.TextBox();
            this.cmbAttività = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSalva = new System.Windows.Forms.Button();
            this.btnTipo = new System.Windows.Forms.Button();
            this.btnDurata = new System.Windows.Forms.Button();
            this.btnAllenamento40 = new System.Windows.Forms.Button();
            this.btnSequenza = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtBMinuti
            // 
            this.txtBMinuti.Location = new System.Drawing.Point(12, 45);
            this.txtBMinuti.Name = "txtBMinuti";
            this.txtBMinuti.Size = new System.Drawing.Size(100, 22);
            this.txtBMinuti.TabIndex = 0;
            this.txtBMinuti.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBMinuti_KeyPress);
            // 
            // lBDati
            // 
            this.lBDati.FormattingEnabled = true;
            this.lBDati.ItemHeight = 16;
            this.lBDati.Location = new System.Drawing.Point(12, 99);
            this.lBDati.Name = "lBDati";
            this.lBDati.Size = new System.Drawing.Size(776, 228);
            this.lBDati.TabIndex = 1;
            // 
            // txtLuogo
            // 
            this.txtLuogo.Location = new System.Drawing.Point(551, 47);
            this.txtLuogo.Name = "txtLuogo";
            this.txtLuogo.Size = new System.Drawing.Size(100, 22);
            this.txtLuogo.TabIndex = 2;
            this.txtLuogo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBLuogo_KeyPress);
            // 
            // cmbAttività
            // 
            this.cmbAttività.FormattingEnabled = true;
            this.cmbAttività.Location = new System.Drawing.Point(282, 45);
            this.cmbAttività.Name = "cmbAttività";
            this.cmbAttività.Size = new System.Drawing.Size(121, 24);
            this.cmbAttività.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(208, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Durata dell\'Allenamento (in minuti)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(548, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Luogo dell\'Allenamento";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(279, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Tipo di Attività";
            // 
            // btnSalva
            // 
            this.btnSalva.Location = new System.Drawing.Point(12, 358);
            this.btnSalva.Name = "btnSalva";
            this.btnSalva.Size = new System.Drawing.Size(108, 23);
            this.btnSalva.TabIndex = 8;
            this.btnSalva.Text = "SALVA DATI";
            this.btnSalva.UseVisualStyleBackColor = true;
            this.btnSalva.Click += new System.EventHandler(this.btnAggiungi_Click);
            // 
            // btnTipo
            // 
            this.btnTipo.Location = new System.Drawing.Point(157, 358);
            this.btnTipo.Name = "btnTipo";
            this.btnTipo.Size = new System.Drawing.Size(247, 23);
            this.btnTipo.TabIndex = 9;
            this.btnTipo.Text = "NUMERO ALLENAMENTI PER TIPO";
            this.btnTipo.UseVisualStyleBackColor = true;
            this.btnTipo.Click += new System.EventHandler(this.btnTipo_Click);
            // 
            // btnDurata
            // 
            this.btnDurata.Location = new System.Drawing.Point(442, 358);
            this.btnDurata.Name = "btnDurata";
            this.btnDurata.Size = new System.Drawing.Size(320, 23);
            this.btnDurata.TabIndex = 10;
            this.btnDurata.Text = "DURATA MASSIMA PER OGNI ATTIVITA\'";
            this.btnDurata.UseVisualStyleBackColor = true;
            this.btnDurata.Click += new System.EventHandler(this.btnDurata_Click);
            // 
            // btnAllenamento40
            // 
            this.btnAllenamento40.Location = new System.Drawing.Point(157, 405);
            this.btnAllenamento40.Name = "btnAllenamento40";
            this.btnAllenamento40.Size = new System.Drawing.Size(247, 23);
            this.btnAllenamento40.TabIndex = 11;
            this.btnAllenamento40.Text = "LUOGHI ALLENAMENTO >= 40min";
            this.btnAllenamento40.UseVisualStyleBackColor = true;
            this.btnAllenamento40.Click += new System.EventHandler(this.btnAllenamento40_Click);
            // 
            // btnSequenza
            // 
            this.btnSequenza.Location = new System.Drawing.Point(442, 405);
            this.btnSequenza.Name = "btnSequenza";
            this.btnSequenza.Size = new System.Drawing.Size(317, 23);
            this.btnSequenza.TabIndex = 12;
            this.btnSequenza.Text = "SEQUENZA DI 3 ALLENAMENTI UGUALI";
            this.btnSequenza.UseVisualStyleBackColor = true;
            this.btnSequenza.Click += new System.EventHandler(this.btnSequenza_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 516);
            this.Controls.Add(this.btnSequenza);
            this.Controls.Add(this.btnAllenamento40);
            this.Controls.Add(this.btnDurata);
            this.Controls.Add(this.btnTipo);
            this.Controls.Add(this.btnSalva);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbAttività);
            this.Controls.Add(this.txtLuogo);
            this.Controls.Add(this.lBDati);
            this.Controls.Add(this.txtBMinuti);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtBMinuti;
        private System.Windows.Forms.ListBox lBDati;
        private System.Windows.Forms.TextBox txtLuogo;
        private System.Windows.Forms.ComboBox cmbAttività;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnSalva;
        private System.Windows.Forms.Button btnTipo;
        private System.Windows.Forms.Button btnDurata;
        private System.Windows.Forms.Button btnAllenamento40;
        private System.Windows.Forms.Button btnSequenza;
    }
}

