namespace TipCalculator;

public partial class SobrePage : ContentPage
{
	public SobrePage()
	{
        InitializeComponent();
	}

    private void CalcularButton_Clicked(object sender, EventArgs e)
    {

    }

    private void GithubButton_Clicked(object sender, EventArgs e)
    {

    }

    private void GithbuButton_Clicked(object sender, EventArgs e)
    {
        Launcher.OpenAsync("https://github.com/HenriC14");
    }
}