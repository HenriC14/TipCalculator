namespace TipCalculator
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void CalcularButton_Clicked(object sender, EventArgs e)
        {
            double refeicao = Double.Parse(RefeicaoEntry.Text);
            double porcentagem = Double.Parse(PorcentagemEntry.Text);
            double quantidade = Double.Parse(QuantidadePessoasEntry.Text);
            int qtdPessoas = Int32.Parse(QuantidadePessoasEntry.Text);
            double gorjeta = refeicao * (porcentagem / 100);
            double valorTotal = refeicao;
            double valorPorPessoa = valorTotal / qtdPessoas;
            GorjetaEntry.Text = gorjeta.ToString();
            ValorPessoasEntry.Text = valorPorPessoa.ToString();
            ValorTotalEntry.Text = valorTotal.ToString();
        }

    }

}
