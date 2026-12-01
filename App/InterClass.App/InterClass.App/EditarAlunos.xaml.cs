
using InterClass.App.Database;
using System.Collections.ObjectModel;

namespace InterClass.App;

public partial class EditarAlunos : ContentPage
{
    private readonly Service service = new();

    private int idAlunoEdicao = 0;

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

    public ObservableCollection<DadosAlunoGerenciamento> Alunos { get; set; } = new();

    private List<DadosTimeOpcao> TimesDisponiveis = new();

    // MENSAGEM DE ERRO OU SUCESSO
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

    public EditarAlunos()
    {
        InitializeComponent();

        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CarregarDadosAsync();
    }

    // EXIBIR MENSAGEM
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

    // ESCONDER MENSAGEM
    private void EsconderMensagem()
    {
        IsErrorMessageVisible = false;
        ErrorMessage = "";
    }

    // CARREGAR DADOS
    private async Task CarregarDadosAsync()
    {
        try
        {
            if (Login.idUsuario <= 0)
            {
                MostrarMensagem(
                    "Nenhum usuário está conectado.",
                    true
                );

                VoltarPagina();
                return;
            }

            // Buscar cargo em background para não travar a UI
            string cargo = await Task.Run(() =>
                service.Cargo(Login.idUsuario));

            if (!string.Equals(
                cargo?.Trim(),
                "representante",
                StringComparison.OrdinalIgnoreCase))
            {
                MostrarMensagem(
                    "Somente representantes podem gerenciar os alunos.",
                    true
                );

                VoltarPagina();
                return;
            }

            // Buscar dados da sala em background
            var sala = await Task.Run(() =>
                service.BuscarDadosSala(Login.idUsuario));

            if (sala == null)
            {
                MostrarMensagem(
                    "Não foi possível encontrar sua sala.",
                    true
                );

                return;
            }

            NomeSala = sala.NomeSala;

            // BUSCAR TIMES DA SALA em background
            try
            {
                TimesDisponiveis = await Task.Run(() =>
                    service.BuscarTimesRepresentante(Login.idUsuario));

                TimePicker.ItemsSource = TimesDisponiveis;

                TimePicker.ItemDisplayBinding = new Binding(
                    nameof(DadosTimeOpcao.Descricao)
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Erro ao carregar times: " + ex.Message);
            }

            // BUSCAR ALUNOS - sempre tenta mesmo que times falhe
            await CarregarAlunosAsync();
        }
        catch (Exception ex)
        {
            MostrarMensagem(
                "Erro ao carregar dados: " + ex.Message,
                true
            );

            // Mesmo com erro nos dados iniciais, tenta carregar alunos
            try
            {
                await CarregarAlunosAsync();
            }
            catch { }
        }
    }

    // CARREGAR LISTA
    private async Task CarregarAlunosAsync()
    {
        try
        {
            var resultado = await Task.Run(() =>
                service.BuscarAlunosGerenciamento(Login.idUsuario));

            Alunos.Clear();

            foreach (var aluno in resultado)
            {
                Alunos.Add(aluno);
            }

            QuantidadeLabel.Text = $"{Alunos.Count} alunos";
        }
        catch (Exception ex)
        {
            MostrarMensagem(
                "Erro ao carregar alunos: " + ex.Message,
                true
            );
        }
    }

    // CADASTRAR OU EDITAR
    private async void SalvarAluno_Clicked(object sender, EventArgs e)
    {
        EsconderMensagem();

        string nome = NomeEntry.Text?.Trim() ?? "";
        string rmTexto = RmEntry.Text?.Trim() ?? "";

        // VALIDAR NOME
        if (string.IsNullOrWhiteSpace(nome))
        {
            MostrarMensagem(
                "Informe o nome do aluno.",
                true
            );

            NomeEntry.Focus();
            return;
        }

        // VALIDAR RM
        if (!int.TryParse(rmTexto, out int rm) || rm < 1000)
        {
            MostrarMensagem(
                "O RM deve possuir pelo menos 4 números.",
                true
            );

            RmEntry.Focus();
            return;
        }

        try
        {
            // MODO DE EDIÇÃO
            if (idAlunoEdicao > 0)
            {
                service.EditarAlunoRepresentante(
                    Login.idUsuario,
                    idAlunoEdicao,
                    nome,
                    rm
                );

                MostrarMensagem(
                    "Aluno atualizado com sucesso!",
                    false
                );
            }
            // MODO DE CADASTRO
            else
            {
                

                string genero = GeneroPicker.SelectedItem?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(genero))
                {
                    MostrarMensagem(
                        "Selecione o gênero do aluno.",
                        true
                    );

                    GeneroPicker.Focus();
                    return;
                }

                var timeSelecionado =
                    TimePicker.SelectedItem as DadosTimeOpcao;

                int? idTime = timeSelecionado?.Id;

                service.CadastrarAlunoRepresentante(
                    Login.idUsuario,
                    nome,
                    rm,
                    genero,
                    idTime
                );

                MostrarMensagem(
                    "Aluno cadastrado com sucesso!",
                    false
                );
            }

            LimparFormulario();

            await CarregarAlunosAsync();
        }
        catch (Exception ex)
        {
            MostrarMensagem(
                ex.Message,
                true
            );
        }
    }

