/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC40
 * Fecha: 01/12/2026
 * Hora: 08:11 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoequipo
{
	/// <summary>
	/// Description of FormMenu.
	/// </summary>
	public partial class FormMenu : Form
	{
		public FormMenu()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			Form1 programa1 = new Form1();
    		this.Hide();             
    		programa1.ShowDialog();  
    		this.Show();			
		}
		
		void Button2Click(object sender, EventArgs e)
		{
			Form2 programa2 = new Form2();
    		this.Hide();
    		programa2.ShowDialog();
    		this.Show();			
		}
		
		void Button3Click(object sender, EventArgs e)
		{
			Form3 programa3 = new Form3();
    		this.Hide();
    		programa3.ShowDialog();
    		this.Show();			
		}
		
		void Button4Click(object sender, EventArgs e)
		{
			Form4 programa4 = new Form4();
    		this.Hide();
    		programa4.ShowDialog();
    		this.Show();			
		}
		
		void Button5Click(object sender, EventArgs e)
		{
			Close();			
		}
	}
}
