namespace WindowsFormsAppTDACola
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Encolar = new System.Windows.Forms.Button();
            this.Desencolar = new System.Windows.Forms.Button();
            this.Peek = new System.Windows.Forms.Button();
            this.Vacia = new System.Windows.Forms.Button();
            this.textDatos = new System.Windows.Forms.TextBox();
            this.resultado = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Encolar
            // 
            this.Encolar.Location = new System.Drawing.Point(112, 51);
            this.Encolar.Name = "Encolar";
            this.Encolar.Size = new System.Drawing.Size(75, 23);
            this.Encolar.TabIndex = 0;
            this.Encolar.Text = "Insertar";
            this.Encolar.UseVisualStyleBackColor = true;
            this.Encolar.Click += new System.EventHandler(this.Encolar_Click);
            // 
            // Desencolar
            // 
            this.Desencolar.Location = new System.Drawing.Point(112, 150);
            this.Desencolar.Name = "Desencolar";
            this.Desencolar.Size = new System.Drawing.Size(75, 23);
            this.Desencolar.TabIndex = 1;
            this.Desencolar.Text = "Eliminar";
            this.Desencolar.UseVisualStyleBackColor = true;
            this.Desencolar.Click += new System.EventHandler(this.Desencolar_Click);
            // 
            // Peek
            // 
            this.Peek.Location = new System.Drawing.Point(340, 150);
            this.Peek.Name = "Peek";
            this.Peek.Size = new System.Drawing.Size(75, 23);
            this.Peek.TabIndex = 2;
            this.Peek.Text = "Consultar ";
            this.Peek.UseVisualStyleBackColor = true;
            this.Peek.Click += new System.EventHandler(this.button3_Click);
            // 
            // Vacia
            // 
            this.Vacia.Location = new System.Drawing.Point(225, 150);
            this.Vacia.Name = "Vacia";
            this.Vacia.Size = new System.Drawing.Size(75, 23);
            this.Vacia.TabIndex = 3;
            this.Vacia.Text = "Verificar";
            this.Vacia.UseVisualStyleBackColor = true;
            this.Vacia.Click += new System.EventHandler(this.Vacia_Click);
            // 
            // textDatos
            // 
            this.textDatos.Location = new System.Drawing.Point(225, 53);
            this.textDatos.Name = "textDatos";
            this.textDatos.Size = new System.Drawing.Size(100, 20);
            this.textDatos.TabIndex = 4;
            // 
            // resultado
            // 
            this.resultado.Location = new System.Drawing.Point(553, 104);
            this.resultado.Name = "resultado";
            this.resultado.Size = new System.Drawing.Size(100, 20);
            this.resultado.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(482, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Resultado";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.resultado);
            this.Controls.Add(this.textDatos);
            this.Controls.Add(this.Vacia);
            this.Controls.Add(this.Peek);
            this.Controls.Add(this.Desencolar);
            this.Controls.Add(this.Encolar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Encolar;
        private System.Windows.Forms.Button Desencolar;
        private System.Windows.Forms.Button Peek;
        private System.Windows.Forms.Button Vacia;
        private System.Windows.Forms.TextBox textDatos;
        private System.Windows.Forms.TextBox resultado;
        private System.Windows.Forms.Label label1;
    }
}

