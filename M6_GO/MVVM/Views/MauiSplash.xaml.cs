namespace M6_GO.MVVM.Views;

public partial class MauiSplash : ContentPage
{
	public MauiSplash()
	{
		InitializeComponent();
        UnloadedAction();
	}

    private async void UnloadedAction()
    {
        #if ANDROID
        await bar.ProgressTo(0.25, 1000, Easing.Linear);
        await bar.ProgressTo(0.35, 1000, Easing.Linear);
        await bar.ProgressTo(0.50, 1000, Easing.Linear);
        await bar.ProgressTo(0.80, 800, Easing.Linear);
        await bar.ProgressTo(1, 800, Easing.Linear);
        Thread.Sleep(400);
        await Shell.Current.GoToAsync("//LoginPage");
        #endif
    }
}