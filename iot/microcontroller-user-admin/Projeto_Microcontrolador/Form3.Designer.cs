namespace Projeto_Microcontrolador
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.btnAutenticar = new System.Windows.Forms.Button();
            this.tbLoginA = new System.Windows.Forms.TextBox();
            this.tbSenhaA = new System.Windows.Forms.TextBox();
            this.pbLogoSenai = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoSenai)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAutenticar
            // 
            this.btnAutenticar.Location = new System.Drawing.Point(324, 255);
            this.btnAutenticar.Name = "btnAutenticar";
            this.btnAutenticar.Size = new System.Drawing.Size(124, 43);
            this.btnAutenticar.TabIndex = 0;
            this.btnAutenticar.Text = "Autenticar";
            this.btnAutenticar.UseVisualStyleBackColor = true;
            this.btnAutenticar.Click += new System.EventHandler(this.btnAutenticar_Click);
            // 
            // tbLoginA
            // 
            this.tbLoginA.Location = new System.Drawing.Point(336, 164);
            this.tbLoginA.Name = "tbLoginA";
            this.tbLoginA.Size = new System.Drawing.Size(100, 20);
            this.tbLoginA.TabIndex = 1;
            // 
            // tbSenhaA
            // 
            this.tbSenhaA.Location = new System.Drawing.Point(336, 213);
            this.tbSenhaA.Name = "tbSenhaA";
            this.tbSenhaA.Size = new System.Drawing.Size(100, 20);
            this.tbSenhaA.TabIndex = 3;
            this.tbSenhaA.TextChanged += new System.EventHandler(this.tbSenhaA_TextChanged);
            this.tbSenhaA.Enter += new System.EventHandler(this.TextBox_Enter);
            // 
            // pbLogoSenai
            // 
            this.pbLogoSenai.Image = ((System.Drawing.Image)(resources.GetObject("pbLogoSenai.Image")));
            this.pbLogoSenai.Location = new System.Drawing.Point(22, 12);
            this.pbLogoSenai.Name = "pbLogoSenai";
            this.pbLogoSenai.Size = new System.Drawing.Size(214, 105);
            this.pbLogoSenai.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbLogoSenai.TabIndex = 4;
            this.pbLogoSenai.TabStop = false;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pbLogoSenai);
            this.Controls.Add(this.tbSenhaA);
            this.Controls.Add(this.tbLoginA);
            this.Controls.Add(this.btnAutenticar);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoSenai)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAutenticar;
        private System.Windows.Forms.TextBox tbLoginA;
        private System.Windows.Forms.TextBox tbSenhaA;
        private System.Windows.Forms.PictureBox pbLogoSenai;
    }
}