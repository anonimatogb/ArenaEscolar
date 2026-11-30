
using InterClass.App.Database;
using System.Collections.ObjectModel;

namespace InterClass.App;

public partial class MinhaSala : ContentPage
{
    public MinhaSala()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void Botao_Voltar(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void Anterior_Clicked(object sender, TappedEventArgs e)
    {
        PaginaAnterior();
    }

    private void Proxima_Clicked(object sender, TappedEventArgs e)
    {
        ProximaPagina();
    }

    private string _nomeSala = "";

    public string NomeSala
    {
        get => _nomeSala;
        set
        {
            _nomeSala = value;
            OnPropertyChanged();
        }
    }

    private int _totalAlunos;

    public int TotalAlunos
    {
        get => _totalAlunos;
        set
        {
            _totalAlunos = value;
            OnPropertyChanged();
        }
    }

    private string _posicaoGeral = "";

    public string PosicaoGeral
    {
        get => _posicaoGeral;
        set
        {
            _posicaoGeral = value;
            OnPropertyChanged();
        }
    }

    private string _vinculados = "";

    public string Vinculados
    {
        get => _vinculados;
        set
        {
            _vinculados = value;
            OnPropertyChanged();
        }
    }

    private bool _isEditarAlunos;

    public bool IsEditarAlunos
    {
        get => _isEditarAlunos;
        set
        {
            if (_isEditarAlunos == value)
                return;

            _isEditarAlunos = value;
            OnPropertyChanged();
        }
    }

    private List<DadosAluno> _todosAlunos = new();

    private int _paginaAtual = 1;

    private const int AlunosPorPagina = 6;

    public ObservableCollection<DadosAluno> Alunos { get; set; } = new();

    public string TextoPaginacao =>
        $"Mostrando {Alunos.Count} de {_todosAlunos.Count} alunos";

    public string Paginas
    {
        get
        {
            int totalPaginas = (int)Math.Ceiling(
                (double)_todosAlunos.Count / AlunosPorPagina
            );

            return totalPaginas == 0
                ? "0"
                : $"{_paginaAtual} / {totalPaginas}";
        }
    }

    private void AtualizarPagina()
    {
        Alunos.Clear();

        var alunosPagina = _todosAlunos
            .Skip((_paginaAtual - 1) * AlunosPorPagina)
            .Take(AlunosPorPagina);

        foreach (var aluno in alunosPagina)
        {
            Alunos.Add(aluno);
        }

        OnPropertyChanged(nameof(TextoPaginacao));
        OnPropertyChanged(nameof(Paginas));
    }

    private void ProximaPagina()
    {
        int totalPaginas = (int)Math.Ceiling(
            (double)_todosAlunos.Count / AlunosPorPagina
        );

        if (_paginaAtual < totalPaginas)
        {
            _paginaAtual++;
            AtualizarPagina();
        }
    }

    private void PaginaAnterior()
    {
        if (_paginaAtual > 1)
        {
            _paginaAtual--;
            AtualizarPagina();
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var service = new Database.Service();

        // Verifica se existe um usuário logado.
        if (Login.idUsuario <= 0)
        {
            IsEditarAlunos = false;
            return;
        }

        // Busca os dados da sala.
        var sala = service.BuscarDadosSala(Login.idUsuario);

        if (sala == null)
        {
            IsEditarAlunos = false;
            return;
        }

        NomeSala = sala.NomeSala;
        TotalAlunos = sala.QuantidadeAlunos;

        // Busca a classificação da sala.
        var posicao = service.BuscarClassificacaoSala(sala.IdSala);

        PosicaoGeral = posicao != null
            ? posicao.Posicao + "º"
            : "-";

        Vinculados = sala.QuantidadeAlunos +
                     " alunos vinculados à sala";

        // Busca os alunos.
        _todosAlunos = service.BuscarAlunosSala(Login.idUsuario)
                       ?? new List<DadosAluno>();

        _paginaAtual = 1;

        // Busca o tipo do usuário no banco.
        string tipoUsuario = service.Cargo(Login.idUsuario);

        // Exibe o botão somente para representantes.
        IsEditarAlunos = string.Equals(
            tipoUsuario?.Trim(),
            "representante",
            StringComparison.OrdinalIgnoreCase
        );

        // Atualiza a lista.
        AtualizarPagina();

        // Atualiza os textos da tela.
        OnPropertyChanged(nameof(TextoPaginacao));
        OnPropertyChanged(nameof(Paginas));
    }

    private async void EditarAlunos(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(EditarAlunos));
    }

    private async void IrModalidade(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(Modalidades));
    }
}
