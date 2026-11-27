using System.ComponentModel;
using System.Runtime.CompilerServices;
using InterClass.App.Database;

namespace InterClass.App
{
    public partial class ErroConexao : ContentPage
    {
        private readonly Service service = new();

        private CancellationTokenSource? _cancellationTokenSource;
        private bool _isVerificando;
        private bool _isMensagemVisible;
        private bool _botaoHabilitado = true;

        private string _mensagem = "";
        private string _statusConexao = "Aguardando conexão...";

        private Color _messageColor = Color.FromArgb("#B91C1C");
        private Color _messageBackgroundColor = Color.FromArgb("#FEE2E2");

        public bool IsVerificando
        {
            get => _isVerificando;
            set => DefinirPropriedade(ref _isVerificando, value);
        }

        public bool IsMensagemVisible
        {
            get => _isMensagemVisible;
            set => DefinirPropriedade(ref _isMensagemVisible, value);
        }

        public bool BotaoHabilitado
        {
            get => _botaoHabilitado;
            set => DefinirPropriedade(ref _botaoHabilitado, value);
        }

        public string Mensagem
        {
            get => _mensagem;
            set => DefinirPropriedade(ref _mensagem, value);
        }

        public string StatusConexao
        {
            get => _statusConexao;
            set => DefinirPropriedade(ref _statusConexao, value);
        }

        public Color MessageColor
        {
            get => _messageColor;
            set => DefinirPropriedade(ref _messageColor, value);
        }

        public Color MessageBackgroundColor
        {
            get => _messageBackgroundColor;
            set => DefinirPropriedade(ref _messageBackgroundColor, value);
        }

        public ErroConexao()
        {
            InitializeComponent();
            BindingContext = this;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            _cancellationTokenSource =
                new CancellationTokenSource();

            _ = VerificarAutomaticamente(
                _cancellationTokenSource.Token
            );
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
        }

        // VERIFICAÇÃO AUTOMÁTICA
        private async Task VerificarAutomaticamente(
            CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await VerificarConexao(cancellationToken);

                if (cancellationToken.IsCancellationRequested)
                    break;

                await Task.Delay(5000, cancellationToken)
                    .ContinueWith(_ => { });
            }
        }

        // TESTAR CONEXÃO
        private async Task VerificarConexao(
            CancellationToken cancellationToken)
        {
            if (IsVerificando)
                return;

            try
            {
                IsVerificando = true;
                BotaoHabilitado = false;
                StatusConexao = "Verificando conexão com o servidor...";

                bool conectado = await service.TestarConexaoAsync();

                if (cancellationToken.IsCancellationRequested)
                    return;

                if (conectado)
                {
                    StatusConexao = "Conexão restabelecida!";

                    await MainThread.InvokeOnMainThreadAsync(
                        async () =>
                        {
                            await Shell.Current.GoToAsync("//MainPage");
                        });
                }
                else
                {
                    MostrarMensagem(
                        "Ainda não foi possível conectar ao servidor.",
                        true
                    );

                    StatusConexao =
                        "Nova tentativa em alguns segundos.";
                }
            }
            catch (Exception)
            {
                if (!cancellationToken.IsCancellationRequested)
                {
                    MostrarMensagem(
                        "Não foi possível estabelecer conexão com o banco de dados.",
                        true
                    );

                    StatusConexao =
                        "Nova tentativa em alguns segundos.";
                }
            }
            finally
            {
                IsVerificando = false;
                BotaoHabilitado = true;
            }
        }

        // BOTÃO ATUALIZAR
        private async void Atualizar_Clicked(
            object sender,
            EventArgs e)
        {
            MostrarMensagem(
                "Tentando restabelecer a conexão...",
                false
            );

            await VerificarConexao(
                _cancellationTokenSource?.Token ?? CancellationToken.None
            );
        }

        // MENSAGENS
        private void MostrarMensagem(string mensagem, bool erro)
        {
            Mensagem = mensagem;
            IsMensagemVisible = true;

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

        // NOTIFICAÇÃO DE PROPRIEDADES
        public new event PropertyChangedEventHandler? PropertyChanged;

        private void DefinirPropriedade<T>(
    ref T campo,
    T valor,
    [CallerMemberName] string? nome = null)
        {
            if (EqualityComparer<T>.Default.Equals(campo, valor))
                return;

            campo = valor;
            OnPropertyChanged(nome);
        }
    }
}