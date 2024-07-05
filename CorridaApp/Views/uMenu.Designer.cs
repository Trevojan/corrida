namespace CorridaApp.Views
{
    partial class UmENU
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            cbPiloto = new ComboBox();
            cbEquipe = new ComboBox();
            bLimpar = new Button();
            bImportar = new Button();
            bAcao = new Button();
            bAddInfo = new Button();
            cbCarro = new ComboBox();
            label1 = new Label();
            lCarro = new Label();
            lEquipe = new Label();
            SuspendLayout();
            // 
            // cbPiloto
            // 
            cbPiloto.FormattingEnabled = true;
            cbPiloto.Location = new Point(156, 186);
            cbPiloto.Name = "cbPiloto";
            cbPiloto.Size = new Size(152, 23);
            cbPiloto.TabIndex = 26;
            // 
            // cbEquipe
            // 
            cbEquipe.FormattingEnabled = true;
            cbEquipe.Location = new Point(156, 98);
            cbEquipe.Name = "cbEquipe";
            cbEquipe.Size = new Size(152, 23);
            cbEquipe.TabIndex = 25;
            // 
            // bLimpar
            // 
            bLimpar.BackColor = Color.LightSkyBlue;
            bLimpar.Location = new Point(109, 36);
            bLimpar.Name = "bLimpar";
            bLimpar.Size = new Size(34, 34);
            bLimpar.TabIndex = 21;
            bLimpar.Text = "X";
            bLimpar.UseVisualStyleBackColor = false;
            // 
            // bImportar
            // 
            bImportar.BackColor = Color.LightSkyBlue;
            bImportar.Location = new Point(320, 36);
            bImportar.Name = "bImportar";
            bImportar.Size = new Size(34, 34);
            bImportar.TabIndex = 22;
            bImportar.Text = ">";
            bImportar.UseVisualStyleBackColor = false;
            // 
            // bAcao
            // 
            bAcao.BackColor = Color.LightSkyBlue;
            bAcao.Location = new Point(156, 225);
            bAcao.Name = "bAcao";
            bAcao.Size = new Size(152, 34);
            bAcao.TabIndex = 23;
            bAcao.Text = "Vruum!";
            bAcao.UseVisualStyleBackColor = false;
            // 
            // bAddInfo
            // 
            bAddInfo.BackColor = Color.LightSkyBlue;
            bAddInfo.Location = new Point(156, 36);
            bAddInfo.Name = "bAddInfo";
            bAddInfo.Size = new Size(152, 34);
            bAddInfo.TabIndex = 24;
            bAddInfo.Text = "Administrar";
            bAddInfo.UseVisualStyleBackColor = false;
            // 
            // cbCarro
            // 
            cbCarro.FormattingEnabled = true;
            cbCarro.Location = new Point(156, 142);
            cbCarro.Name = "cbCarro";
            cbCarro.Size = new Size(152, 23);
            cbCarro.TabIndex = 20;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(213, 168);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 18;
            label1.Text = "PILOTO";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lCarro
            // 
            lCarro.AutoSize = true;
            lCarro.Location = new Point(212, 124);
            lCarro.Name = "lCarro";
            lCarro.Size = new Size(46, 15);
            lCarro.TabIndex = 19;
            lCarro.Text = "CARRO";
            lCarro.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lEquipe
            // 
            lEquipe.AutoSize = true;
            lEquipe.Location = new Point(212, 80);
            lEquipe.Name = "lEquipe";
            lEquipe.Size = new Size(46, 15);
            lEquipe.TabIndex = 17;
            lEquipe.Text = "EQUIPE";
            lEquipe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // UmENU
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            Controls.Add(cbPiloto);
            Controls.Add(cbEquipe);
            Controls.Add(bLimpar);
            Controls.Add(bImportar);
            Controls.Add(bAcao);
            Controls.Add(bAddInfo);
            Controls.Add(cbCarro);
            Controls.Add(label1);
            Controls.Add(lCarro);
            Controls.Add(lEquipe);
            Name = "UmENU";
            Size = new Size(462, 294);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public ComboBox cbPiloto;
        public ComboBox cbEquipe;
        public Button bLimpar;
        public Button bImportar;
        public Button bAcao;
        public Button bAddInfo;
        public ComboBox cbCarro;
        private Label label1;
        private Label lCarro;
        private Label lEquipe;
    }
}
