/*
 * Created by SharpDevelop.
 * User: CC2_PC37
 * Date: 01/12/2026
 * Time: 07:40 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoequipo
{
	/// <summary>
	/// Description of Form4.
	/// </summary>
	public partial class Form4 : Form
	{
		public Form4()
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
			listBox1.Items.Clear();
			listBox2.Items.Clear();

			string[] datos = textBox1.Text.Split(',');
			int[] arreglo = new int[datos.Length];


			for (int i = 0; i < datos.Length; i++)
			{
    			arreglo[i] = int.Parse(datos[i].Trim());
			}


			Array.Sort(arreglo);
			foreach (int num in arreglo)
			{
    			listBox1.Items.Add(num);
			}

			Array.Reverse(arreglo);
			foreach (int num in arreglo)
			{
   				listBox2.Items.Add(num);
			}			
		}
	}
}