/*
 * Creado por SharpDevelop.
 * Usuario: herna
 * Fecha: 26/11/2026
 * Hora: 03:43 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoequipo
{
	/// <summary>
	/// Description of Form2.
	/// </summary>
	public partial class Form2 : Form
	{
		public Form2()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnContarClick(object sender, EventArgs e)
		{
		
    string palabra = txtPalabra.Text;
    int vocales = 0;
    int consonantes = 0;
    string listaVocales = "aeiouáéíóúü";

    // Recorremos cada carácter de la palabra en minúsculas
    foreach (char letra in palabra.ToLower())
    {
        // Verificamos que sea una letra (incluye ñ y acentos, ignora números y espacios)
        if (char.IsLetter(letra))
        {
            if (listaVocales.Contains(letra.ToString()))
            {
                vocales++;
            }
            else
            {
                consonantes++;
            }
        }
    }

    // Mostramos los resultados en las etiquetas (Labels)
    lblVocales.Text = "Vocales: " + vocales;
    lblConsonantes.Text = "Consonantes: " + consonantes;
}

		}
	}
