
using InterClass.App.Database;
using System.Collections.ObjectModel;

namespace InterClass.App;

public partial class GerenciarTimes : ContentPage
{
    private readonly Database.Service service = new();

    public string NomeSala { get; set; } = "";

    public ObservableCollection<DadosTimeGerenciamento> Times { get; set; } = new();

    public ObservableCollection<DadosModalidadeTime> ModalidadesDisponiveis { get; set; } = new();

    public ObservableCollection<DadosJogadorTime> AlunosDisponiveis { get; set; } = new();

    public string QuantidadeTimes => $"{Times.Count} times";

    private string _errorMessage = "";

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            _errorMessage = value;
            OnPropertyChanged();
        }
    }

    private bool _isErrorMessageVisible;

    public bool IsErrorMessageVisible
    {
        get => _isErrorMessageVisible;
        set
        {
            _isErrorMessageVisible = value;
            OnPropertyChanged();
        }
    }

    private Color _messageColor = Colors.Red;

    public Color MessageColor
    {
        get => _messageColor;
        set
        {
            _messageColor = value;
            OnPropertyChanged();
        }
    }

    private Color _messageBackgroundColor = Color.FromArgb("#FEE2E2");

    public Color MessageBackgroundColor
    {
        get => _messageBackgroundColor;
        set
        {
            _messageBackgroundColor = value;
            OnPropertyChanged();
        }
    }

    private bool _carregando = false;

    public GerenciarTimes()
    {
        InitializeComponent();
        BindingContext = this;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        CarregarDados();
    }

    // MENSAGENS
    private void MostrarMensagem(string mensagem, bool erro)
    {
        ErrorMessage = mensagem;
        IsErrorMessageVisible = true;

        if (erro)
        {
            MessageColor = Color.FromArgb("#B91C1C");
            MessageBackgroundColor = Color.FromArgb("#FEE2E2");
        }
        else
        {
            MessageColor = Color.FromArgb("#15803D");
            MessageBackgroundColor = Color.FromArgb("#DCFCE7");
        }
    }

    private void EsconderMensagem()
    {
        IsErrorMessageVisible = false;
        ErrorMessage = "";
    }

    // CARREGAR DADOS
    private void CarregarDados()
    {
        if (_carregando)
            return;

        _carregando = true;

        try
        {
            if (Login.idUsuario <= 0 ||
                !string.Equals(
                    service.Cargo(Login.idUsuario)?.Trim(),
                    "representante",
                    StringComparison.OrdinalIgnoreCase))
            {
                MostrarMensagem(
                    "Somente representantes podem gerenciar os times.",
                    true
                );

                MainThread.BeginInvokeOnMainThread(VoltarPagina);
                return;
            }

            var sala = service.BuscarDadosSala(Login.idUsuario);

            if (sala == null)
            {
                MostrarMensagem("Não foi possível encontrar sua sala.", true);
                return;
            }

            NomeSala = sala.NomeSala;
            OnPropertyChanged(nameof(NomeSala));

            CarregarTimes();
            CarregarModalidades();

            AlunosDisponiveis.Clear();
            AlunoPicker.SelectedItem = null;
            InformacaoTimeLabel.Text = "";
        }
        catch (Exception ex)
        {
            MostrarMensagem(
                "Erro ao carregar os dados: " + ex.Message,
                true
            );
        }
        finally
        {
            _carregando = false;
        }
    }

    // CARREGAR TIMES
    private void CarregarTimes()
    {
        var resultado = service.BuscarTimesGerenciamento(Login.idUsuario);

        Times.Clear();

        foreach (var time in resultado)
        {
            Times.Add(time);
        }

        OnPropertyChanged(nameof(QuantidadeTimes));
    }

    // CARREGAR MODALIDADES
    private void CarregarModalidades()
    {
        var resultado = service.BuscarModalidadesDisponiveis(Login.idUsuario);

        ModalidadesDisponiveis.Clear();

        foreach (var modalidade in resultado)
        {
            ModalidadesDisponiveis.Add(modalidade);
        }

        ModalidadePicker.SelectedItem = null;
    }

    // CRIAR TIME
    private void CriarTime_Clicked(object sender, EventArgs e)
    {
        EsconderMensagem();

        if (ModalidadePicker.SelectedItem is not DadosModalidadeTime modalidade)
        {
            MostrarMensagem("Selecione uma modalidade.", true);
            return;
        }

        try
        {
            service.CriarTimeRepresentante(
                Login.idUsuario,
                modalidade.Id
            );

            MostrarMensagem(
                $"Time de {modalidade.Nome} criado com sucesso!",
                false
            );

            CarregarTimes();
            CarregarModalidades();

            TimePicker.SelectedItem = null;
            AlunoPicker.SelectedItem = null;
            AlunosDisponiveis.Clear();
            InformacaoTimeLabel.Text = "";
        }
        catch (Exception ex)
        {
            MostrarMensagem(ex.Message, true);
        }
    }

    // QUANDO SELECIONAR UM TIME
    private void TimePicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        EsconderMensagem();

        AlunosDisponiveis.Clear();
        AlunoPicker.SelectedItem = null;

        if (TimePicker.SelectedItem is not DadosTimeGerenciamento time)
        {
            InformacaoTimeLabel.Text = "";
            return;
        }

        try
        {
            if (time.VagasDisponiveis <= 0)
            {
                InformacaoTimeLabel.Text = "Este time já atingiu o limite de jogadores.";
                return;
            }

            InformacaoTimeLabel.Text =
                $"{time.VagasDisponiveis} vagas disponíveis de {time.LimiteJogadores}.";

            var resultado = service.BuscarAlunosDisponiveisTime(
                Login.idUsuario,
                time.Id
            );

            foreach (var aluno in resultado)
            {
                AlunosDisponiveis.Add(aluno);
            }

            if (AlunosDisponiveis.Count == 0)
            {
                InformacaoTimeLabel.Text +=
                    " Não há alunos disponíveis e compatíveis para adicionar.";
            }
        }
        catch (Exception ex)
        {
            MostrarMensagem(
                "Erro ao buscar alunos: " + ex.Message,
                true
            );
        }
    }

    // ADICIONAR JOGADOR
    private void AdicionarJogador_Clicked(object sender, EventArgs e)
    {
        EsconderMensagem();

        if (TimePicker.SelectedItem is not DadosTimeGerenciamento time)
        {
            MostrarMensagem("Selecione um time.", true);
            return;
        }

        if (AlunoPicker.SelectedItem is not DadosJogadorTime aluno)
        {
            MostrarMensagem("Selecione um aluno.", true);
            return;
        }

        try
        {
            service.AdicionarAlunoTime(
                Login.idUsuario,
                time.Id,
                aluno.Id
            );

            MostrarMensagem(
                $"{aluno.Nome} foi adicionado ao time {time.NomeModalidade}!",
                false
            );

            CarregarTimes();

            // Seleciona novamente o time atualizado.
            var timeAtualizado = Times.FirstOrDefault(t => t.Id == time.Id);

            TimePicker.SelectedItem = timeAtualizado;

            if (timeAtualizado != null)
            {
                AlunoPicker.SelectedItem = null;
                CarregarAlunosDoTime(timeAtualizado);
            }
        }
        catch (Exception ex)
        {
            MostrarMensagem(ex.Message, true);
        }
    }

    // ATUALIZAR ALUNOS DISPONÍVEIS
    private void CarregarAlunosDoTime(DadosTimeGerenciamento time)
    {
        AlunosDisponiveis.Clear();

        if (time.VagasDisponiveis <= 0)
        {
            InformacaoTimeLabel.Text = "Este time já atingiu o limite de jogadores.";
            return;
        }

        var resultado = service.BuscarAlunosDisponiveisTime(
            Login.idUsuario,
            time.Id
        );

        foreach (var aluno in resultado)
        {
            AlunosDisponiveis.Add(aluno);
        }

        InformacaoTimeLabel.Text =
            $"{time.VagasDisponiveis} vagas disponíveis de {time.LimiteJogadores}.";

        if (AlunosDisponiveis.Count == 0)
        {
            InformacaoTimeLabel.Text +=
                " Não há alunos disponíveis e compatíveis para adicionar.";
        }
    }

    // REMOVER JOGADOR
    private void RemoverJogador_Clicked(object sender, EventArgs e)
    {
        EsconderMensagem();

        if (sender is not Button button ||
            button.CommandParameter is not DadosJogadorTime aluno)
        {
            MostrarMensagem("Não foi possível selecionar o jogador.", true);
            return;
        }

        // O ID do time é guardado no próprio jogador.
        try
        {
            if (aluno.IdTime <= 0)
            {
                MostrarMensagem("Não foi possível identificar o time.", true);
                return;
            }

            service.RemoverAlunoTime(
                Login.idUsuario,
                aluno.IdTime,
                aluno.Id
            );

            MostrarMensagem(
                $"{aluno.Nome} foi retirado do time.",
                false
            );

            int idTimeSelecionado =
                (TimePicker.SelectedItem as DadosTimeGerenciamento)?.Id ?? 0;

            CarregarTimes();

            if (idTimeSelecionado > 0)
            {
                TimePicker.SelectedItem =
                    Times.FirstOrDefault(t => t.Id == idTimeSelecionado);

                if (TimePicker.SelectedItem is DadosTimeGerenciamento time)
                    CarregarAlunosDoTime(time);
            }
        }
        catch (Exception ex)
        {
            MostrarMensagem(
                "Erro ao retirar jogador: " + ex.Message,
                true
            );
        }
    }

    private async void Botao_Voltar(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void VoltarPagina()
    {
        await Shell.Current.GoToAsync("..");
    }
}
