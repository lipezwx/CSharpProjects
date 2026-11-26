namespace Projeto_Microcontrolador
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.cbMasculino = new System.Windows.Forms.CheckBox();
            this.cbFeminino = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblGender = new System.Windows.Forms.Label();
            this.tbNome = new System.Windows.Forms.TextBox();
            this.tbData = new System.Windows.Forms.TextBox();
            this.tbLogin = new System.Windows.Forms.TextBox();
            this.tbSenha = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblNivel = new System.Windows.Forms.Label();
            this.cbBasico = new System.Windows.Forms.CheckBox();
            this.cbAdmin = new System.Windows.Forms.CheckBox();
            this.pbUsuario = new System.Windows.Forms.PictureBox();
            this.lblFoto = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblCondicao = new System.Windows.Forms.Label();
            this.cbHabilitado = new System.Windows.Forms.CheckBox();
            this.cbDesabilitado = new System.Windows.Forms.CheckBox();
            this.lblSenha = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblData = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.btnCadastrar = new System.Windows.Forms.Button();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.btnDeletar = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.pbLogoSenai = new System.Windows.Forms.PictureBox();
            this.cbbUsuarios = new System.Windows.Forms.ComboBox();
            this.lblUsuarios = new System.Windows.Forms.Label();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbUsuario)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoSenai)).BeginInit();
            this.SuspendLayout();
            // 
            // cbMasculino
            // 
            this.cbMasculino.AutoSize = true;
            this.cbMasculino.ForeColor = System.Drawing.SystemColors.Control;
            this.cbMasculino.Location = new System.Drawing.Point(0, 30);
            this.cbMasculino.Name = "cbMasculino";
            this.cbMasculino.Size = new System.Drawing.Size(74, 17);
            this.cbMasculino.TabIndex = 0;
            this.cbMasculino.Text = "Masculino";
            this.cbMasculino.UseVisualStyleBackColor = true;
            this.cbMasculino.CheckedChanged += new System.EventHandler(this.cbMasculino_CheckedChanged);
            // 
            // cbFeminino
            // 
            this.cbFeminino.AutoSize = true;
            this.cbFeminino.ForeColor = System.Drawing.SystemColors.Control;
            this.cbFeminino.Location = new System.Drawing.Point(0, 65);
            this.cbFeminino.Name = "cbFeminino";
            this.cbFeminino.Size = new System.Drawing.Size(68, 17);
            this.cbFeminino.TabIndex = 1;
            this.cbFeminino.Text = "Feminino";
            this.cbFeminino.UseVisualStyleBackColor = true;
            this.cbFeminino.CheckedChanged += new System.EventHandler(this.cbFeminino_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblGender);
            this.panel1.Controls.Add(this.cbMasculino);
            this.panel1.Controls.Add(this.cbFeminino);
            this.panel1.Location = new System.Drawing.Point(55, 251);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 100);
            this.panel1.TabIndex = 2;
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.ForeColor = System.Drawing.SystemColors.Control;
            this.lblGender.Location = new System.Drawing.Point(3, 0);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(31, 13);
            this.lblGender.TabIndex = 2;
            this.lblGender.Text = "Sexo";
            // 
            // tbNome
            // 
            this.tbNome.Location = new System.Drawing.Point(73, 164);
            this.tbNome.Name = "tbNome";
            this.tbNome.Size = new System.Drawing.Size(100, 20);
            this.tbNome.TabIndex = 3;
            // 
            // tbData
            // 
            this.tbData.Location = new System.Drawing.Point(73, 214);
            this.tbData.Name = "tbData";
            this.tbData.Size = new System.Drawing.Size(100, 20);
            this.tbData.TabIndex = 4;
            // 
            // tbLogin
            // 
            this.tbLogin.Location = new System.Drawing.Point(581, 164);
            this.tbLogin.Name = "tbLogin";
            this.tbLogin.Size = new System.Drawing.Size(100, 20);
            this.tbLogin.TabIndex = 5;
            // 
            // tbSenha
            // 
            this.tbSenha.Location = new System.Drawing.Point(581, 214);
            this.tbSenha.Name = "tbSenha";
            this.tbSenha.Size = new System.Drawing.Size(100, 20);
            this.tbSenha.TabIndex = 6;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblNivel);
            this.panel2.Controls.Add(this.cbBasico);
            this.panel2.Controls.Add(this.cbAdmin);
            this.panel2.Location = new System.Drawing.Point(302, 134);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 100);
            this.panel2.TabIndex = 3;
            // 
            // lblNivel
            // 
            this.lblNivel.AutoSize = true;
            this.lblNivel.ForeColor = System.Drawing.SystemColors.Control;
            this.lblNivel.Location = new System.Drawing.Point(3, 0);
            this.lblNivel.Name = "lblNivel";
            this.lblNivel.Size = new System.Drawing.Size(33, 13);
            this.lblNivel.TabIndex = 2;
            this.lblNivel.Text = "Nível";
            // 
            // cbBasico
            // 
            this.cbBasico.AutoSize = true;
            this.cbBasico.ForeColor = System.Drawing.SystemColors.Control;
            this.cbBasico.Location = new System.Drawing.Point(3, 30);
            this.cbBasico.Name = "cbBasico";
            this.cbBasico.Size = new System.Drawing.Size(58, 17);
            this.cbBasico.TabIndex = 0;
            this.cbBasico.Text = "Básico";
            this.cbBasico.UseVisualStyleBackColor = true;
            this.cbBasico.CheckedChanged += new System.EventHandler(this.cbBasico_CheckedChanged);
            // 
            // cbAdmin
            // 
            this.cbAdmin.AutoSize = true;
            this.cbAdmin.ForeColor = System.Drawing.SystemColors.Control;
            this.cbAdmin.Location = new System.Drawing.Point(0, 65);
            this.cbAdmin.Name = "cbAdmin";
            this.cbAdmin.Size = new System.Drawing.Size(55, 17);
            this.cbAdmin.TabIndex = 1;
            this.cbAdmin.Text = "Admin";
            this.cbAdmin.UseVisualStyleBackColor = true;
            this.cbAdmin.CheckedChanged += new System.EventHandler(this.cbAdmin_CheckedChanged);
            // 
            // pbUsuario
            // 
            this.pbUsuario.Location = new System.Drawing.Point(334, 304);
            this.pbUsuario.Name = "pbUsuario";
            this.pbUsuario.Size = new System.Drawing.Size(119, 104);
            this.pbUsuario.TabIndex = 3;
            this.pbUsuario.TabStop = false;
            this.pbUsuario.Click += new System.EventHandler(this.pbUsuario_Click);
            // 
            // lblFoto
            // 
            this.lblFoto.AutoSize = true;
            this.lblFoto.ForeColor = System.Drawing.SystemColors.Control;
            this.lblFoto.Location = new System.Drawing.Point(331, 281);
            this.lblFoto.Name = "lblFoto";
            this.lblFoto.Size = new System.Drawing.Size(31, 13);
            this.lblFoto.TabIndex = 3;
            this.lblFoto.Text = "Foto:";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lblCondicao);
            this.panel3.Controls.Add(this.cbHabilitado);
            this.panel3.Controls.Add(this.cbDesabilitado);
            this.panel3.Location = new System.Drawing.Point(559, 28);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(200, 100);
            this.panel3.TabIndex = 4;
            // 
            // lblCondicao
            // 
            this.lblCondicao.AutoSize = true;
            this.lblCondicao.ForeColor = System.Drawing.SystemColors.Control;
            this.lblCondicao.Location = new System.Drawing.Point(3, 0);
            this.lblCondicao.Name = "lblCondicao";
            this.lblCondicao.Size = new System.Drawing.Size(52, 13);
            this.lblCondicao.TabIndex = 2;
            this.lblCondicao.Text = "Condição";
            // 
            // cbHabilitado
            // 
            this.cbHabilitado.AutoSize = true;
            this.cbHabilitado.ForeColor = System.Drawing.SystemColors.Control;
            this.cbHabilitado.Location = new System.Drawing.Point(3, 30);
            this.cbHabilitado.Name = "cbHabilitado";
            this.cbHabilitado.Size = new System.Drawing.Size(73, 17);
            this.cbHabilitado.TabIndex = 0;
            this.cbHabilitado.Text = "Habilitado";
            this.cbHabilitado.UseVisualStyleBackColor = true;
            this.cbHabilitado.CheckedChanged += new System.EventHandler(this.CbHabilitado_CheckChanged);
            // 
            // cbDesabilitado
            // 
            this.cbDesabilitado.AutoSize = true;
            this.cbDesabilitado.ForeColor = System.Drawing.SystemColors.Control;
            this.cbDesabilitado.Location = new System.Drawing.Point(0, 65);
            this.cbDesabilitado.Name = "cbDesabilitado";
            this.cbDesabilitado.Size = new System.Drawing.Size(84, 17);
            this.cbDesabilitado.TabIndex = 1;
            this.cbDesabilitado.Text = "Desabilitado";
            this.cbDesabilitado.UseVisualStyleBackColor = true;
            this.cbDesabilitado.CheckedChanged += new System.EventHandler(this.CbDesabilitado_CheckChanged);
            // 
            // lblSenha
            // 
            this.lblSenha.AutoSize = true;
            this.lblSenha.ForeColor = System.Drawing.SystemColors.Control;
            this.lblSenha.Location = new System.Drawing.Point(578, 198);
            this.lblSenha.Name = "lblSenha";
            this.lblSenha.Size = new System.Drawing.Size(38, 13);
            this.lblSenha.TabIndex = 3;
            this.lblSenha.Text = "Senha";
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.ForeColor = System.Drawing.SystemColors.Control;
            this.lblLogin.Location = new System.Drawing.Point(578, 147);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(33, 13);
            this.lblLogin.TabIndex = 4;
            this.lblLogin.Text = "Login";
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.ForeColor = System.Drawing.SystemColors.Control;
            this.lblData.Location = new System.Drawing.Point(70, 198);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(104, 13);
            this.lblData.TabIndex = 7;
            this.lblData.Text = "Data de Nascimento";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.ForeColor = System.Drawing.SystemColors.Control;
            this.lblNome.Location = new System.Drawing.Point(71, 147);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(35, 13);
            this.lblNome.TabIndex = 8;
            this.lblNome.Text = "Nome";
            // 
            // btnCadastrar
            // 
            this.btnCadastrar.Location = new System.Drawing.Point(581, 328);
            this.btnCadastrar.Name = "btnCadastrar";
            this.btnCadastrar.Size = new System.Drawing.Size(75, 23);
            this.btnCadastrar.TabIndex = 9;
            this.btnCadastrar.Text = "Cadastrar";
            this.btnCadastrar.UseVisualStyleBackColor = true;
            this.btnCadastrar.Click += new System.EventHandler(this.btnCadastrar_Click);
            // 
            // btnAtualizar
            // 
            this.btnAtualizar.Location = new System.Drawing.Point(662, 328);
            this.btnAtualizar.Name = "btnAtualizar";
            this.btnAtualizar.Size = new System.Drawing.Size(75, 23);
            this.btnAtualizar.TabIndex = 10;
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.UseVisualStyleBackColor = true;
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);
            // 
            // btnDeletar
            // 
            this.btnDeletar.Location = new System.Drawing.Point(581, 357);
            this.btnDeletar.Name = "btnDeletar";
            this.btnDeletar.Size = new System.Drawing.Size(75, 23);
            this.btnDeletar.TabIndex = 11;
            this.btnDeletar.Text = "Deletar";
            this.btnDeletar.UseVisualStyleBackColor = true;
            this.btnDeletar.Click += new System.EventHandler(this.btnDeletar_Click);
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(662, 357);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpar.TabIndex = 12;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // pbLogoSenai
            // 
            this.pbLogoSenai.Image = ((System.Drawing.Image)(resources.GetObject("pbLogoSenai.Image")));
            this.pbLogoSenai.Location = new System.Drawing.Point(12, 12);
            this.pbLogoSenai.Name = "pbLogoSenai";
            this.pbLogoSenai.Size = new System.Drawing.Size(214, 105);
            this.pbLogoSenai.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbLogoSenai.TabIndex = 3;
            this.pbLogoSenai.TabStop = false;
            // 
            // cbbUsuarios
            // 
            this.cbbUsuarios.FormattingEnabled = true;
            this.cbbUsuarios.Location = new System.Drawing.Point(332, 66);
            this.cbbUsuarios.Name = "cbbUsuarios";
            this.cbbUsuarios.Size = new System.Drawing.Size(121, 21);
            this.cbbUsuarios.TabIndex = 3;
            this.cbbUsuarios.SelectedIndexChanged += new System.EventHandler(this.cbbUsuarios_SelectedIndexChanged);
            // 
            // lblUsuarios
            // 
            this.lblUsuarios.AutoSize = true;
            this.lblUsuarios.ForeColor = System.Drawing.SystemColors.Control;
            this.lblUsuarios.Location = new System.Drawing.Point(331, 37);
            this.lblUsuarios.Name = "lblUsuarios";
            this.lblUsuarios.Size = new System.Drawing.Size(110, 13);
            this.lblUsuarios.TabIndex = 13;
            this.lblUsuarios.Text = "Usuários Cadastrados";
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(359, 275);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(124, 23);
            this.btnLoadImage.TabIndex = 14;
            this.btnLoadImage.Text = "Carregar imagem";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnReload
            // 
            this.btnReload.Location = new System.Drawing.Point(459, 66);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(24, 21);
            this.btnReload.TabIndex = 15;
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnLoadImage);
            this.Controls.Add(this.lblUsuarios);
            this.Controls.Add(this.cbbUsuarios);
            this.Controls.Add(this.pbLogoSenai);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnDeletar);
            this.Controls.Add(this.btnAtualizar);
            this.Controls.Add(this.btnCadastrar);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblData);
            this.Controls.Add(this.lblSenha);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.lblFoto);
            this.Controls.Add(this.pbUsuario);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.tbSenha);
            this.Controls.Add(this.tbLogin);
            this.Controls.Add(this.tbData);
            this.Controls.Add(this.tbNome);
            this.Controls.Add(this.panel1);
            this.Name = "Form4";
            this.Text = "Form4";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbUsuario)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoSenai)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox cbMasculino;
        private System.Windows.Forms.CheckBox cbFeminino;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.TextBox tbNome;
        private System.Windows.Forms.TextBox tbData;
        private System.Windows.Forms.TextBox tbLogin;
        private System.Windows.Forms.TextBox tbSenha;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblNivel;
        private System.Windows.Forms.CheckBox cbBasico;
        private System.Windows.Forms.CheckBox cbAdmin;
        private System.Windows.Forms.PictureBox pbUsuario;
        private System.Windows.Forms.Label lblFoto;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblCondicao;
        private System.Windows.Forms.CheckBox cbHabilitado;
        private System.Windows.Forms.CheckBox cbDesabilitado;
        private System.Windows.Forms.Label lblSenha;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Button btnCadastrar;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.Button btnDeletar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.PictureBox pbLogoSenai;
        private System.Windows.Forms.ComboBox cbbUsuarios;
        private System.Windows.Forms.Label lblUsuarios;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.Button btnReload;
    }
}