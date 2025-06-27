using System;
using System.Windows.Forms;

namespace textToSpeech
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            dynamic synthesizer = Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpVoice"));
            synthesizer.Volume = volumetrackBar.Value;
            synthesizer.Rate = rateTrackBar.Value;         
            synthesizer.Speak(textBox1.Text);           
        }

        private void gendercomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
