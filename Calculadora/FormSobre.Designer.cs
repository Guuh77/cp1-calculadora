namespace Calculadora
{
    partial class FormSobre
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            labelTitulo = new Label();
            labelIntegrantes = new Label();
            labelNomes = new Label();
            labelDescricao = new Label();
            linkLabelGitHub = new LinkLabel();
            SuspendLayout();
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            labelTitulo.Location = new Point(33, 22);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(226, 30);
            labelTitulo.TabIndex = 0;
            labelTitulo.Text = "Calculadora Científica";
            // 
            // labelIntegrantes
            // 
            labelIntegrantes.AutoSize = true;
            labelIntegrantes.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelIntegrantes.Location = new Point(33, 76);
            labelIntegrantes.Name = "labelIntegrantes";
            labelIntegrantes.Size = new Size(94, 21);
            labelIntegrantes.TabIndex = 1;
            labelIntegrantes.Text = "Integrante:";
            // 
            // labelNomes
            // 
            labelNomes.AutoSize = true;
            labelNomes.Font = new Font("Segoe UI", 9.75F);
            labelNomes.Location = new Point(33, 108);
            labelNomes.Name = "labelNomes";
            labelNomes.Size = new Size(206, 17);
            labelNomes.TabIndex = 2;
            labelNomes.Text = "Gustavo Alves Ramos RM: 561055";
            // 
            // labelDescricao
            // 
            labelDescricao.AutoSize = true;
            labelDescricao.Font = new Font("Segoe UI", 9F);
            labelDescricao.Location = new Point(33, 174);
            labelDescricao.Name = "labelDescricao";
            labelDescricao.Size = new Size(380, 15);
            labelDescricao.TabIndex = 3;
            labelDescricao.Text = "trabalho desenvolvido para a disciplina de programação em C# e .NET.";
            // 
            // linkLabelGitHub
            // 
            linkLabelGitHub.AutoSize = true;
            linkLabelGitHub.Location = new Point(33, 231);
            linkLabelGitHub.Name = "linkLabelGitHub";
            linkLabelGitHub.Size = new Size(245, 15);
            linkLabelGitHub.TabIndex = 4;
            linkLabelGitHub.TabStop = true;
            linkLabelGitHub.Text = "https://github.com/Guuh77/cp1-calculadora";
            // 
            // FormSobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(596, 307);
            Controls.Add(linkLabelGitHub);
            Controls.Add(labelDescricao);
            Controls.Add(labelNomes);
            Controls.Add(labelIntegrantes);
            Controls.Add(labelTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSobre";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sobre o Projeto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelTitulo;
        private System.Windows.Forms.Label labelIntegrantes;
        private System.Windows.Forms.Label labelNomes;
        private System.Windows.Forms.Label labelDescricao;
        private System.Windows.Forms.LinkLabel linkLabelGitHub;
    }
}