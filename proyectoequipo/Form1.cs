/*
 * Created by SharpDevelop.
 * User: CC1_PC17
 * Date: 26/11/2026
 * Time: 11:55 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoequipo
{
	/// <summary>
	/// Description of Form1.
	/// </summary>
	public partial class Form1 : Form
	{
		public Form1()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnCalcularClick(object sender, EventArgs e)
		{
			 // 1. Separar el texto por comas y convertirlo a un arreglo de números
     string[] textos = txtNumeros.Text.Split(',');
     double[] arreglo = new double[textos.Length];
 
     for (int i = 0; i < textos.Length; i++)
     {
         arreglo[i] = double.Parse(textos[i].Trim());
     }
 
     // 2. Llamar al método que recibe el arreglo
     ProcesarArreglo(arreglo);
 }
 
 void ProcesarArreglo(double[] numeros)
 {
     double mayor = numeros[0];
     double menor = numeros[0];
     double suma = 0;
 
     for (int i = 0; i < numeros.Length; i++)
     {
         if (numeros[i] > mayor) mayor = numeros[i];
         if (numeros[i] < menor) menor = numeros[i];
         suma += numeros[i];
     }
 
     double promedio = suma / numeros.Length;
 
     // 3. Mostrar resultados en las etiquetas (Labels)
     lblMayor.Text = "Mayor: " + mayor;
     lblMenor.Text = "Menor: " + menor;
     lblPromedio.Text = "Promedio: " + promedio;            			
		}
	}
}
