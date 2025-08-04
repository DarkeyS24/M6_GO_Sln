using System.Collections.ObjectModel;
using M6_GO.MVVM.Models;
using M6_GO.Services;

namespace M6_GO.MVVM.Views;

public partial class ListPage : ContentPage
{
	private readonly IConnectionService conn;
	public ListPage(IConnectionService service)
	{
		InitializeComponent();
		conn = service;
		SetPage();

        pickerProcedimento.ItemsSource = new ObservableCollection<string>
        {
            "--- Atendimento Básico ---",
            "Controle de sinais vitais",
            "Monitoramento de glicemia",
            "Troca de curativo",
            "--- Procedimentos de Enfermagem ---",
            "Aplicação de Insulina",
            "Curativo Simples",
            "--- Vacinação ---",
            "Vacina Influenza",
            "Vacina Pneumocócica"
        };
    }

    private async void SetPage()
	{
		await conn.InitializeAsync();
        var idososList = await conn.GetIdosos();
		picker.ItemsSource = idososList.Select(i => i.Nome).ToList();
		picker.SelectedIndex = 0;

        var list = await conn.GetAtendimentosAsync();
		list = list.Where(i => i.Elder_Id == idososList[picker.SelectedIndex].Id).ToList();
		collection.ItemsSource = list;
	}

    private async void OnIndexChangeToList(object sender, EventArgs e)
    {
        await conn.InitializeAsync();
        var list = await conn.GetAtendimentosAsync();
        var idososList = await conn.GetIdosos();
        list = list.Where(i => i.Elder_Id == idososList[picker.SelectedIndex].Id).ToList();
        collection.ItemsSource = list;
    }

    private void OnTapToClose(object sender, TappedEventArgs e)
    {
        CloseMethod();
    }

    private async void OnClickToSchedule(object sender, EventArgs e)
    {
        collection.IsEnabled = false;
        grid.IsEnabled = false;
        border.IsVisible = true;
    }

    private void OnClickToCancel(object sender, EventArgs e)
    {
        CloseMethod();
    }

    private async void OnClickToSave(object sender, EventArgs e)
    {
        if (pickerProcedimento.SelectedIndex == 0 || pickerProcedimento.SelectedIndex == 4 || pickerProcedimento.SelectedIndex == 7)
        {
            await Application.Current.MainPage.DisplayAlert("Procedimento", "Por favor, selecione o tipo de atendimento", "Ok");
            return;
        }

        DateOnly data = DateOnly.FromDateTime(datePicker.Date);
        TimeOnly time = TimeOnly.FromTimeSpan(timePicker.Time);

        if (data > DateOnly.FromDateTime(DateTime.Now))
        {
            await Application.Current.MainPage.DisplayAlert("Agendamento cancelado", "Não é possivel fazer um atendimento para uma data futura", "Ok");
            return;
        }

        await conn.InitializeAsync();
        var list = await conn.GetAtendimentosAsync();
        if (list.Any(l => l.Data_Hora == new DateTime(data, time)))
        {
            await Application.Current.MainPage.DisplayAlert("Agendamento cancelado", "Já tem um atendimento nesse horário", "Ok");
            return;
        }

        var idososList = await conn.GetIdosos();
        Atendimento atendimento = new Atendimento
        {
            Elder_Id = idososList[picker.SelectedIndex].Id,
            User_Id = Preferences.Default.Get("userId", 0),
            Procedimento = pickerProcedimento.SelectedItem.ToString(),
            Data_Hora = new DateTime(data, time),
            Observacoes = editor.Text,
            Status = "Agendado"
        };

        await conn.AddAtendimentosAsync(atendimento);
        await Application.Current.MainPage.DisplayAlert("Novo Atendimento", "O seu atendimento foi agendado", "Ok");

        list = list.Where(i => i.Elder_Id == idososList[picker.SelectedIndex].Id).ToList();
        collection.ItemsSource = list;
        CloseMethod();
    }

    private void CloseMethod()
    {
        collection.IsEnabled = true;
        grid.IsEnabled = true;
        border.IsVisible = false;

        pickerProcedimento.SelectedIndex = -1;
        datePicker.Date = DateTime.Now;
        timePicker.Time = DateTime.Now.TimeOfDay;
        editor.Text = string.Empty;
    }
}