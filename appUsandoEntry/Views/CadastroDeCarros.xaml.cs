namespace appUsandoEntry.Views;

public partial class CadastroDeCarros : ContentPage
{
	public CadastroDeCarros()
	{
		InitializeComponent();
	}

	// Validação visual em tempo real - Nome do Carro
	private void txtNomeCarro_TextChanged(object sender, TextChangedEventArgs e)
	{
		bool isEmpty = string.IsNullOrWhiteSpace(txtNomeCarro.Text);
		lblErroNome.IsVisible = isEmpty;

		// Mudar cor da borda do campo para feedback visual
		if (isEmpty)
		{
			txtNomeCarro.BackgroundColor = Colors.LightPink;
		}
		else
		{
			txtNomeCarro.BackgroundColor = Colors.YellowGreen;
		}
	}

	// Validação visual em tempo real - Placa do Carro
	// NOTA: A máscara é aplicada pelo PlacaMaskBehavior
	// Este método apenas valida se o campo está vazio
	private void txtPlacaCarro_TextChanged(object sender, TextChangedEventArgs e)
	{
		bool isEmpty = string.IsNullOrWhiteSpace(txtPlacaCarro.Text);
		lblErroPlaca.IsVisible = isEmpty;

		// Mudar cor da borda do campo para feedback visual
		if (isEmpty)
		{
			txtPlacaCarro.BackgroundColor = Colors.LightPink;
		}
		else
		{
			txtPlacaCarro.BackgroundColor = Colors.YellowGreen;
		}
	}

	// Validação visual em tempo real - Ano do Carro
	private void txtAnoCarro_TextChanged(object sender, TextChangedEventArgs e)
	{
		bool isEmpty = string.IsNullOrWhiteSpace(txtAnoCarro.Text);
		lblErroAno.IsVisible = isEmpty;

		// Mudar cor da borda do campo para feedback visual
		if (isEmpty)
		{
			txtAnoCarro.BackgroundColor = Colors.LightPink;
		}
		else
		{
			txtAnoCarro.BackgroundColor = Colors.YellowGreen;
		}
	}

	private async void exibirDadosClicked(object sender, EventArgs e)
	{
		// Validação com feedback visual melhorado
		if (string.IsNullOrWhiteSpace(txtNomeCarro.Text))
		{
			await DisplayAlert("Campo Obrigatório", "Por favor, preencha o campo Nome do Carro.", "OK");
			txtNomeCarro.Focus();
			return;
		}

		if (string.IsNullOrWhiteSpace(txtPlacaCarro.Text))
		{
			await DisplayAlert("Campo Obrigatório", "Por favor, preencha o campo Placa do Carro.", "OK");
			txtPlacaCarro.Focus();
			return;
		}

		// Validar formato da placa (ABC-1234)
		if (txtPlacaCarro.Text.Length < 8 || !txtPlacaCarro.Text.Contains("-"))
		{
			await DisplayAlert("Formato Inválido", "A placa deve estar no formato ABC-1234", "OK");
			txtPlacaCarro.Focus();
			return;
		}

		if (string.IsNullOrWhiteSpace(txtAnoCarro.Text))
		{
			await DisplayAlert("Campo Obrigatório", "Por favor, preencha o campo Ano do Carro.", "OK");
			txtAnoCarro.Focus();
			return;
		}

		// Formatar mensagem de sucesso com melhor apresentação
		string mensagem = $"✅ DADOS DO VEÍCULO\n\n" +
		                 $"🚗 Nome: {txtNomeCarro.Text}\n" +
		                 "📝 Placa: {txtPlacaCarro.Text}\n" +
		                 "📅 Ano: {txtAnoCarro.Text}";

		await DisplayAlert("Cadastro Realizado", mensagem, "OK");
	}

	private void limparDadosClicked(object sender, EventArgs e)
	{
		// Limpar todos os campos e resetar validação visual
		txtNomeCarro.Text = "";
		txtPlacaCarro.Text = "";
		txtAnoCarro.Text = "";

		// Resetar indicadores visuais
		lblErroNome.IsVisible = false;
		lblErroPlaca.IsVisible = false;
		lblErroAno.IsVisible = false;

		// Resetar cores dos campos
		txtNomeCarro.BackgroundColor = Colors.YellowGreen;
		txtPlacaCarro.BackgroundColor = Colors.YellowGreen;
		txtAnoCarro.BackgroundColor = Colors.YellowGreen;

		txtNomeCarro.Focus();
	}

	private async void sairClicked(object sender, EventArgs e)
	{
		// Voltar para a página anterior
		await Navigation.PopAsync();
	}
}
