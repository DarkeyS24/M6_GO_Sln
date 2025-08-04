using M6_GO.MVVM.Models;
using M6_GO.Services;

namespace M6_GO.MVVM.Views;

public partial class LoginPage : ContentPage
{
	private readonly IConnectionService conn;

	public LoginPage(IConnectionService conn)
	{
		InitializeComponent();
		this.conn = conn;
	}

    private async void OnClickToLogin(object sender, EventArgs e)
    {
        await conn.InitializeAsync();
        var email = this.FindByName<Entry>("email");
        var senha = this.FindByName<Entry>("senha");

        if (string.IsNullOrEmpty(email.Text) || string.IsNullOrEmpty(senha.Text))
        {
            await Application.Current.MainPage.DisplayAlert("Campo vazío", "Digite as credenciais para acessar no sistema", "Ok");
            return;
        }

        var user = await conn.IsLoginAsync(email.Text.ToLower().Trim(), senha.Text.Trim());
        if (user)
        {
            await Shell.Current.GoToAsync("//ListPage");
        }
        else
        {
            await Application.Current.MainPage.DisplayAlert("Credenciais inválidas", "Usuário não encontrado", "Ok");
            return;
        }
    }
}