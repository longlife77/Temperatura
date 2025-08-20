namespace Temperatura
{
    partial class Form1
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

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.txbTemperatura = new System.Windows.Forms.TextBox();
            this.btnVerificarClima = new System.Windows.Forms.Button();
            this.pibTemperatura = new System.Windows.Forms.PictureBox();
            this.lblResultado = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pibTemperatura)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("News706 BT", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(122, 31);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(194, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "TEMPERATURA";
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemperatura.Location = new System.Drawing.Point(82, 101);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(128, 16);
            this.lblTemperatura.TabIndex = 1;
            this.lblTemperatura.Text = "Digite a temperatura";
            // 
            // txbTemperatura
            // 
            this.txbTemperatura.Location = new System.Drawing.Point(216, 101);
            this.txbTemperatura.Name = "txbTemperatura";
            this.txbTemperatura.Size = new System.Drawing.Size(100, 20);
            this.txbTemperatura.TabIndex = 2;
            // 
            // btnVerificarClima
            // 
            this.btnVerificarClima.Font = new System.Drawing.Font("MS Reference Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerificarClima.Location = new System.Drawing.Point(117, 149);
            this.btnVerificarClima.Name = "btnVerificarClima";
            this.btnVerificarClima.Size = new System.Drawing.Size(189, 105);
            this.btnVerificarClima.TabIndex = 3;
            this.btnVerificarClima.Text = "VERIFICAR CLIMA";
            this.btnVerificarClima.UseVisualStyleBackColor = true;
            this.btnVerificarClima.Click += new System.EventHandler(this.btnVerificarClima_Click);
            // 
            // pibTemperatura
            // 
            this.pibTemperatura.Location = new System.Drawing.Point(416, 83);
            this.pibTemperatura.Name = "pibTemperatura";
            this.pibTemperatura.Size = new System.Drawing.Size(208, 171);
            this.pibTemperatura.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pibTemperatura.TabIndex = 4;
            this.pibTemperatura.TabStop = false;
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(416, 289);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(0, 13);
            this.lblResultado.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.pibTemperatura);
            this.Controls.Add(this.btnVerificarClima);
            this.Controls.Add(this.txbTemperatura);
            this.Controls.Add(this.lblTemperatura);
            this.Controls.Add(this.lblTitulo);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pibTemperatura)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.TextBox txbTemperatura;
        private System.Windows.Forms.Button btnVerificarClima;
        private System.Windows.Forms.PictureBox pibTemperatura;
        private System.Windows.Forms.Label lblResultado;
    }
}

