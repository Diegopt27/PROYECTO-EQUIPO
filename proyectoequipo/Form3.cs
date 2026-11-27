/*
 * Created by SharpDevelop.
 * User: angel
 * Date: 26/11/2026
 * Time: 09:23 p. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoequipo
{
	/// <summary>
	/// Description of Form3.
	/// </summary>
	public partial class Form3 : Form
	{
		public Form3()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnInvertirClick(object sender, EventArgs e)
		{
			
    string palabraOriginal = txtPalabra.Text;
    string palabraInvertida = "";


    if (palabraOriginal == "")
    {
        MessageBox.Show("Por favor, escribe una palabra primero.", "Aviso");
        txtPalabra.Focus();
        return;
    }


    
    for (int indice = palabraOriginal.Length - 1; indice >= 0; indice--)
    {
        palabraInvertida += palabraOriginal[indice];
    }


    lblResultado.Text = "Al revés: " + palabraInvertida;
}


void BtnLimpiarClick(object sender, EventArgs e)
{
    txtPalabra.Clear();
    lblResultado.Text = "Resultado:";
    txtPalabra.Focus();
}		
		}
	}

