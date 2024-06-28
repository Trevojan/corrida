namespace CorridaApp
{
	partial class Principal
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
            lEquipe = new Label();
            lCarro = new Label();
            comboBox1 = new ComboBox();
            bAddInfo = new Button();
            bAcao = new Button();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            label1 = new Label();
            bImportar = new Button();
            bLimpar = new Button();
            SuspendLayout();
            // 
            // lEquipe
            // 
            lEquipe.AutoSize = true;
            lEquipe.Location = new Point(196, 59);
            lEquipe.Name = "lEquipe";
            lEquipe.Size = new Size(46, 15);
            lEquipe.TabIndex = 0;
            lEquipe.Text = "EQUIPE";
            lEquipe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lCarro
            // 
            lCarro.AutoSize = true;
            lCarro.Location = new Point(196, 103);
            lCarro.Name = "lCarro";
            lCarro.Size = new Size(46, 15);
            lCarro.TabIndex = 2;
            lCarro.Text = "CARRO";
            lCarro.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(140, 121);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(152, 23);
            comboBox1.TabIndex = 3;
            // 
            // bAddInfo
            // 
            bAddInfo.BackColor = Color.LightSkyBlue;
            bAddInfo.Location = new Point(140, 15);
            bAddInfo.Name = "bAddInfo";
            bAddInfo.Size = new Size(152, 34);
            bAddInfo.TabIndex = 4;
            bAddInfo.Text = "Administrar";
            bAddInfo.UseVisualStyleBackColor = false;
            bAddInfo.Click += bAddInfo_Click;
            // 
            // bAcao
            // 
            bAcao.BackColor = Color.LightSkyBlue;
            bAcao.Location = new Point(140, 204);
            bAcao.Name = "bAcao";
            bAcao.Size = new Size(152, 34);
            bAcao.TabIndex = 4;
            bAcao.Text = "Vruum!";
            bAcao.UseVisualStyleBackColor = false;
            bAcao.Click += bAcao_Click;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(140, 77);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(152, 23);
            comboBox2.TabIndex = 5;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(140, 165);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(152, 23);
            comboBox3.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(197, 147);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 2;
            label1.Text = "PILOTO";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // bImportar
            // 
            bImportar.BackColor = Color.LightSkyBlue;
            bImportar.Location = new Point(304, 15);
            bImportar.Name = "bImportar";
            bImportar.Size = new Size(34, 34);
            bImportar.TabIndex = 4;
            bImportar.Text = ">";
            bImportar.UseVisualStyleBackColor = false;
            // 
            // bLimpar
            // 
            bLimpar.BackColor = Color.LightSkyBlue;
            bLimpar.Location = new Point(93, 15);
            bLimpar.Name = "bLimpar";
            bLimpar.Size = new Size(34, 34);
            bLimpar.TabIndex = 4;
            bLimpar.Text = "X";
            bLimpar.UseVisualStyleBackColor = false;
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(446, 255);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(bLimpar);
            Controls.Add(bImportar);
            Controls.Add(bAcao);
            Controls.Add(bAddInfo);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(lCarro);
            Controls.Add(lEquipe);
            Name = "Principal";
            Text = "Corrida - Gerencimaneto de Recursos - SENAI";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lEquipe;
		private Label lCarro;
		private ComboBox comboBox1;
		private Button bAddInfo;
		private Button bAcao;
		private ComboBox comboBox2;
		private ComboBox comboBox3;
		private Label label1;
		private Button bImportar;
		private Button bLimpar;
	}
}
