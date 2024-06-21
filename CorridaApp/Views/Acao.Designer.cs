namespace CorridaApp.Views
{
	partial class Acao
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
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			textBox1 = new TextBox();
			textBox2 = new TextBox();
			groupBox1 = new GroupBox();
			textBox5 = new TextBox();
			textBox4 = new TextBox();
			textBox3 = new TextBox();
			label6 = new Label();
			label5 = new Label();
			lCheckProx = new Label();
			label7 = new Label();
			textBox6 = new TextBox();
			textBox7 = new TextBox();
			bCorrer = new Button();
			cbReserva = new ComboBox();
			label8 = new Label();
			textBox8 = new TextBox();
			label9 = new Label();
			maskedTextBox1 = new MaskedTextBox();
			splitContainer1 = new SplitContainer();
			label10 = new Label();
			gridCorrida = new DataGridView();
			colPiloto = new DataGridViewTextBoxColumn();
			colCarro = new DataGridViewTextBoxColumn();
			colEquipe = new DataGridViewTextBoxColumn();
			groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
			splitContainer1.Panel1.SuspendLayout();
			splitContainer1.Panel2.SuspendLayout();
			splitContainer1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)gridCorrida).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.Location = new Point(148, 0);
			label1.Name = "label1";
			label1.Size = new Size(59, 23);
			label1.TabIndex = 0;
			label1.Text = "VOLTA";
			label1.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// label2
			// 
			label2.Location = new Point(135, 61);
			label2.Name = "label2";
			label2.Size = new Size(91, 20);
			label2.TabIndex = 0;
			label2.Text = "COMBUSTÍVEL";
			label2.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// label3
			// 
			label3.Location = new Point(156, 120);
			label3.Name = "label3";
			label3.Size = new Size(44, 15);
			label3.TabIndex = 0;
			label3.Text = "PNEUS";
			label3.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// label4
			// 
			label4.Location = new Point(18, 22);
			label4.Name = "label4";
			label4.Size = new Size(66, 16);
			label4.TabIndex = 0;
			label4.Text = "Tipo:";
			label4.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// textBox1
			// 
			textBox1.Location = new Point(148, 26);
			textBox1.Name = "textBox1";
			textBox1.ReadOnly = true;
			textBox1.Size = new Size(59, 23);
			textBox1.TabIndex = 1;
			textBox1.Text = "000/268";
			textBox1.TextAlign = HorizontalAlignment.Center;
			// 
			// textBox2
			// 
			textBox2.Location = new Point(148, 84);
			textBox2.Name = "textBox2";
			textBox2.ReadOnly = true;
			textBox2.Size = new Size(59, 23);
			textBox2.TabIndex = 1;
			textBox2.Text = "80 l";
			textBox2.TextAlign = HorizontalAlignment.Center;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(textBox5);
			groupBox1.Controls.Add(textBox4);
			groupBox1.Controls.Add(textBox3);
			groupBox1.Controls.Add(label6);
			groupBox1.Controls.Add(label5);
			groupBox1.Controls.Add(label4);
			groupBox1.Location = new Point(127, 133);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(103, 173);
			groupBox1.TabIndex = 2;
			groupBox1.TabStop = false;
			// 
			// textBox5
			// 
			textBox5.Location = new Point(18, 137);
			textBox5.Name = "textBox5";
			textBox5.ReadOnly = true;
			textBox5.Size = new Size(66, 23);
			textBox5.TabIndex = 1;
			textBox5.Text = "0 voltas";
			textBox5.TextAlign = HorizontalAlignment.Center;
			// 
			// textBox4
			// 
			textBox4.Location = new Point(18, 90);
			textBox4.Name = "textBox4";
			textBox4.ReadOnly = true;
			textBox4.Size = new Size(66, 23);
			textBox4.TabIndex = 1;
			textBox4.Text = "0 km/l";
			textBox4.TextAlign = HorizontalAlignment.Center;
			// 
			// textBox3
			// 
			textBox3.Location = new Point(6, 43);
			textBox3.Name = "textBox3";
			textBox3.ReadOnly = true;
			textBox3.Size = new Size(91, 23);
			textBox3.TabIndex = 1;
			textBox3.Text = "Pneu.";
			textBox3.TextAlign = HorizontalAlignment.Center;
			// 
			// label6
			// 
			label6.Location = new Point(6, 116);
			label6.Name = "label6";
			label6.Size = new Size(91, 18);
			label6.TabIndex = 0;
			label6.Text = "Resistência:";
			label6.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// label5
			// 
			label5.Location = new Point(18, 69);
			label5.Name = "label5";
			label5.Size = new Size(66, 18);
			label5.TabIndex = 0;
			label5.Text = "Consumo:";
			label5.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// lCheckProx
			// 
			lCheckProx.Location = new Point(-3, 61);
			lCheckProx.Name = "lCheckProx";
			lCheckProx.Size = new Size(124, 23);
			lCheckProx.TabIndex = 3;
			lCheckProx.Text = "PRÓX. CHECKPOINT";
			lCheckProx.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// label7
			// 
			label7.Location = new Point(-4, 130);
			label7.Name = "label7";
			label7.Size = new Size(124, 23);
			label7.TabIndex = 3;
			label7.Text = "CHECKPOINT ATUAL";
			label7.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// textBox6
			// 
			textBox6.Location = new Point(19, 87);
			textBox6.Name = "textBox6";
			textBox6.ReadOnly = true;
			textBox6.Size = new Size(81, 23);
			textBox6.TabIndex = 1;
			textBox6.Text = "Volta 20";
			textBox6.TextAlign = HorizontalAlignment.Center;
			// 
			// textBox7
			// 
			textBox7.Location = new Point(16, 156);
			textBox7.Name = "textBox7";
			textBox7.ReadOnly = true;
			textBox7.Size = new Size(81, 23);
			textBox7.TabIndex = 1;
			textBox7.Text = "Volta 40";
			textBox7.TextAlign = HorizontalAlignment.Center;
			// 
			// bCorrer
			// 
			bCorrer.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
			bCorrer.Location = new Point(16, 242);
			bCorrer.Name = "bCorrer";
			bCorrer.Size = new Size(81, 34);
			bCorrer.TabIndex = 4;
			bCorrer.Text = "CORRER!";
			bCorrer.UseVisualStyleBackColor = true;
			// 
			// cbReserva
			// 
			cbReserva.FormattingEnabled = true;
			cbReserva.Items.AddRange(new object[] { "Ultra Macio", "Super Macio", "Macio", "Médio", "Duro", "Chuva" });
			cbReserva.Location = new Point(0, 0);
			cbReserva.Name = "cbReserva";
			cbReserva.Size = new Size(121, 23);
			cbReserva.TabIndex = 5;
			// 
			// label8
			// 
			label8.Location = new Point(0, 26);
			label8.Name = "label8";
			label8.Size = new Size(59, 23);
			label8.TabIndex = 0;
			label8.Text = "RESERVA:";
			label8.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// textBox8
			// 
			textBox8.Location = new Point(65, 26);
			textBox8.Name = "textBox8";
			textBox8.ReadOnly = true;
			textBox8.Size = new Size(59, 23);
			textBox8.TabIndex = 1;
			textBox8.Text = "4";
			textBox8.TextAlign = HorizontalAlignment.Center;
			// 
			// label9
			// 
			label9.Location = new Point(24, 189);
			label9.Name = "label9";
			label9.Size = new Size(64, 23);
			label9.TabIndex = 3;
			label9.Text = "AVANÇAR";
			label9.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// maskedTextBox1
			// 
			maskedTextBox1.Location = new Point(24, 215);
			maskedTextBox1.Mask = "00";
			maskedTextBox1.Name = "maskedTextBox1";
			maskedTextBox1.Size = new Size(64, 23);
			maskedTextBox1.TabIndex = 6;
			maskedTextBox1.TextAlign = HorizontalAlignment.Center;
			maskedTextBox1.TextMaskFormat = MaskFormat.IncludePrompt;
			// 
			// splitContainer1
			// 
			splitContainer1.Location = new Point(12, 12);
			splitContainer1.Name = "splitContainer1";
			// 
			// splitContainer1.Panel1
			// 
			splitContainer1.Panel1.Controls.Add(cbReserva);
			splitContainer1.Panel1.Controls.Add(maskedTextBox1);
			splitContainer1.Panel1.Controls.Add(label1);
			splitContainer1.Panel1.Controls.Add(label8);
			splitContainer1.Panel1.Controls.Add(bCorrer);
			splitContainer1.Panel1.Controls.Add(label2);
			splitContainer1.Panel1.Controls.Add(label7);
			splitContainer1.Panel1.Controls.Add(label3);
			splitContainer1.Panel1.Controls.Add(label9);
			splitContainer1.Panel1.Controls.Add(textBox1);
			splitContainer1.Panel1.Controls.Add(lCheckProx);
			splitContainer1.Panel1.Controls.Add(textBox8);
			splitContainer1.Panel1.Controls.Add(groupBox1);
			splitContainer1.Panel1.Controls.Add(textBox2);
			splitContainer1.Panel1.Controls.Add(textBox7);
			splitContainer1.Panel1.Controls.Add(textBox6);
			// 
			// splitContainer1.Panel2
			// 
			splitContainer1.Panel2.Controls.Add(gridCorrida);
			splitContainer1.Panel2.Controls.Add(label10);
			splitContainer1.Size = new Size(715, 314);
			splitContainer1.SplitterDistance = 234;
			splitContainer1.TabIndex = 7;
			// 
			// label10
			// 
			label10.Location = new Point(3, 8);
			label10.Name = "label10";
			label10.Size = new Size(463, 23);
			label10.TabIndex = 0;
			label10.Text = "COLOCAÇÃO";
			label10.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// gridCorrida
			// 
			gridCorrida.BackgroundColor = SystemColors.Control;
			gridCorrida.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			gridCorrida.Columns.AddRange(new DataGridViewColumn[] { colPiloto, colCarro, colEquipe });
			gridCorrida.Location = new Point(3, 34);
			gridCorrida.Name = "gridCorrida";
			gridCorrida.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			gridCorrida.Size = new Size(463, 272);
			gridCorrida.TabIndex = 1;
			// 
			// colPiloto
			// 
			colPiloto.HeaderText = "PILOTO";
			colPiloto.Name = "colPiloto";
			colPiloto.ReadOnly = true;
			colPiloto.Width = 160;
			// 
			// colCarro
			// 
			colCarro.HeaderText = "CARRO";
			colCarro.Name = "colCarro";
			colCarro.ReadOnly = true;
			colCarro.Width = 160;
			// 
			// colEquipe
			// 
			colEquipe.HeaderText = "EQUIPE";
			colEquipe.Name = "colEquipe";
			colEquipe.ReadOnly = true;
			// 
			// Acao
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(726, 325);
			Controls.Add(splitContainer1);
			Name = "Acao";
			Text = "Acao";
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			splitContainer1.Panel1.ResumeLayout(false);
			splitContainer1.Panel1.PerformLayout();
			splitContainer1.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
			splitContainer1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)gridCorrida).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private Label label4;
		private TextBox textBox1;
		private TextBox textBox2;
		private GroupBox groupBox1;
		private TextBox textBox3;
		private Label label5;
		private TextBox textBox5;
		private TextBox textBox4;
		private Label label6;
		private Label lCheckProx;
		private Label label7;
		private TextBox textBox6;
		private TextBox textBox7;
		private Button bCorrer;
		private ComboBox cbReserva;
		private Label label8;
		private TextBox textBox8;
		private Label label9;
		private MaskedTextBox maskedTextBox1;
		private SplitContainer splitContainer1;
		private DataGridView gridCorrida;
		private Label label10;
		private DataGridViewTextBoxColumn colPiloto;
		private DataGridViewTextBoxColumn colCarro;
		private DataGridViewTextBoxColumn colEquipe;
	}
}