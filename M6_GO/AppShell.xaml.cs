using M6_GO.MVVM.Views;

namespace M6_GO
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(MauiSplash), typeof(MauiSplash));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(ListPage), typeof(ListPage));
        }
    }
}
