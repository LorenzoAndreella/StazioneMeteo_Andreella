namespace StazioneMeteo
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
            txtPluviometro = new TextBox();
            lblPluviometro = new Label();
            btnInterroga = new Button();
            btnSalva = new Button();
            lblTitolo = new Label();
            lstStazioni = new ListBox();
            lblBarometro = new Label();
            txtBarometro = new TextBox();
            lblTermometro = new Label();
            txtTemp1 = new TextBox();
            lblIgrometro = new Label();
            txtIgrometro = new TextBox();
            lblAnemometro = new Label();
            txtAnemometro = new TextBox();
            txtTemp2 = new TextBox();
            txtTemp4 = new TextBox();
            txtTemp3 = new TextBox();
            btnModifica = new Button();
            SuspendLayout();
            // 
            // txtPluviometro
            // 
            txtPluviometro.Location = new Point(187, 416);
            txtPluviometro.Name = "txtPluviometro";
            txtPluviometro.Size = new Size(100, 23);
            txtPluviometro.TabIndex = 0;
            // 
            // lblPluviometro
            // 
            lblPluviometro.AutoSize = true;
            lblPluviometro.Location = new Point(187, 398);
            lblPluviometro.Name = "lblPluviometro";
            lblPluviometro.Size = new Size(194, 15);
            lblPluviometro.TabIndex = 1;
            lblPluviometro.Text = "Pioggia caduta nella giornata (mm)";
            // 
            // btnInterroga
            // 
            btnInterroga.Location = new Point(691, 398);
            btnInterroga.Name = "btnInterroga";
            btnInterroga.Size = new Size(75, 23);
            btnInterroga.TabIndex = 2;
            btnInterroga.Text = "INFO";
            btnInterroga.UseVisualStyleBackColor = true;
            btnInterroga.Click += btnInterroga_Click;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(610, 398);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(75, 23);
            btnSalva.TabIndex = 3;
            btnSalva.Text = "SALVA";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // lblTitolo
            // 
            lblTitolo.AutoSize = true;
            lblTitolo.Location = new Point(359, 33);
            lblTitolo.Name = "lblTitolo";
            lblTitolo.Size = new Size(85, 15);
            lblTitolo.TabIndex = 4;
            lblTitolo.Text = "Stazioni Meteo";
            // 
            // lstStazioni
            // 
            lstStazioni.FormattingEnabled = true;
            lstStazioni.Location = new Point(22, 73);
            lstStazioni.Name = "lstStazioni";
            lstStazioni.Size = new Size(755, 184);
            lstStazioni.TabIndex = 5;
            // 
            // lblBarometro
            // 
            lblBarometro.AutoSize = true;
            lblBarometro.Location = new Point(12, 310);
            lblBarometro.Name = "lblBarometro";
            lblBarometro.Size = new Size(153, 15);
            lblBarometro.TabIndex = 7;
            lblBarometro.Text = "Pressione atmosferica (hPa)";
            // 
            // txtBarometro
            // 
            txtBarometro.Location = new Point(12, 328);
            txtBarometro.Name = "txtBarometro";
            txtBarometro.Size = new Size(100, 23);
            txtBarometro.TabIndex = 6;
            // 
            // lblTermometro
            // 
            lblTermometro.AutoSize = true;
            lblTermometro.Location = new Point(187, 310);
            lblTermometro.Name = "lblTermometro";
            lblTermometro.Size = new Size(194, 15);
            lblTermometro.TabIndex = 9;
            lblTermometro.Text = "Pioggia caduta nella giornata (mm)";
            // 
            // txtTemp1
            // 
            txtTemp1.Location = new Point(187, 328);
            txtTemp1.Name = "txtTemp1";
            txtTemp1.PlaceholderText = "00:00";
            txtTemp1.Size = new Size(100, 23);
            txtTemp1.TabIndex = 8;
            // 
            // lblIgrometro
            // 
            lblIgrometro.AutoSize = true;
            lblIgrometro.Location = new Point(426, 398);
            lblIgrometro.Name = "lblIgrometro";
            lblIgrometro.Size = new Size(120, 15);
            lblIgrometro.TabIndex = 12;
            lblIgrometro.Text = "Umidità ore 12:00 (%)";
            // 
            // txtIgrometro
            // 
            txtIgrometro.Location = new Point(426, 416);
            txtIgrometro.Name = "txtIgrometro";
            txtIgrometro.Size = new Size(100, 23);
            txtIgrometro.TabIndex = 11;
            // 
            // lblAnemometro
            // 
            lblAnemometro.AutoSize = true;
            lblAnemometro.Location = new Point(12, 398);
            lblAnemometro.Name = "lblAnemometro";
            lblAnemometro.Size = new Size(121, 15);
            lblAnemometro.TabIndex = 14;
            lblAnemometro.Text = "Velocità vento (km/h)";
            // 
            // txtAnemometro
            // 
            txtAnemometro.Location = new Point(12, 416);
            txtAnemometro.Name = "txtAnemometro";
            txtAnemometro.Size = new Size(100, 23);
            txtAnemometro.TabIndex = 13;
            // 
            // txtTemp2
            // 
            txtTemp2.Location = new Point(293, 328);
            txtTemp2.Name = "txtTemp2";
            txtTemp2.PlaceholderText = "06:00";
            txtTemp2.Size = new Size(100, 23);
            txtTemp2.TabIndex = 15;
            // 
            // txtTemp4
            // 
            txtTemp4.Location = new Point(294, 357);
            txtTemp4.Name = "txtTemp4";
            txtTemp4.PlaceholderText = "18:00";
            txtTemp4.Size = new Size(100, 23);
            txtTemp4.TabIndex = 17;
            // 
            // txtTemp3
            // 
            txtTemp3.Location = new Point(188, 357);
            txtTemp3.Name = "txtTemp3";
            txtTemp3.PlaceholderText = "12:00";
            txtTemp3.Size = new Size(100, 23);
            txtTemp3.TabIndex = 16;
            // 
            // btnModifica
            // 
            btnModifica.Location = new Point(610, 369);
            btnModifica.Name = "btnModifica";
            btnModifica.Size = new Size(75, 23);
            btnModifica.TabIndex = 18;
            btnModifica.Text = "MODIFICA";
            btnModifica.UseVisualStyleBackColor = true;
            btnModifica.Click += btnModifica_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnModifica);
            Controls.Add(txtTemp4);
            Controls.Add(txtTemp3);
            Controls.Add(txtTemp2);
            Controls.Add(lblAnemometro);
            Controls.Add(txtAnemometro);
            Controls.Add(lblIgrometro);
            Controls.Add(txtIgrometro);
            Controls.Add(lblTermometro);
            Controls.Add(txtTemp1);
            Controls.Add(lblBarometro);
            Controls.Add(txtBarometro);
            Controls.Add(lstStazioni);
            Controls.Add(lblTitolo);
            Controls.Add(btnSalva);
            Controls.Add(btnInterroga);
            Controls.Add(lblPluviometro);
            Controls.Add(txtPluviometro);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPluviometro;
        private Label lblPluviometro;
        private Button btnInterroga;
        private Button btnSalva;
        private Label lblTitolo;
        private ListBox lstStazioni;
        private Label lblBarometro;
        private TextBox txtBarometro;
        private Label lblTermometro;
        private TextBox txtTemp1;
        private Label lblIgrometro;
        private TextBox txtIgrometro;
        private Label lblAnemometro;
        private TextBox txtAnemometro;
        private TextBox txtTemp2;
        private TextBox txtTemp4;
        private TextBox txtTemp3;
        private Button btnModifica;
    }
}
