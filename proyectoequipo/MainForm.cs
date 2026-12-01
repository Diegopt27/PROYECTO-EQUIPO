/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC40
 * Fecha: 25/11/2026
 * Hora: 08:02 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoequipo
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainFormlogin : Form
	{
		public MainFormlogin()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Label1Click(object sender, EventArgs e)
		{
			
		}
		
		void BtnIngresarClick(object sender, EventArgs e)
		{
			string usuarioCorrecto = "admin";
			string contraseñaCorrecta = "1234";

			if (txtUsuario.Text == usuarioCorrecto && txtContraseña.Text == contraseñaCorrecta)
			{
				MessageBox.Show("¡Acceso concedido! Bienvenido.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
		
			}
			else
			{
				MessageBox.Show("Usuario o contraseña incorrectos.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtContraseña.Clear(); 
				txtUsuario.Focus(); 
			}
			 if (txtUsuario.Text == "admin" && txtContraseña.Text == "1234")
			 {
        		FormMenu menu = new FormMenu();
        
        		menu.FormClosed += (s, args) => this.Close();
        
        		menu.Show();
        		this.Hide();
    		}
		}
	}
}
