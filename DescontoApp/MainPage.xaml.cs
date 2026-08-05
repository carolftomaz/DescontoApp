namespace DescontoApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void btCalcular_Clicked(object sender, EventArgs e)
        {
          float fPreco = Convert.ToSingle (txPreco.Text);
          float fDesconto = Convert.ToSingle (txDesconto.Text);
          float fNovoPreco = fPreco - (fPreco * fDesconto / 100.0f);   

            txNovoValor.Text = String.Format("{0:f2}", fNovoPreco);
        }

    }
}
