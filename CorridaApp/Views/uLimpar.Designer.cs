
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
            bDelNo = new Button();
            bDelOk = new Button();
            lDel = new Label();
            SuspendLayout();
            // 
            // bDelNo
            // 
            bDelNo.BackColor = Color.LightSkyBlue;
            bDelNo.Location = new Point(239, 150);
            bDelNo.Name = "bDelNo";
            bDelNo.Size = new Size(65, 32);
            bDelNo.TabIndex = 4;
            bDelNo.Text = "NÃO";
            bDelNo.UseVisualStyleBackColor = false;
            // 
            // bDelOk
            // 
            bDelOk.BackColor = Color.LightSkyBlue;
            bDelOk.Location = new Point(147, 150);
            bDelOk.Name = "bDelOk";
            bDelOk.Size = new Size(65, 32);
            bDelOk.TabIndex = 3;
            bDelOk.Text = "SIM";
            bDelOk.UseVisualStyleBackColor = false;
            bDelOk.Click += bDelOk_Click;
            // 
            // lDel
            // 
            lDel.Location = new Point(0, 0);
            lDel.Name = "lDel";
            lDel.Size = new Size(462, 139);
            lDel.TabIndex = 2;
            lDel.Text = "DESEJA REALMENTE LIMPAR TODOS OS DADOS?";
            lDel.TextAlign = ContentAlignment.BottomCenter;
            // 
            // uLimpar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            Controls.Add(bDelNo);
            Controls.Add(bDelOk);
            Controls.Add(lDel);
            Name = "uLimpar";
            Size = new Size(462, 294);
            ResumeLayout(false);
        }

        private void bDelOk_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Button bDelNo;
        private Button bDelOk;
        private Label lDel;
    }
}
