using System.Text;

namespace lab19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text;
            StringBuilder result = new StringBuilder();

            if (input.Length > 0)
            {
                result.Append(input[0]);

                for (int i = 1; i < input.Length; i++)
                {
                    if (input[i] != input[i - 1])
                        result.Append(input[i]);
                }
            }

            txtOutput.Text = result.ToString();
        }
    }
}
