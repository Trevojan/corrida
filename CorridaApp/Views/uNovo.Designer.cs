
namespace CorridaApp.Views
{
    partial class uNovo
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
            tabPrincipal = new TabControl();
            tabpEquipes = new TabPage();
            txtEquipe = new TextBox();
            bDelEquipe = new Button();
            bAddEquipe = new Button();
            bEditEquipe = new Button();
            listEquipes = new ListBox();
            tabpCarros = new TabPage();
            txtCarro = new TextBox();
            bDelCarro = new Button();
            bAddCarro = new Button();
            bEditCarro = new Button();
            listCarros = new ListBox();
            tabpPilotos = new TabPage();
            txtPiloto = new TextBox();
            bDelPiloto = new Button();
            bAddPiloto = new Button();
            bEditPiloto = new Button();
            listPilotos = new ListBox();
            bImportar = new Button();
            tabPrincipal.SuspendLayout();
            tabpEquipes.SuspendLayout();
            tabpCarros.SuspendLayout();
            tabpPilotos.SuspendLayout();
            SuspendLayout();
            // 
            // tabPrincipal
            // 
            tabPrincipal.Controls.Add(tabpEquipes);
            tabPrincipal.Controls.Add(tabpCarros);
            tabPrincipal.Controls.Add(tabpPilotos);
            tabPrincipal.Location = new Point(69, 22);
            tabPrincipal.Name = "tabPrincipal";
            tabPrincipal.SelectedIndex = 0;
            tabPrincipal.Size = new Size(324, 250);
            tabPrincipal.TabIndex = 8;
            // 
            // tabpEquipes
            // 
            tabpEquipes.BackColor = Color.Azure;
            tabpEquipes.Controls.Add(txtEquipe);
            tabpEquipes.Controls.Add(bDelEquipe);
            tabpEquipes.Controls.Add(bAddEquipe);
            tabpEquipes.Controls.Add(bEditEquipe);
            tabpEquipes.Controls.Add(listEquipes);
            tabpEquipes.Location = new Point(4, 24);
            tabpEquipes.Name = "tabpEquipes";
            tabpEquipes.Padding = new Padding(3);
            tabpEquipes.Size = new Size(316, 222);
            tabpEquipes.TabIndex = 0;
            tabpEquipes.Text = "Equipes";
            // 
            // txtEquipe
            // 
            txtEquipe.Location = new Point(4, 5);
            txtEquipe.Name = "txtEquipe";
            txtEquipe.Size = new Size(218, 23);
            txtEquipe.TabIndex = 5;
            // 
            // bDelEquipe
            // 
            bDelEquipe.BackColor = Color.LightSkyBlue;
            bDelEquipe.Location = new Point(228, 63);
            bDelEquipe.Name = "bDelEquipe";
            bDelEquipe.Size = new Size(85, 23);
            bDelEquipe.TabIndex = 9;
            bDelEquipe.Text = "Excluir";
            bDelEquipe.UseVisualStyleBackColor = false;
            // 
            // bAddEquipe
            // 
            bAddEquipe.BackColor = Color.LightSkyBlue;
            bAddEquipe.Location = new Point(228, 5);
            bAddEquipe.Name = "bAddEquipe";
            bAddEquipe.Size = new Size(85, 23);
            bAddEquipe.TabIndex = 6;
            bAddEquipe.Text = "Adicionar";
            bAddEquipe.UseVisualStyleBackColor = false;
            // 
            // bEditEquipe
            // 
            bEditEquipe.BackColor = Color.LightSkyBlue;
            bEditEquipe.Location = new Point(228, 34);
            bEditEquipe.Name = "bEditEquipe";
            bEditEquipe.Size = new Size(85, 23);
            bEditEquipe.TabIndex = 8;
            bEditEquipe.Text = "Alterar";
            bEditEquipe.UseVisualStyleBackColor = false;
            // 
            // listEquipes
            // 
            listEquipes.FormattingEnabled = true;
            listEquipes.ItemHeight = 15;
            listEquipes.Location = new Point(4, 34);
            listEquipes.Name = "listEquipes";
            listEquipes.Size = new Size(218, 184);
            listEquipes.TabIndex = 7;
            // 
            // tabpCarros
            // 
            tabpCarros.BackColor = Color.Azure;
            tabpCarros.Controls.Add(txtCarro);
            tabpCarros.Controls.Add(bDelCarro);
            tabpCarros.Controls.Add(bAddCarro);
            tabpCarros.Controls.Add(bEditCarro);
            tabpCarros.Controls.Add(listCarros);
            tabpCarros.Location = new Point(4, 24);
            tabpCarros.Name = "tabpCarros";
            tabpCarros.Padding = new Padding(3);
            tabpCarros.Size = new Size(316, 222);
            tabpCarros.TabIndex = 1;
            tabpCarros.Text = "Carros";
            // 
            // txtCarro
            // 
            txtCarro.Location = new Point(4, 5);
            txtCarro.Name = "txtCarro";
            txtCarro.Size = new Size(218, 23);
            txtCarro.TabIndex = 5;
            // 
            // bDelCarro
            // 
            bDelCarro.BackColor = Color.LightSkyBlue;
            bDelCarro.Location = new Point(228, 63);
            bDelCarro.Name = "bDelCarro";
            bDelCarro.Size = new Size(85, 23);
            bDelCarro.TabIndex = 9;
            bDelCarro.Text = "Excluir";
            bDelCarro.UseVisualStyleBackColor = false;
            // 
            // bAddCarro
            // 
            bAddCarro.BackColor = Color.LightSkyBlue;
            bAddCarro.Location = new Point(228, 5);
            bAddCarro.Name = "bAddCarro";
            bAddCarro.Size = new Size(85, 23);
            bAddCarro.TabIndex = 6;
            bAddCarro.Text = "Adicionar";
            bAddCarro.UseVisualStyleBackColor = false;
            // 
            // bEditCarro
            // 
            bEditCarro.BackColor = Color.LightSkyBlue;
            bEditCarro.Location = new Point(228, 34);
            bEditCarro.Name = "bEditCarro";
            bEditCarro.Size = new Size(85, 23);
            bEditCarro.TabIndex = 8;
            bEditCarro.Text = "Alterar";
            bEditCarro.UseVisualStyleBackColor = false;
            // 
            // listCarros
            // 
            listCarros.FormattingEnabled = true;
            listCarros.ItemHeight = 15;
            listCarros.Location = new Point(4, 34);
            listCarros.Name = "listCarros";
            listCarros.Size = new Size(218, 184);
            listCarros.TabIndex = 7;
            // 
            // tabpPilotos
            // 
            tabpPilotos.BackColor = Color.Azure;
            tabpPilotos.Controls.Add(txtPiloto);
            tabpPilotos.Controls.Add(bDelPiloto);
            tabpPilotos.Controls.Add(bAddPiloto);
            tabpPilotos.Controls.Add(bEditPiloto);
            tabpPilotos.Controls.Add(listPilotos);
            tabpPilotos.Location = new Point(4, 24);
            tabpPilotos.Name = "tabpPilotos";
            tabpPilotos.Padding = new Padding(3);
            tabpPilotos.Size = new Size(316, 222);
            tabpPilotos.TabIndex = 2;
            tabpPilotos.Text = "Pilotos";
            // 
            // txtPiloto
            // 
            txtPiloto.Location = new Point(4, 5);
            txtPiloto.Name = "txtPiloto";
            txtPiloto.Size = new Size(218, 23);
            txtPiloto.TabIndex = 0;
            // 
            // bDelPiloto
            // 
            bDelPiloto.BackColor = Color.LightSkyBlue;
            bDelPiloto.Location = new Point(228, 63);
            bDelPiloto.Name = "bDelPiloto";
            bDelPiloto.Size = new Size(85, 23);
            bDelPiloto.TabIndex = 4;
            bDelPiloto.Text = "Excluir";
            bDelPiloto.UseVisualStyleBackColor = false;
            // 
            // bAddPiloto
            // 
            bAddPiloto.BackColor = Color.LightSkyBlue;
            bAddPiloto.Location = new Point(228, 5);
            bAddPiloto.Name = "bAddPiloto";
            bAddPiloto.Size = new Size(85, 23);
            bAddPiloto.TabIndex = 1;
            bAddPiloto.Text = "Adicionar";
            bAddPiloto.UseVisualStyleBackColor = false;
            // 
            // bEditPiloto
            // 
            bEditPiloto.BackColor = Color.LightSkyBlue;
            bEditPiloto.Location = new Point(228, 34);
            bEditPiloto.Name = "bEditPiloto";
            bEditPiloto.Size = new Size(85, 23);
            bEditPiloto.TabIndex = 3;
            bEditPiloto.Text = "Alterar";
            bEditPiloto.UseVisualStyleBackColor = false;
            // 
            // listPilotos
            // 
            listPilotos.FormattingEnabled = true;
            listPilotos.ItemHeight = 15;
            listPilotos.Location = new Point(4, 34);
            listPilotos.Name = "listPilotos";
            listPilotos.Size = new Size(218, 184);
            listPilotos.TabIndex = 2;
            // 
            // bImportar
            // 
            bImportar.BackColor = Color.White;
            bImportar.Location = new Point(425, 3);
            bImportar.Name = "bImportar";
            bImportar.Size = new Size(34, 34);
            bImportar.TabIndex = 23;
            bImportar.Text = ">";
            bImportar.UseVisualStyleBackColor = false;
            // 
            // uNovo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSkyBlue;
            Controls.Add(bImportar);
            Controls.Add(tabPrincipal);
            Name = "uNovo";
            Size = new Size(462, 294);
            tabPrincipal.ResumeLayout(false);
            tabpEquipes.ResumeLayout(false);
            tabpEquipes.PerformLayout();
            tabpCarros.ResumeLayout(false);
            tabpCarros.PerformLayout();
            tabpPilotos.ResumeLayout(false);
            tabpPilotos.PerformLayout();
            ResumeLayout(false);
        }

        private void bEditEquipe_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void bAddEquipe_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void bDelEquipe_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private TabControl tabPrincipal;
        private TabPage tabpEquipes;
        public ListBox listEquipes;
        private TabPage tabpCarros;
        public ListBox listCarros;
        private TabPage tabpPilotos;
        public ListBox listPilotos;
        private Button bImportar;
        public TextBox txtEquipe;
        public TextBox txtCarro;
        public TextBox txtPiloto;
        public Button bDelEquipe;
        public Button bEditEquipe;
        public Button bDelCarro;
        public Button bAddCarro;
        public Button bEditCarro;
        public Button bDelPiloto;
        public Button bAddPiloto;
        public Button bEditPiloto;
        public Button bAddEquipe;
    }
}
