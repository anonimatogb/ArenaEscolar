using InterClass.App;
using InterClass.App.Database;
using System.Collections.ObjectModel;
using InterClass.App.Database;
using System.Collections.ObjectModel;

namespace InterClass.App;

public partial class Modalidades : ContentPage
{

    private bool _isRepresentante;

    public bool IsRepresentante
    {
        get => _isRepresentante;
        set
        {
            _isRepresentante = value;
            OnPropertyChanged();
        }
    }
    public Modalidades()
    {
        InitializeComponent();
        BindingContext = this;
    }
    public ObservableCollection<DadosModalidade> ModalidadesLista { get; set; } = new();
    protected override void OnAppearing()
    {
        base.OnAppearing();
        var service = new Database.Service();

        string cargo = service.Cargo(Login.idUsuario);

        IsRepresentante = string.Equals(
            cargo?.Trim(),
            "representante",
            StringComparison.OrdinalIgnoreCase
        );
        CarregarModalidades();
    }

    private void CarregarModalidades()
    {
        var service = new Database.Service();

        var resultado = service.BuscarModalidades();

        ModalidadesLista.Clear();

        foreach (var modalidade in resultado)
        {
            ModalidadesLista.Add(modalidade);
        }
    }

    private async void Botao_Voltar(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
    private async void IrGerenciarTimes(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(GerenciarTimes));
    }
}