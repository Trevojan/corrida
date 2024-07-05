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
            comboBox3 = new ComboBox();
            comboBox2 = new ComboBox();
            bLimpar = new Button();
            bImportar = new Button();
            bAcao = new Button();
            bAddInfo = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            lCarro = new Label();
            lEquipe = new Label();
            SuspendLayout();
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(156, 186);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(152, 23);
            comboBox3.TabIndex = 26;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(156, 98);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(152, 23);
            comboBox2.TabIndex = 25;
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
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(156, 142);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(152, 23);
            comboBox1.TabIndex = 20;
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
            Name = "UmENU";
            Size = new Size(462, 294);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox3;
        private ComboBox comboBox2;
        private Button bLimpar;
        private Button bImportar;
        private Button bAcao;
        private Button bAddInfo;
        private ComboBox comboBox1;
        private Label label1;
        private Label lCarro;
        private Label lEquipe;
    }
}
