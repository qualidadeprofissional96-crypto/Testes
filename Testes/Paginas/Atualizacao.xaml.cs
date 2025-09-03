using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Testes.Paginas;

public partial class BindingPage : ContentPage, INotifyPropertyChanged
{
    private string _texto = "Escreva no Entry acima";

    public string Texto
    {
        get => _texto;
        set
        {
            if (_texto != value)
            {
                _texto = value;
                OnPropertyChanged(); // avisa o XAML que o valor mudou
            }
        }
    }

    public BindingPage()
    {
        InitializeComponent();
        BindingContext = this; // conecta o XAML com esta classe
    }
}