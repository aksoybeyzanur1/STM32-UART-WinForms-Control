using System;
using System.Windows.Forms;
using System.IO.Ports;
namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        SerialPort port = new SerialPort();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.AddRange(SerialPort.GetPortNames());
            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            port.PortName = comboBox1.Text;
            port.BaudRate = 115200;
            port.Open();
            MessageBox.Show("Baglandı");

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            port.Write(textBox1.Text.Trim());
            MessageBox.Show("Gonderildi:" + textBox1.Text.Trim());
        }
    }
}
