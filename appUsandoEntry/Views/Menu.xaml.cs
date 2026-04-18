using appUsandoEntry.Views;

namespace appUsandoEntry.Views;

public partial class Menu : ContentPage
{
	public Menu()
	{
		InitializeComponent();
	}

	// Método genérico para centralizar navegação
	private void NavigateToPage(Page page)
	{
		var flyoutPage = Application.Current.Windows[0].Page as FlyoutPage;
		if (flyoutPage != null)
		{
			flyoutPage.Detail = new NavigationPage(page);
			flyoutPage.IsPresented = false;
		}
	}

	private void irPaginaPrincipal(object sender, EventArgs e)
	{
		NavigateToPage(new Principal());
	}

	private void irPaginaCadastroCarros(object sender, EventArgs e)
	{
		NavigateToPage(new CadastroDeCarros());
	}
}