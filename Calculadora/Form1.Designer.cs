namespace Calculadora
{
    partial class Form1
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
            txtVisor = new TextBox();
            btnNumero7 = new Button();
            btnNumero8 = new Button();
            btnNumero9 = new Button();
            btnDivisao = new Button();
            btnRaiz = new Button();
            btnPotencia = new Button();
            btnMultiplicacao = new Button();
            btnNumero6 = new Button();
            btnNumero5 = new Button();
            btnNumero4 = new Button();
            btnLimpar = new Button();
            btnSubtracao = new Button();
            btnNumero3 = new Button();
            btnNumero2 = new Button();
            btnNumero1 = new Button();
            btnIgual = new Button();
            btnSoma = new Button();
            btnVirgula = new Button();
            btnNumero0 = new Button();
            menuStrip1 = new MenuStrip();
            ajudaToolStripMenuItem = new ToolStripMenuItem();
            sobreToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtVisor
            // 
            txtVisor.BackColor = SystemColors.ControlLightLight;
            txtVisor.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            txtVisor.Location = new Point(12, 38);
            txtVisor.Name = "txtVisor";
            txtVisor.ReadOnly = true;
            txtVisor.Size = new Size(348, 50);
            txtVisor.TabIndex = 0;
            txtVisor.TextAlign = HorizontalAlignment.Right;
            // 
            // btnNumero7
            // 
            btnNumero7.BackColor = SystemColors.WindowText;
            btnNumero7.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnNumero7.ForeColor = SystemColors.ControlLightLight;
            btnNumero7.Location = new Point(12, 164);
            btnNumero7.Name = "btnNumero7";
            btnNumero7.Size = new Size(65, 55);
            btnNumero7.TabIndex = 1;
            btnNumero7.Text = "7";
            btnNumero7.UseVisualStyleBackColor = false;
            btnNumero7.Click += btnNumero_Click;
            // 
            // btnNumero8
            // 
            btnNumero8.BackColor = SystemColors.WindowText;
            btnNumero8.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnNumero8.ForeColor = SystemColors.ControlLightLight;
            btnNumero8.Location = new Point(83, 164);
            btnNumero8.Name = "btnNumero8";
            btnNumero8.Size = new Size(65, 55);
            btnNumero8.TabIndex = 2;
            btnNumero8.Text = "8";
            btnNumero8.UseVisualStyleBackColor = false;
            btnNumero8.Click += btnNumero_Click;
            // 
            // btnNumero9
            // 
            btnNumero9.BackColor = SystemColors.WindowText;
            btnNumero9.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnNumero9.ForeColor = SystemColors.ControlLightLight;
            btnNumero9.Location = new Point(154, 164);
            btnNumero9.Name = "btnNumero9";
            btnNumero9.Size = new Size(65, 55);
            btnNumero9.TabIndex = 3;
            btnNumero9.Text = "9";
            btnNumero9.UseVisualStyleBackColor = false;
            btnNumero9.Click += btnNumero_Click;
            // 
            // btnDivisao
            // 
            btnDivisao.BackColor = SystemColors.WindowText;
            btnDivisao.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnDivisao.ForeColor = SystemColors.ControlLightLight;
            btnDivisao.Location = new Point(154, 103);
            btnDivisao.Name = "btnDivisao";
            btnDivisao.Size = new Size(65, 55);
            btnDivisao.TabIndex = 4;
            btnDivisao.Text = "/";
            btnDivisao.UseVisualStyleBackColor = false;
            btnDivisao.Click += btnOperacao_Click;
            // 
            // btnRaiz
            // 
            btnRaiz.BackColor = SystemColors.WindowText;
            btnRaiz.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnRaiz.ForeColor = SystemColors.ControlLightLight;
            btnRaiz.Location = new Point(83, 103);
            btnRaiz.Name = "btnRaiz";
            btnRaiz.Size = new Size(65, 55);
            btnRaiz.TabIndex = 5;
            btnRaiz.Text = "√";
            btnRaiz.UseVisualStyleBackColor = false;
            btnRaiz.Click += btnRaiz_Click;
            // 
            // btnPotencia
            // 
            btnPotencia.BackColor = SystemColors.WindowText;
            btnPotencia.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnPotencia.ForeColor = SystemColors.ControlLightLight;
            btnPotencia.Location = new Point(12, 349);
            btnPotencia.Name = "btnPotencia";
            btnPotencia.Size = new Size(65, 55);
            btnPotencia.TabIndex = 10;
            btnPotencia.Text = "x^y";
            btnPotencia.UseVisualStyleBackColor = false;
            btnPotencia.Click += btnOperacao_Click;
            // 
            // btnMultiplicacao
            // 
            btnMultiplicacao.BackColor = SystemColors.WindowText;
            btnMultiplicacao.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnMultiplicacao.ForeColor = SystemColors.ControlLightLight;
            btnMultiplicacao.Location = new Point(225, 164);
            btnMultiplicacao.Name = "btnMultiplicacao";
            btnMultiplicacao.Size = new Size(65, 55);
            btnMultiplicacao.TabIndex = 9;
            btnMultiplicacao.Text = "x";
            btnMultiplicacao.UseVisualStyleBackColor = false;
            btnMultiplicacao.Click += btnOperacao_Click;
            // 
            // btnNumero6
            // 
            btnNumero6.BackColor = SystemColors.WindowText;
            btnNumero6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnNumero6.ForeColor = SystemColors.ControlLightLight;
            btnNumero6.Location = new Point(154, 225);
            btnNumero6.Name = "btnNumero6";
            btnNumero6.Size = new Size(65, 55);
            btnNumero6.TabIndex = 8;
            btnNumero6.Text = "6";
            btnNumero6.UseVisualStyleBackColor = false;
            btnNumero6.Click += btnNumero_Click;
            // 
            // btnNumero5
            // 
            btnNumero5.BackColor = SystemColors.WindowText;
            btnNumero5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnNumero5.ForeColor = SystemColors.ControlLightLight;
            btnNumero5.Location = new Point(83, 225);
            btnNumero5.Name = "btnNumero5";
            btnNumero5.Size = new Size(65, 55);
            btnNumero5.TabIndex = 7;
            btnNumero5.Text = "5";
            btnNumero5.UseVisualStyleBackColor = false;
            btnNumero5.Click += btnNumero_Click;
            // 
            // btnNumero4
            // 
            btnNumero4.BackColor = SystemColors.WindowText;
            btnNumero4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnNumero4.ForeColor = SystemColors.ControlLightLight;
            btnNumero4.Location = new Point(12, 225);
            btnNumero4.Name = "btnNumero4";
            btnNumero4.Size = new Size(65, 55);
            btnNumero4.TabIndex = 6;
            btnNumero4.Text = "4";
            btnNumero4.UseVisualStyleBackColor = false;
            btnNumero4.Click += btnNumero_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = SystemColors.WindowText;
            btnLimpar.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnLimpar.ForeColor = SystemColors.ControlLightLight;
            btnLimpar.Location = new Point(12, 103);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(65, 55);
            btnLimpar.TabIndex = 15;
            btnLimpar.Text = "C";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnSubtracao
            // 
            btnSubtracao.BackColor = SystemColors.WindowText;
            btnSubtracao.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnSubtracao.ForeColor = SystemColors.ControlLightLight;
            btnSubtracao.Location = new Point(225, 225);
            btnSubtracao.Name = "btnSubtracao";
            btnSubtracao.Size = new Size(65, 55);
            btnSubtracao.TabIndex = 14;
            btnSubtracao.Text = "-";
            btnSubtracao.UseVisualStyleBackColor = false;
            btnSubtracao.Click += btnOperacao_Click;
            // 
            // btnNumero3
            // 
            btnNumero3.BackColor = SystemColors.WindowText;
            btnNumero3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnNumero3.ForeColor = SystemColors.ControlLightLight;
            btnNumero3.Location = new Point(154, 288);
            btnNumero3.Name = "btnNumero3";
            btnNumero3.Size = new Size(65, 55);
            btnNumero3.TabIndex = 13;
            btnNumero3.Text = "3";
            btnNumero3.UseVisualStyleBackColor = false;
            btnNumero3.Click += btnNumero_Click;
            // 
            // btnNumero2
            // 
            btnNumero2.BackColor = SystemColors.WindowText;
            btnNumero2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnNumero2.ForeColor = SystemColors.ControlLightLight;
            btnNumero2.Location = new Point(83, 288);
            btnNumero2.Name = "btnNumero2";
            btnNumero2.Size = new Size(65, 55);
            btnNumero2.TabIndex = 12;
            btnNumero2.Text = "2";
            btnNumero2.UseVisualStyleBackColor = false;
            btnNumero2.Click += btnNumero_Click;
            // 
            // btnNumero1
            // 
            btnNumero1.BackColor = SystemColors.WindowText;
            btnNumero1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnNumero1.ForeColor = SystemColors.ControlLightLight;
            btnNumero1.Location = new Point(12, 288);
            btnNumero1.Name = "btnNumero1";
            btnNumero1.Size = new Size(65, 55);
            btnNumero1.TabIndex = 11;
            btnNumero1.Text = "1";
            btnNumero1.UseVisualStyleBackColor = false;
            btnNumero1.Click += btnNumero_Click;
            // 
            // btnIgual
            // 
            btnIgual.BackColor = SystemColors.WindowText;
            btnIgual.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnIgual.ForeColor = SystemColors.ControlLightLight;
            btnIgual.Location = new Point(225, 349);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(65, 55);
            btnIgual.TabIndex = 20;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = false;
            btnIgual.Click += btnIgual_Click;
            // 
            // btnSoma
            // 
            btnSoma.BackColor = SystemColors.WindowText;
            btnSoma.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnSoma.ForeColor = SystemColors.ControlLightLight;
            btnSoma.Location = new Point(225, 288);
            btnSoma.Name = "btnSoma";
            btnSoma.Size = new Size(65, 55);
            btnSoma.TabIndex = 19;
            btnSoma.Text = "+";
            btnSoma.UseVisualStyleBackColor = false;
            btnSoma.Click += btnOperacao_Click;
            // 
            // btnVirgula
            // 
            btnVirgula.BackColor = SystemColors.WindowText;
            btnVirgula.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnVirgula.ForeColor = SystemColors.ControlLightLight;
            btnVirgula.Location = new Point(154, 349);
            btnVirgula.Name = "btnVirgula";
            btnVirgula.Size = new Size(65, 55);
            btnVirgula.TabIndex = 18;
            btnVirgula.Text = ",";
            btnVirgula.UseVisualStyleBackColor = false;
            btnVirgula.Click += btnNumero_Click;
            // 
            // btnNumero0
            // 
            btnNumero0.BackColor = SystemColors.WindowText;
            btnNumero0.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnNumero0.ForeColor = SystemColors.ControlLightLight;
            btnNumero0.Location = new Point(83, 349);
            btnNumero0.Name = "btnNumero0";
            btnNumero0.Size = new Size(65, 55);
            btnNumero0.TabIndex = 16;
            btnNumero0.Text = "0";
            btnNumero0.UseVisualStyleBackColor = false;
            btnNumero0.Click += btnNumero_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { ajudaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(818, 24);
            menuStrip1.TabIndex = 21;
            menuStrip1.Text = "menuStrip1";
            // 
            // ajudaToolStripMenuItem
            // 
            ajudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sobreToolStripMenuItem });
            ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            ajudaToolStripMenuItem.Size = new Size(50, 20);
            ajudaToolStripMenuItem.Text = "Ajuda";
            // 
            // sobreToolStripMenuItem
            // 
            sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            sobreToolStripMenuItem.Size = new Size(104, 22);
            sobreToolStripMenuItem.Text = "Sobre";
            sobreToolStripMenuItem.Click += sobreToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.WindowFrame;
            ClientSize = new Size(818, 440);
            Controls.Add(btnIgual);
            Controls.Add(btnSoma);
            Controls.Add(btnVirgula);
            Controls.Add(btnNumero0);
            Controls.Add(btnLimpar);
            Controls.Add(btnSubtracao);
            Controls.Add(btnNumero3);
            Controls.Add(btnNumero2);
            Controls.Add(btnNumero1);
            Controls.Add(btnPotencia);
            Controls.Add(btnMultiplicacao);
            Controls.Add(btnNumero6);
            Controls.Add(btnNumero5);
            Controls.Add(btnNumero4);
            Controls.Add(btnRaiz);
            Controls.Add(btnDivisao);
            Controls.Add(btnNumero9);
            Controls.Add(btnNumero8);
            Controls.Add(btnNumero7);
            Controls.Add(txtVisor);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculadora";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtVisor;
        private System.Windows.Forms.Button btnNumero7;
        private System.Windows.Forms.Button btnNumero8;
        private System.Windows.Forms.Button btnNumero9;
        private System.Windows.Forms.Button btnDivisao;
        private System.Windows.Forms.Button btnRaiz;
        private System.Windows.Forms.Button btnPotencia;
        private System.Windows.Forms.Button btnMultiplicacao;
        private System.Windows.Forms.Button btnNumero6;
        private System.Windows.Forms.Button btnNumero5;
        private System.Windows.Forms.Button btnNumero4;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnSubtracao;
        private System.Windows.Forms.Button btnNumero3;
        private System.Windows.Forms.Button btnNumero2;
        private System.Windows.Forms.Button btnNumero1;
        private System.Windows.Forms.Button btnIgual;
        private System.Windows.Forms.Button btnSoma;
        private System.Windows.Forms.Button btnVirgula;
        private System.Windows.Forms.Button btnNumero0;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ajudaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sobreToolStripMenuItem;
    }
}