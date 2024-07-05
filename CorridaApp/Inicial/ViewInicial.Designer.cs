namespace CorridaApp
{
    partial class ViewInicial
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
            uNovo1 = new Views.uNovo();
            uLimpar1 = new Views.uLimpar();
            umenu1 = new Views.UmENU();
            SuspendLayout();
            // 
            // uNovo1
            // 
            uNovo1.BackColor = Color.LightSkyBlue;
            uNovo1.Location = new Point(-1, 0);
            uNovo1.Name = "uNovo1";
            uNovo1.Size = new Size(462, 294);
            uNovo1.TabIndex = 0;
            // 
            // uLimpar1
            // 
            uLimpar1.BackColor = Color.Azure;
            uLimpar1.Location = new Point(-1, 0);
            uLimpar1.Name = "uLimpar1";
            uLimpar1.Size = new Size(462, 294);
            uLimpar1.TabIndex = 1;
            // 
            // umenu1
            // 
            umenu1.BackColor = Color.Azure;
            umenu1.Location = new Point(-1, 0);
            umenu1.Name = "umenu1";
            umenu1.Size = new Size(462, 294);
            umenu1.TabIndex = 2;
            // 
            // Inicial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 294);
            Controls.Add(umenu1);
            Controls.Add(uLimpar1);
            Controls.Add(uNovo1);
            Name = "Inicial";
            Text = "Inicial";
            ResumeLayout(false);
        }

        #endregion

        private Views.uNovo uNovo1;
        private Views.uLimpar uLimpar1;
        private Views.UmENU umenu1;
    }
}