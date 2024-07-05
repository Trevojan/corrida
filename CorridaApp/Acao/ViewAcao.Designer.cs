namespace CorridaApp.Views
{
	partial class ViewAcao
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
            lVolta = new Label();
            lCombustivel = new Label();
            lPneus = new Label();
            lTipo = new Label();
            txtVolta = new TextBox();
            txtCombustivel = new TextBox();
            groupBox1 = new GroupBox();
            txtPneuResistencia = new TextBox();
            txtPneuConsumo = new TextBox();
            txtPneuTipo = new TextBox();
            lResistencia = new Label();
            lConsumo = new Label();
            lCheckProx = new Label();
            lCheckNow = new Label();
            txtNextCheck = new TextBox();
            txtCheckNow = new TextBox();
            bCorrer = new Button();
            cbReserva = new ComboBox();
            lReserva = new Label();
            txtReserva = new TextBox();
            lAvancar = new Label();
            txtAvancar = new MaskedTextBox();
            splitContainer1 = new SplitContainer();
            gridCorrida = new DataGridView();
            colPiloto = new DataGridViewTextBoxColumn();
            colCarro = new DataGridViewTextBoxColumn();
            colEquipe = new DataGridViewTextBoxColumn();
            lColocacao = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridCorrida).BeginInit();
            SuspendLayout();
            // 
            // lVolta
            // 
            lVolta.Location = new Point(148, 0);
            lVolta.Name = "lVolta";
            lVolta.Size = new Size(59, 23);
            lVolta.TabIndex = 0;
            lVolta.Text = "VOLTA";
            lVolta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lCombustivel
            // 
            lCombustivel.Location = new Point(135, 61);
            lCombustivel.Name = "lCombustivel";
            lCombustivel.Size = new Size(91, 20);
            lCombustivel.TabIndex = 0;
            lCombustivel.Text = "COMBUSTÍVEL";
            lCombustivel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lPneus
            // 
            lPneus.Location = new Point(156, 120);
            lPneus.Name = "lPneus";
            lPneus.Size = new Size(44, 15);
            lPneus.TabIndex = 0;
            lPneus.Text = "PNEUS";
            lPneus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lTipo
            // 
            lTipo.Location = new Point(18, 22);
            lTipo.Name = "lTipo";
            lTipo.Size = new Size(66, 16);
            lTipo.TabIndex = 0;
            lTipo.Text = "Tipo:";
            lTipo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtVolta
            // 
            txtVolta.BackColor = Color.White;
            txtVolta.Location = new Point(148, 26);
            txtVolta.Name = "txtVolta";
            txtVolta.ReadOnly = true;
            txtVolta.Size = new Size(59, 23);
            txtVolta.TabIndex = 1;
            txtVolta.Text = "000/268";
            txtVolta.TextAlign = HorizontalAlignment.Center;
            // 
            // txtCombustivel
            // 
            txtCombustivel.BackColor = Color.White;
            txtCombustivel.Location = new Point(148, 84);
            txtCombustivel.Name = "txtCombustivel";
            txtCombustivel.ReadOnly = true;
            txtCombustivel.Size = new Size(59, 23);
            txtCombustivel.TabIndex = 1;
            txtCombustivel.Text = "80 l";
            txtCombustivel.TextAlign = HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtPneuResistencia);
            groupBox1.Controls.Add(txtPneuConsumo);
            groupBox1.Controls.Add(txtPneuTipo);
            groupBox1.Controls.Add(lResistencia);
            groupBox1.Controls.Add(lConsumo);
            groupBox1.Controls.Add(lTipo);
            groupBox1.Location = new Point(127, 133);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(103, 173);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            // 
            // txtPneuResistencia
            // 
            txtPneuResistencia.BackColor = Color.White;
            txtPneuResistencia.Location = new Point(18, 137);
            txtPneuResistencia.Name = "txtPneuResistencia";
            txtPneuResistencia.ReadOnly = true;
            txtPneuResistencia.Size = new Size(66, 23);
            txtPneuResistencia.TabIndex = 1;
            txtPneuResistencia.Text = "0 voltas";
            txtPneuResistencia.TextAlign = HorizontalAlignment.Center;
            // 
            // txtPneuConsumo
            // 
            txtPneuConsumo.BackColor = Color.White;
            txtPneuConsumo.Location = new Point(18, 90);
            txtPneuConsumo.Name = "txtPneuConsumo";
            txtPneuConsumo.ReadOnly = true;
            txtPneuConsumo.Size = new Size(66, 23);
            txtPneuConsumo.TabIndex = 1;
            txtPneuConsumo.Text = "0 km/l";
            txtPneuConsumo.TextAlign = HorizontalAlignment.Center;
            // 
            // txtPneuTipo
            // 
            txtPneuTipo.BackColor = Color.White;
            txtPneuTipo.Location = new Point(6, 43);
            txtPneuTipo.Name = "txtPneuTipo";
            txtPneuTipo.ReadOnly = true;
            txtPneuTipo.Size = new Size(91, 23);
            txtPneuTipo.TabIndex = 1;
            txtPneuTipo.Text = "Pneu.";
            txtPneuTipo.TextAlign = HorizontalAlignment.Center;
            // 
            // lResistencia
            // 
            lResistencia.Location = new Point(6, 116);
            lResistencia.Name = "lResistencia";
            lResistencia.Size = new Size(91, 18);
            lResistencia.TabIndex = 0;
            lResistencia.Text = "Resistência:";
            lResistencia.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lConsumo
            // 
            lConsumo.Location = new Point(18, 69);
            lConsumo.Name = "lConsumo";
            lConsumo.Size = new Size(66, 18);
            lConsumo.TabIndex = 0;
            lConsumo.Text = "Consumo:";
            lConsumo.TextAlign = ContentAlignment.MiddleCenter;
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
            // lCheckNow
            // 
            lCheckNow.Location = new Point(-4, 130);
            lCheckNow.Name = "lCheckNow";
            lCheckNow.Size = new Size(124, 23);
            lCheckNow.TabIndex = 3;
            lCheckNow.Text = "CHECKPOINT ATUAL";
            lCheckNow.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNextCheck
            // 
            txtNextCheck.BackColor = Color.White;
            txtNextCheck.Location = new Point(19, 87);
            txtNextCheck.Name = "txtNextCheck";
            txtNextCheck.ReadOnly = true;
            txtNextCheck.Size = new Size(81, 23);
            txtNextCheck.TabIndex = 1;
            txtNextCheck.Text = "Volta 20";
            txtNextCheck.TextAlign = HorizontalAlignment.Center;
            // 
            // txtCheckNow
            // 
            txtCheckNow.BackColor = Color.White;
            txtCheckNow.Location = new Point(16, 156);
            txtCheckNow.Name = "txtCheckNow";
            txtCheckNow.ReadOnly = true;
            txtCheckNow.Size = new Size(81, 23);
            txtCheckNow.TabIndex = 1;
            txtCheckNow.Text = "Volta 40";
            txtCheckNow.TextAlign = HorizontalAlignment.Center;
            // 
            // bCorrer
            // 
            bCorrer.BackColor = Color.LightSkyBlue;
            bCorrer.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            bCorrer.Location = new Point(16, 242);
            bCorrer.Name = "bCorrer";
            bCorrer.Size = new Size(81, 34);
            bCorrer.TabIndex = 4;
            bCorrer.Text = "CORRER!";
            bCorrer.UseVisualStyleBackColor = false;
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
            // lReserva
            // 
            lReserva.Location = new Point(0, 26);
            lReserva.Name = "lReserva";
            lReserva.Size = new Size(59, 23);
            lReserva.TabIndex = 0;
            lReserva.Text = "RESERVA:";
            lReserva.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtReserva
            // 
            txtReserva.BackColor = Color.White;
            txtReserva.Location = new Point(65, 26);
            txtReserva.Name = "txtReserva";
            txtReserva.ReadOnly = true;
            txtReserva.Size = new Size(59, 23);
            txtReserva.TabIndex = 1;
            txtReserva.Text = "4";
            txtReserva.TextAlign = HorizontalAlignment.Center;
            // 
            // lAvancar
            // 
            lAvancar.Location = new Point(24, 189);
            lAvancar.Name = "lAvancar";
            lAvancar.Size = new Size(64, 23);
            lAvancar.TabIndex = 3;
            lAvancar.Text = "AVANÇAR";
            lAvancar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtAvancar
            // 
            txtAvancar.Location = new Point(24, 215);
            txtAvancar.Mask = "00";
            txtAvancar.Name = "txtAvancar";
            txtAvancar.Size = new Size(64, 23);
            txtAvancar.TabIndex = 6;
            txtAvancar.TextAlign = HorizontalAlignment.Center;
            txtAvancar.TextMaskFormat = MaskFormat.IncludePrompt;
            // 
            // splitContainer1
            // 
            splitContainer1.Location = new Point(12, 12);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(cbReserva);
            splitContainer1.Panel1.Controls.Add(txtAvancar);
            splitContainer1.Panel1.Controls.Add(lVolta);
            splitContainer1.Panel1.Controls.Add(lReserva);
            splitContainer1.Panel1.Controls.Add(bCorrer);
            splitContainer1.Panel1.Controls.Add(lCombustivel);
            splitContainer1.Panel1.Controls.Add(lCheckNow);
            splitContainer1.Panel1.Controls.Add(lPneus);
            splitContainer1.Panel1.Controls.Add(lAvancar);
            splitContainer1.Panel1.Controls.Add(txtVolta);
            splitContainer1.Panel1.Controls.Add(lCheckProx);
            splitContainer1.Panel1.Controls.Add(txtReserva);
            splitContainer1.Panel1.Controls.Add(groupBox1);
            splitContainer1.Panel1.Controls.Add(txtCombustivel);
            splitContainer1.Panel1.Controls.Add(txtCheckNow);
            splitContainer1.Panel1.Controls.Add(txtNextCheck);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(gridCorrida);
            splitContainer1.Panel2.Controls.Add(lColocacao);
            splitContainer1.Size = new Size(715, 314);
            splitContainer1.SplitterDistance = 234;
            splitContainer1.TabIndex = 7;
            // 
            // gridCorrida
            // 
            gridCorrida.BackgroundColor = Color.White;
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
            // lColocacao
            // 
            lColocacao.Location = new Point(3, 8);
            lColocacao.Name = "lColocacao";
            lColocacao.Size = new Size(463, 23);
            lColocacao.TabIndex = 0;
            lColocacao.Text = "COLOCAÇÃO";
            lColocacao.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ViewAcao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(726, 325);
            Controls.Add(splitContainer1);
            Name = "ViewAcao";
            Text = "Acao";
            Load += ViewAcao_Load;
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

        private Label lVolta;
		private Label lCombustivel;
		private Label lPneus;
		private Label lTipo;
		private TextBox txtVolta;
		private TextBox txtCombustivel;
		private GroupBox groupBox1;
		private TextBox txtPneuTipo;
		private Label lConsumo;
		private TextBox txtPneuResistencia;
		private TextBox txtPneuConsumo;
		private Label lResistencia;
		private Label lCheckProx;
		private Label lCheckNow;
		private TextBox txtNextCheck;
		private TextBox txtCheckNow;
		private Button bCorrer;
		private ComboBox cbReserva;
		private Label lReserva;
		private TextBox txtReserva;
		private Label lAvancar;
		private MaskedTextBox txtAvancar;
		private SplitContainer splitContainer1;
		private DataGridView gridCorrida;
		private Label lColocacao;
		private DataGridViewTextBoxColumn colPiloto;
		private DataGridViewTextBoxColumn colCarro;
		private DataGridViewTextBoxColumn colEquipe;
	}
}