namespace Mantra
{
    public partial class Mantra : Form
    {
        public Mantra()
        {
            InitializeComponent();
        }

        private void Mantra_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Your mantra today is {txtInput.Text}");
        }

        private void txtMantra_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
