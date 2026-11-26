/*
 * Creado por SharpDevelop.
 * Usuario: herna
 * Fecha: 26/11/2026
 * Hora: 03:43 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace proyectoequipo
{
	partial class Form2
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.btnContar = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.txtPalabra = new System.Windows.Forms.TextBox();
			this.lblVocales = new System.Windows.Forms.Label();
			this.lblConsonantes = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// btnContar
			// 
			this.btnContar.Location = new System.Drawing.Point(96, 83);
			this.btnContar.Name = "btnContar";
			this.btnContar.Size = new System.Drawing.Size(75, 23);
			this.btnContar.TabIndex = 0;
			this.btnContar.Text = "CONTAR";
			this.btnContar.UseVisualStyleBackColor = true;
			this.btnContar.Click += new System.EventHandler(this.BtnContarClick);
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(62, 25);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(145, 23);
			this.label1.TabIndex = 1;
			this.label1.Text = "INGRESA UNA PALABRA :";
			// 
			// txtPalabra
			// 
			this.txtPalabra.Location = new System.Drawing.Point(62, 51);
			this.txtPalabra.Name = "txtPalabra";
			this.txtPalabra.Size = new System.Drawing.Size(145, 20);
			this.txtPalabra.TabIndex = 2;
			// 
			// lblVocales
			// 
			this.lblVocales.Location = new System.Drawing.Point(85, 133);
			this.lblVocales.Name = "lblVocales";
			this.lblVocales.Size = new System.Drawing.Size(100, 23);
			this.lblVocales.TabIndex = 4;
			this.lblVocales.Text = "VOCALES : 0";
			// 
			// lblConsonantes
			// 
			this.lblConsonantes.Location = new System.Drawing.Point(85, 175);
			this.lblConsonantes.Name = "lblConsonantes";
			this.lblConsonantes.Size = new System.Drawing.Size(122, 23);
			this.lblConsonantes.TabIndex = 5;
			this.lblConsonantes.Text = "CONSONANTES : 0";
			// 
			// Form2
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(284, 261);
			this.Controls.Add(this.lblConsonantes);
			this.Controls.Add(this.lblVocales);
			this.Controls.Add(this.txtPalabra);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnContar);
			this.Name = "Form2";
			this.Text = "Form2";
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Label lblConsonantes;
		private System.Windows.Forms.Label lblVocales;
		private System.Windows.Forms.TextBox txtPalabra;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnContar;
	}
}
