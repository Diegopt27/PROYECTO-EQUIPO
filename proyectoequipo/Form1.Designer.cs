/*
 * Created by SharpDevelop.
 * User: CC1_PC17
 * Date: 26/11/2026
 * Time: 11:55 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace proyectoequipo
{
	partial class Form1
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
			this.lblInstruccion = new System.Windows.Forms.Label();
			this.txtNumeros = new System.Windows.Forms.TextBox();
			this.lblMenor = new System.Windows.Forms.Label();
			this.lblMayor = new System.Windows.Forms.Label();
			this.lblPromedio = new System.Windows.Forms.Label();
			this.btnCalcular = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblInstruccion
			// 
			this.lblInstruccion.Location = new System.Drawing.Point(13, 13);
			this.lblInstruccion.Name = "lblInstruccion";
			this.lblInstruccion.Size = new System.Drawing.Size(198, 23);
			this.lblInstruccion.TabIndex = 0;
			this.lblInstruccion.Text = "Ingresa numeros separados por coma:";
			// 
			// txtNumeros
			// 
			this.txtNumeros.Location = new System.Drawing.Point(217, 13);
			this.txtNumeros.Name = "txtNumeros";
			this.txtNumeros.Size = new System.Drawing.Size(134, 20);
			this.txtNumeros.TabIndex = 1;
			// 
			// lblMenor
			// 
			this.lblMenor.Location = new System.Drawing.Point(13, 57);
			this.lblMenor.Name = "lblMenor";
			this.lblMenor.Size = new System.Drawing.Size(100, 23);
			this.lblMenor.TabIndex = 2;
			this.lblMenor.Text = "Menor:";
			// 
			// lblMayor
			// 
			this.lblMayor.Location = new System.Drawing.Point(13, 104);
			this.lblMayor.Name = "lblMayor";
			this.lblMayor.Size = new System.Drawing.Size(100, 23);
			this.lblMayor.TabIndex = 3;
			this.lblMayor.Text = "Mayor:";
			// 
			// lblPromedio
			// 
			this.lblPromedio.Location = new System.Drawing.Point(217, 57);
			this.lblPromedio.Name = "lblPromedio";
			this.lblPromedio.Size = new System.Drawing.Size(100, 23);
			this.lblPromedio.TabIndex = 4;
			this.lblPromedio.Text = "Promedio:";
			// 
			// btnCalcular
			// 
			this.btnCalcular.Location = new System.Drawing.Point(217, 104);
			this.btnCalcular.Name = "btnCalcular";
			this.btnCalcular.Size = new System.Drawing.Size(75, 23);
			this.btnCalcular.TabIndex = 5;
			this.btnCalcular.Text = "Calcular";
			this.btnCalcular.UseVisualStyleBackColor = true;
			this.btnCalcular.Click += new System.EventHandler(this.BtnCalcularClick);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(394, 294);
			this.Controls.Add(this.btnCalcular);
			this.Controls.Add(this.lblPromedio);
			this.Controls.Add(this.lblMayor);
			this.Controls.Add(this.lblMenor);
			this.Controls.Add(this.txtNumeros);
			this.Controls.Add(this.lblInstruccion);
			this.Name = "Form1";
			this.Text = "Form1";
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Button btnCalcular;
		private System.Windows.Forms.Label lblPromedio;
		private System.Windows.Forms.Label lblMayor;
		private System.Windows.Forms.Label lblMenor;
		private System.Windows.Forms.TextBox txtNumeros;
		private System.Windows.Forms.Label lblInstruccion;
	}
}
