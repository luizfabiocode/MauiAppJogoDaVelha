using MauiAppJogoDaVelha.ViewModels;

namespace MauiAppJogoDaVelha.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainViewModel();
        }
    }
}