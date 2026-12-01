

namespace InterClass.App
{
    public partial class EditarSenha : ContentPage
    {
        private readonly Database.Service service = new();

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

        public EditarSenha()
        {
            InitializeComponent();
            BindingContext = this;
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

        // SALVAR SENHA
        private async void SalvarSenha(object sender, EventArgs e)
        {
            EsconderMensagem();

            string senha = txtSenha.Text?.Trim() ?? "";
            string confirmarSenha = txtConfirmarSenha.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(senha) ||
                string.IsNullOrWhiteSpace(confirmarSenha))
            {
                MostrarMensagem(
                    "Preencha os dois campos de senha.",
                    true
                );

                return;
            }

            if (senha != confirmarSenha)
            {
                MostrarMensagem(
                    "As senhas não são iguais.",
                    true
                );

                return;
            }

            try
            {
                bool atualizado = service.AtualizarSenha(
                    Login.idUsuario,
                    senha
                );

                if (atualizado)
                {
                    MostrarMensagem(
                        "Sua senha foi atualizada com sucesso!",
                        false
                    );

                    txtSenha.Text = "";
                    txtConfirmarSenha.Text = "";

                    await Task.Delay(1500);

                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    MostrarMensagem(
                        "Não foi possível atualizar sua senha.",
                        true
                    );
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Erro ao atualizar senha: {ex.Message}");

                MostrarMensagem(
                    "Ocorreu um erro ao atualizar sua senha.",
                    true
                );
            }
        }

        // VOLTAR
        private async void Botao_Voltar(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