    // EDITAR ALUNO
    private void Editar_Clicked(object sender, EventArgs e)
    {
        EsconderMensagem();

        if (sender is not Button button ||
            button.CommandParameter is not DadosAlunoGerenciamento aluno)
        {
            MostrarMensagem(
                "Não foi possível selecionar o aluno.",
                true
            );

            return;
        }

        idAlunoEdicao = aluno.Id;

        TituloFormulario.Text = "Editar aluno";

        NomeEntry.Text = aluno.Nome;

        RmEntry.Text = aluno.Rm.ToString();

        // OCULTAR CAMPOS QUE NÃO SERÃO EDITADOS
        GeneroContainer.IsVisible = false;
        TimeContainer.IsVisible = false;

        SalvarButton.Text = "Salvar alterações";

        CancelarButton.IsVisible = true;

        NomeEntry.Focus();
    }

    // EXCLUIR ALUNO SEM CONFIRMAÇÃO
    private async void Excluir_Clicked(object sender, EventArgs e)
    {
        EsconderMensagem();

        if (sender is not Button button ||
            button.CommandParameter is not DadosAlunoGerenciamento aluno)
        {
            MostrarMensagem(
                "Não foi possível selecionar o aluno.",
                true
            );

            return;
        }

        try
        {
            service.ExcluirAlunoRepresentante(
                Login.idUsuario,
                aluno.Id
            );

            // SE ESTIVER EDITANDO O ALUNO EXCLUÍDO
            if (idAlunoEdicao == aluno.Id)
            {
                LimparFormulario();
            }

            await CarregarAlunosAsync();

            MostrarMensagem(
                $"Aluno {aluno.Nome} excluído com sucesso!",
                false
            );
        }
        catch (Exception ex)
        {
            MostrarMensagem(
                "Erro ao excluir aluno: " + ex.Message,
                true
            );
        }
    }

    // CANCELAR EDIÇÃO
    private void CancelarEdicao_Clicked(object sender, EventArgs e)
    {
        EsconderMensagem();

        LimparFormulario();
    }

    // LIMPAR FORMULÁRIO
    private void LimparFormulario()
    {
        idAlunoEdicao = 0;

        NomeEntry.Text = "";
        RmEntry.Text = "";

        GeneroPicker.SelectedItem = null;
        TimePicker.SelectedItem = null;

        TituloFormulario.Text = "Cadastrar aluno";

        GeneroContainer.IsVisible = true;
        TimeContainer.IsVisible = true;

        SalvarButton.Text = "Cadastrar aluno";

        CancelarButton.IsVisible = false;
    }

    // VOLTAR
    private async void Botao_Voltar(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void VoltarPagina()
    {
        await Shell.Current.GoToAsync("..");
    }
    private async void IrGerenciarTimes(object sender, EventArgs e)
{
    await Shell.Current.GoToAsync(nameof(GerenciarTimes));
}
}
