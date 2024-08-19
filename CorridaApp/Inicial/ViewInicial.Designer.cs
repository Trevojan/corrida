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
            uNovo = new Views.uNovo();
            uLimpar = new Views.uLimpar();
            uMenu = new Views.UmENU();
            SuspendLayout();
            // 
            // uNovo
            // 
            uNovo.BackColor = Color.LightSkyBlue;
            uNovo.Location = new Point(-1, 0);
            uNovo.Name = "uNovo";
            uNovo.Size = new Size(462, 294);
            uNovo.TabIndex = 0;
            // 
            // uLimpar
            // 
            uLimpar.BackColor = Color.Azure;
            uLimpar.Location = new Point(-1, 0);
            uLimpar.Name = "uLimpar";
            uLimpar.Size = new Size(462, 294);
            uLimpar.TabIndex = 1;
            // 
            // uMenu
            // 
            uMenu.BackColor = Color.Azure;
            uMenu.Location = new Point(-1, 0);
            uMenu.Name = "uMenu";
            uMenu.Size = new Size(462, 294);
            uMenu.TabIndex = 2;
            // 
            // ViewInicial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 294);
            Controls.Add(uNovo);
            Controls.Add(uMenu);
            Controls.Add(uLimpar);
            Name = "ViewInicial";
            Text = "Inicial";
            Load += ViewInicial_Load;
            ResumeLayout(false);
        }

        #endregion

        public Views.uNovo uNovo;
        public Views.uLimpar uLimpar;
        public Views.UmENU uMenu;
    }
}