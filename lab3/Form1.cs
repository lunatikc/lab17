namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddMoney_Click(object sender, EventArgs e)
        {
            try
            {
                Money a = new Money(long.Parse(txtAHrn.Text), byte.Parse(txtAKop.Text));
                Money b = new Money(long.Parse(txtBHrn.Text), byte.Parse(txtBKop.Text));

                Pair result = a.Add(b);
                txtResultMoney.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSubMoney_Click(object sender, EventArgs e)
        {
            try
            {
                Money a = new Money(long.Parse(txtAHrn.Text), byte.Parse(txtAKop.Text));
                Money b = new Money(long.Parse(txtBHrn.Text), byte.Parse(txtBKop.Text));

                Pair result = a.Sub(b);
                txtResultMoney.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMulMoney_Click(object sender, EventArgs e)
        {
            try
            {
                Money a = new Money(long.Parse(txtAHrn.Text), byte.Parse(txtAKop.Text));
                Money b = new Money(long.Parse(txtBHrn.Text), byte.Parse(txtBKop.Text));

                Pair result = a.Mul(b);
                txtResultMoney.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDivMoney_Click(object sender, EventArgs e)
        {
            try
            {
                Money a = new Money(long.Parse(txtAHrn.Text), byte.Parse(txtAKop.Text));
                Money b = new Money(long.Parse(txtBHrn.Text), byte.Parse(txtBKop.Text));

                Pair result = a.Div(b);
                txtResultMoney.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddComplex_Click(object sender, EventArgs e)
        {
            try
            {
                Complex a = new Complex(double.Parse(txtAReal.Text), double.Parse(txtAImag.Text));
                Complex b = new Complex(double.Parse(txtBReal.Text), double.Parse(txtBImag.Text));

                Pair result = a.Add(b);
                txtResultComplex.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSubComplex_Click(object sender, EventArgs e)
        {
            try
            {
                Complex a = new Complex(double.Parse(txtAReal.Text), double.Parse(txtAImag.Text));
                Complex b = new Complex(double.Parse(txtBReal.Text), double.Parse(txtBImag.Text));

                Pair result = a.Sub(b);
                txtResultComplex.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMulComplex_Click(object sender, EventArgs e)
        {
            try
            {
                Complex a = new Complex(double.Parse(txtAReal.Text), double.Parse(txtAImag.Text));
                Complex b = new Complex(double.Parse(txtBReal.Text), double.Parse(txtBImag.Text));

                Pair result = a.Mul(b);
                txtResultComplex.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDivComplex_Click(object sender, EventArgs e)
        {
            try
            {
                Complex a = new Complex(double.Parse(txtAReal.Text), double.Parse(txtAImag.Text));
                Complex b = new Complex(double.Parse(txtBReal.Text), double.Parse(txtBImag.Text));

                Pair result = a.Div(b);
                txtResultComplex.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
