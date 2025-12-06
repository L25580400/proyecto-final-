using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_final
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            timer1.Tick += timer1_Tick;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Obtener puertos disponibles
            comboBox1.DataSource = SerialPort.GetPortNames();

            // Configurar progreso
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
        }
        //Boton conectar
        private void buttonConectar_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.PortName = comboBox1.Text;
                serialPort1.BaudRate = 9600;
                serialPort1.Open();

                timer1.Start();

                MessageBox.Show("Conectado exitosamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                timer1.Stop();
                serialPort1.Close();
                MessageBox.Show("Desconectado");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
            try
            {
                string data = serialPort1.ReadLine();

                if (data.Contains("DIST:"))
                {
                    string valor = data.Replace("DIST:", "").Trim();
                    int distancia = int.Parse(valor);

                    labelDistancia.Text = "Distancia: " + distancia + " cm";
                    labelEstado2.Text = "Probando...";

                    if (distancia > 30)
                    {
                        panelColor.BackColor = Color.Blue;
                        labelEstado2.Text = "Muy Lejos";
                        labelEstado2.ForeColor = Color.Black;
                    }
                    else if (distancia > 25)
                    {
                        panelColor.BackColor = Color.Green;
                        labelEstado2.Text = "Lejos";
                        labelEstado2.ForeColor = Color.Black;
                    }
                    else if (distancia > 15)
                    {
                        panelColor.BackColor = Color.Yellow;
                        labelEstado2.Text = "Medio";
                        labelEstado2.ForeColor = Color.Black;
                    }
                    else
                    {
                        panelColor.BackColor = Color.Red;
                        labelEstado2.Text = "¡¡PELIGRO!!";
                        labelEstado2.ForeColor = Color.White;
                    }
                }
            }
            catch
            {
                // Ignorar
            }
        }
    }
}
        