namespace CorridaApp.Views
{
	partial class uLimpar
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
            lDel = new Label();
            bDelOk = new Button();
            bDelNo = new Button();
            SuspendLayout();
            // 
            // lDel
            // 
            lDel.Location = new Point(0, 0);
            lDel.Name = "lDel";
            lDel.Size = new Size(462, 139);
            lDel.TabIndex = 0;
            lDel.Text = "DESEJA REALMENTE LIMPAR TODOS OS DADOS?";
            lDel.TextAlign = ContentAlignment.BottomCenter;
            // 
            // bDelOk
            // 
            bDelOk.BackColor = Color.LightSkyBlue;
            bDelOk.Location = new Point(147, 150);
            bDelOk.Name = "bDelOk";
            bDelOk.Size = new Size(65, 32);
            bDelOk.TabIndex = 1;
            bDelOk.Text = "SIM";
            bDelOk.UseVisualStyleBackColor = false;
            // 
            // bDelNo
            // 
            bDelNo.BackColor = Color.LightSkyBlue;
            bDelNo.Location = new Point(239, 150);
            bDelNo.Name = "bDelNo";
            bDelNo.Size = new Size(65, 32);
            bDelNo.TabIndex = 1;
            bDelNo.Text = "NÃO";
            bDelNo.UseVisualStyleBackColor = false;
            // 
            // Limpar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            Controls.Add(bDelNo);
            Controls.Add(bDelOk);
            Controls.Add(lDel);
            Name = "Limpar";
            Size = new Size(462, 294);
            ResumeLayout(false);
        }

        #endregion

        private Label lDel;
		private Button bDelOk;
		private Button bDelNo;
	}
}
