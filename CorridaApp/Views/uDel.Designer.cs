namespace CorridaApp.Views
{
    partial class uDel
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
            bDelNo = new Button();
            bDelOk = new Button();
            lDel = new Label();
            txtDel = new TextBox();
            SuspendLayout();
            // 
            // bDelNo
            // 
            bDelNo.BackColor = Color.LightSkyBlue;
            bDelNo.Location = new Point(245, 156);
            bDelNo.Name = "bDelNo";
            bDelNo.Size = new Size(93, 32);
            bDelNo.TabIndex = 7;
            bDelNo.Text = "VOLTAR";
            bDelNo.UseVisualStyleBackColor = false;
            // 
            // bDelOk
            // 
            bDelOk.BackColor = Color.LightSkyBlue;
            bDelOk.Location = new Point(120, 156);
            bDelOk.Name = "bDelOk";
            bDelOk.Size = new Size(93, 32);
            bDelOk.TabIndex = 6;
            bDelOk.Text = "CONFIRMAR";
            bDelOk.UseVisualStyleBackColor = false;
            // 
            // lDel
            // 
            lDel.Location = new Point(-3, 0);
            lDel.Name = "lDel";
            lDel.Size = new Size(462, 124);
            lDel.TabIndex = 5;
            lDel.Text = "DESEJA REALMENTE EXCLUIR X Y?";
            lDel.TextAlign = ContentAlignment.BottomCenter;
            // 
            // txtDel
            // 
            txtDel.Location = new Point(120, 127);
            txtDel.Name = "txtDel";
            txtDel.Size = new Size(218, 23);
            txtDel.TabIndex = 8;
            // 
            // uDel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            Controls.Add(txtDel);
            Controls.Add(bDelNo);
            Controls.Add(bDelOk);
            Controls.Add(lDel);
            Name = "uDel";
            Size = new Size(462, 294);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bDelNo;
        private Button bDelOk;
        private Label lDel;
        private TextBox txtDel;
    }
}
