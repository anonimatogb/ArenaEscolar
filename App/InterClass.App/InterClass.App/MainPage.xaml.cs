
using System.Collections;
using System.Reflection;
using System.Windows.Input;
using System.Linq;

namespace InterClass.App
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            LoginCommand = new Command(async () =>
            {
                if (Login.idUsuario == 0)
                {
                    await Shell.Current.GoToAsync(nameof(Login));
                    return;
                }

                if (IsSairVisible)
                {
                    FecharMenu();
                    return;
                }

                var service = new Database.Service();

                string cargo = service.Cargo(Login.idUsuario);

                System.Diagnostics.Debug.WriteLine(
                    $"Cargo encontrado no banco: [{cargo}]"
                );

                IsEditarSenhaVisible =
                    string.Equals(
                        cargo?.Trim(),
                        "representante",
                        StringComparison.OrdinalIgnoreCase
                    );

                IsSairVisible = true;
            });

            SairCommand = new Command(() =>
            {
                Login.idUsuario = 0;
                Login.nomeUsuario = "";

                NomeLogin = "Fazer Login";
                IsLoggedIn = false;

                MinhaSala = "Faça o login para ver informações sobre sua sala";
                NumeroAlunos_MS = 0;
                Qnd_Times_MS = "0";
                PosicaoMinhaSala = "Faça login para ver sua posição";

                FecharMenu();

                IsConfirmarSaidaVisible = false;

                CarregarMinhaSala();
                CarregarProximoJogo();
                CarregarClassificacao();

                OnPropertyChanged(nameof(WelcomeMessage));
            });

            ConfirmarSaidaCommand = new Command(() =>
            {
                Login.idUsuario = 0;
                Login.nomeUsuario = "";

                NomeLogin = "Fazer Login";
                IsLoggedIn = false;

                MinhaSala = "Faça o login para ver informações sobre sua sala";
                NumeroAlunos_MS = 0;
                Qnd_Times_MS = "0";
                PosicaoMinhaSala = "Faça login para ver sua posição";

                FecharMenu();

                IsConfirmarSaidaVisible = false;

                CarregarMinhaSala();
                CarregarProximoJogo();
                CarregarClassificacao();

                OnPropertyChanged(nameof(WelcomeMessage));
            });

            BindingContext = this;
        }


        // COMANDOS

        public Command LoginCommand { get; set; }
        public Command SairCommand { get; set; }
        public Command ConfirmarSaidaCommand { get; set; }


        // FECHAR MENU DE OPÇÕES


        private void FecharMenu()
        {
            IsSairVisible = false;
            IsEditarSenhaVisible = false;
        }



        // VISIBILIDADE DOS BOTÕES

        private bool _isEditarSenhaVisible;

        public bool IsEditarSenhaVisible
        {
            get => _isEditarSenhaVisible;
            set
            {
                _isEditarSenhaVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _isSairVisible;

        public bool IsSairVisible
        {
            get => _isSairVisible;
            set
            {
                _isSairVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _isConfirmarSaidaVisible;

        public bool IsConfirmarSaidaVisible
        {
            get => _isConfirmarSaidaVisible;
            set
            {
                _isConfirmarSaidaVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _temJogosFuturos;

        public bool TemJogosFuturos
        {
            get => _temJogosFuturos;
            set
            {
                _temJogosFuturos = value;
                OnPropertyChanged();
            }
        }


        // MENSAGEM DE BOAS-VINDAS

        public string WelcomeMessage
        {
            get
            {
                if (Login.idUsuario == 0)
                    return "Bem-vindo ao InterClass!";

                return $"Olá, {Login.nomeUsuario}!";
            }
        }


        // INFORMAÇÕES DA SALA

        private string _minhaSala =
            "Faça o login para ver informações sobre sua sala";

        public string MinhaSala
        {
            get => _minhaSala;
            set
            {
                _minhaSala = value;
                OnPropertyChanged();
            }
        }

        private int _numeroAlunos_MS;

        public int NumeroAlunos_MS
        {
            get => _numeroAlunos_MS;
            set
            {
                _numeroAlunos_MS = value;
                OnPropertyChanged();
            }
        }

        private string _qndTimes_MS = "0";

        public string Qnd_Times_MS
        {
            get => _qndTimes_MS;
            set
            {
                _qndTimes_MS = value;
                OnPropertyChanged();
            }
        }

        private string _posicaoMinhaSala =
            "Faça login para ver sua posição";

        public string PosicaoMinhaSala
        {
            get => _posicaoMinhaSala;
            set
            {
                _posicaoMinhaSala = value;
                OnPropertyChanged();
            }
        }


        // INFORMAÇÕES DO PRIMEIRO JOGO

        private string _modalidadePJ = "Carregando...";

        public string Modalidade_PJ
        {
            get => _modalidadePJ;
            set
            {
                _modalidadePJ = value;
                OnPropertyChanged();
            }
        }

        private string _time1PJ = "-";

        public string Time1_PJ
        {
            get => _time1PJ;
            set
            {
                _time1PJ = value;
                OnPropertyChanged();
            }
        }

        private string _time2PJ = "-";

        public string Time2_PJ
        {
            get => _time2PJ;
            set
            {
                _time2PJ = value;
                OnPropertyChanged();
            }
        }

        private string _diaHorarioLocal = "";

        public string Dia_Horario_Local
        {
            get => _diaHorarioLocal;
            set
            {
                _diaHorarioLocal = value;
                OnPropertyChanged();
            }
        }

        private string _dataHorarioPJ = "";

        public string Data_Horario_PJ
        {
            get => _dataHorarioPJ;
            set
            {
                _dataHorarioPJ = value;
                OnPropertyChanged();
            }
        }

        private string _localPJ = "";

        public string Local_PJ
        {
            get => _localPJ;
            set
            {
                _localPJ = value;
                OnPropertyChanged();
            }
        }


        // INFORMAÇÕES DO SEGUNDO JOGO

        private string _modalidadePJ2 = "";

        public string Modalidade_PJ2
        {
            get => _modalidadePJ2;
            set
            {
                _modalidadePJ2 = value;
                OnPropertyChanged();
            }
        }

        private string _time1PJ2 = "";

        public string Time1_PJ2
        {
            get => _time1PJ2;
            set
            {
                _time1PJ2 = value;
                OnPropertyChanged();
            }
        }

        private string _time2PJ2 = "";

        public string Time2_PJ2
        {
            get => _time2PJ2;
            set
            {
                _time2PJ2 = value;
                OnPropertyChanged();
            }
        }

        private string _dataHorarioPJ2 = "";

        public string Data_Horario_PJ2
        {
            get => _dataHorarioPJ2;
            set
            {
                _dataHorarioPJ2 = value;
                OnPropertyChanged();
            }
        }

        private string _localPJ2 = "";

        public string Local_PJ2
        {
            get => _localPJ2;
            set
            {
                _localPJ2 = value;
                OnPropertyChanged();
            }
        }

        private bool _temProximoJogo;

        public bool TemProximoJogo
        {
            get => _temProximoJogo;
            set
            {
                _temProximoJogo = value;
                OnPropertyChanged();
            }
        }


        // CLASSIFICAÇÃO - PÓDIO

        private string _sala1lugar = "-";

        public string Sala1lugar
        {
            get => _sala1lugar;
            set
            {
                _sala1lugar = value;
                OnPropertyChanged();
            }
        }

        private string _ptsSala1lugar = "0 pts";

        public string Pts_Sala1lugar
        {
            get => _ptsSala1lugar;
            set
            {
                _ptsSala1lugar = value;
                OnPropertyChanged();
            }
        }

        private string _sala2lugar = "-";

        public string Sala2lugar
        {
            get => _sala2lugar;
            set
            {
                _sala2lugar = value;
                OnPropertyChanged();
            }
        }

        private string _ptsSala2lugar = "0 pts";

        public string Pts_Sala2lugar
        {
            get => _ptsSala2lugar;
            set
            {
                _ptsSala2lugar = value;
                OnPropertyChanged();
            }
        }

        private string _sala3lugar = "-";

        public string Sala3lugar
        {
            get => _sala3lugar;
            set
            {
                _sala3lugar = value;
                OnPropertyChanged();
            }
        }

        private string _ptsSala3lugar = "0 pts";

        public string Pts_Sala3lugar
        {
            get => _ptsSala3lugar;
            set
            {
                _ptsSala3lugar = value;
                OnPropertyChanged();
            }
        }

        private Color _corFundoSala1 = Colors.White;

        public Color CorFundoSala1
        {
            get => _corFundoSala1;
            set
            {
                _corFundoSala1 = value;
                OnPropertyChanged();
            }
        }

        private Color _corFundoSala2 = Colors.White;

        public Color CorFundoSala2
        {
            get => _corFundoSala2;
            set
            {
                _corFundoSala2 = value;
                OnPropertyChanged();
            }
        }

        private Color _corFundoSala3 = Colors.White;

        public Color CorFundoSala3
        {
            get => _corFundoSala3;
            set
            {
                _corFundoSala3 = value;
                OnPropertyChanged();
            }
        }


        // BUSCAR PRÓXIMOS JOGOS

        private void CarregarProximoJogo()
        {
            try
            {
                var service = new Database.Service();

                var jogos = service.BuscarJogos(Login.idUsuario);

                var proximosJogos = jogos
                    .Where(j =>
                        string.Equals(
                            j.Status?.Trim(),
                            "agendado",
                            StringComparison.OrdinalIgnoreCase
                        )
                        && j.DataHora >= DateTime.Now
                    )
                    .GroupBy(j => new
                    {
                        j.DataHora,
                        j.Modalidade,
                        j.TimeA,
                        j.TimeB,
                        j.Quadra
                    })
                    .Select(g => g.First())
                    .OrderBy(j => j.DataHora)
                    .Take(2)
                    .ToList();

                TemJogosFuturos = proximosJogos.Count > 0;
                TemProximoJogo = proximosJogos.Count > 0;

                if (proximosJogos.Count == 0)
                {
                    Modalidade_PJ = "Nenhum jogo futuro";
                    Time1_PJ = "";
                    Time2_PJ = "";

                    Dia_Horario_Local = "Aguardando novos confrontos";

                    Data_Horario_PJ = "";
                    Local_PJ = "";

                    Modalidade_PJ2 = "";
                    Time1_PJ2 = "";
                    Time2_PJ2 = "";
                    Data_Horario_PJ2 = "";
                    Local_PJ2 = "";

                    return;
                }

                // PRIMEIRO JOGO

                var primeiro = proximosJogos[0];

                Modalidade_PJ = primeiro.Modalidade;
                Time1_PJ = primeiro.TimeA;
                Time2_PJ = primeiro.TimeB;

                Dia_Horario_Local =
                    $"{primeiro.Dia:dd/MM/yyyy} às " +
                    $"{primeiro.HorarioFormatado} · " +
                    $"{primeiro.Quadra}";

                Data_Horario_PJ =
                    $"{primeiro.Dia:dd/MM/yyyy} às {primeiro.HorarioFormatado}";

                Local_PJ = primeiro.Quadra;

                // SEGUNDO JOGO

                if (proximosJogos.Count > 1)
                {
                    var segundo = proximosJogos[1];

                    Modalidade_PJ2 = segundo.Modalidade;
                    Time1_PJ2 = segundo.TimeA;
                    Time2_PJ2 = segundo.TimeB;

                    Data_Horario_PJ2 =
                        $"{segundo.Dia:dd/MM/yyyy} às {segundo.HorarioFormatado}";

                    Local_PJ2 = segundo.Quadra;
                }
                else
                {
                    Modalidade_PJ2 = "";
                    Time1_PJ2 = "";
                    Time2_PJ2 = "";
                    Data_Horario_PJ2 = "";
                    Local_PJ2 = "";
                }
            }
            catch (Exception ex)
            {
                Modalidade_PJ = "Erro ao carregar jogos";
                Time1_PJ = "-";
                Time2_PJ = "-";

                Dia_Horario_Local =
                    "Não foi possível carregar os confrontos";

                Data_Horario_PJ = "";
                Local_PJ = "";

                Modalidade_PJ2 = "";
                Time1_PJ2 = "";
                Time2_PJ2 = "";
                Data_Horario_PJ2 = "";
                Local_PJ2 = "";

                TemJogosFuturos = false;
                TemProximoJogo = false;

                System.Diagnostics.Debug.WriteLine(
                    $"Erro ao carregar jogos: {ex.Message}"
                );
            }
        }


        // CARREGAR INFORMAÇÕES DA SALA

        private void CarregarMinhaSala()
        {
            if (Login.idUsuario == 0)
            {
                MinhaSala =
                    "Faça o login para ver informações sobre sua sala";

                NumeroAlunos_MS = 0;
                Qnd_Times_MS = "0";

                return;
            }

            try
            {
                var service = new Database.Service();

                var sala = service.BuscarDadosSala(Login.idUsuario);

                if (sala != null)
                {
                    MinhaSala = sala.NomeSala;
                    NumeroAlunos_MS = sala.QuantidadeAlunos;

                    Qnd_Times_MS =
                        service.QuantidadeTimes(Login.idUsuario).ToString();
                }
                else
                {
                    MinhaSala = "Você ainda não possui uma sala vinculada";
                    NumeroAlunos_MS = 0;
                    Qnd_Times_MS = "0";
                }
            }
            catch (Exception ex)
            {
                MinhaSala = "Não foi possível carregar sua sala";
                NumeroAlunos_MS = 0;
                Qnd_Times_MS = "0";

                System.Diagnostics.Debug.WriteLine(
                    $"Erro ao carregar sala: {ex.Message}"
                );
            }
        }


        // LER PROPRIEDADES DO OBJETO DE CLASSIFICAÇÃO

        private object? ObterValor(object objeto, params string[] nomes)
        {
            foreach (string nome in nomes)
            {
                var propriedade = objeto.GetType().GetProperty(
                    nome,
                    BindingFlags.Public |
                    BindingFlags.Instance |
                    BindingFlags.IgnoreCase
                );

                if (propriedade != null)
                    return propriedade.GetValue(objeto);
            }

            return null;
        }

        private int ObterInteiro(object objeto, params string[] nomes)
        {
            var valor = ObterValor(objeto, nomes);

            if (valor == null)
                return 0;

            return Convert.ToInt32(valor);
        }

        private string ObterTexto(object objeto, params string[] nomes)
        {
            var valor = ObterValor(objeto, nomes);

            return valor?.ToString() ?? "";
        }


        // CARREGAR CLASSIFICAÇÃO

        private void CarregarClassificacao()
        {
            try
            {
                var service = new Database.Service();

                var classificacao = service.BuscarClassificacao()
                    .Cast<object>()
                    .ToList();

                int idSalaUsuario = 0;

                if (Login.idUsuario != 0)
                {
                    var dadosSala =
                        service.BuscarDadosSala(Login.idUsuario);

                    if (dadosSala != null)
                    {
                        idSalaUsuario = dadosSala.IdSala;

                        var minhaSala = classificacao.FirstOrDefault(s =>
                            ObterInteiro(s, "IdSala", "Id", "id")
                            == idSalaUsuario
                        );

                        if (minhaSala != null)
                        {
                            int posicao = ObterInteiro(
                                minhaSala,
                                "Posicao",
                                "Posição"
                            );

                            PosicaoMinhaSala =
                                $"{posicao}º lugar no ranking geral";
                        }
                        else
                        {
                            PosicaoMinhaSala =
                                "Sala não encontrada no ranking";
                        }
                    }
                    else
                    {
                        PosicaoMinhaSala = "Sala não vinculada";
                    }
                }
                else
                {
                    PosicaoMinhaSala =
                        "Faça login para ver sua posição";
                }

                // PRIMEIRO LUGAR

                if (classificacao.Count > 0)
                {
                    var sala = classificacao[0];

                    Sala1lugar = ObterTexto(
                        sala,
                        "NomeSala",
                        "Nome",
                        "nome"
                    );

                    Pts_Sala1lugar =
                        $"{ObterInteiro(sala, "Pontos", "pontos")} pts";

                    int id = ObterInteiro(
                        sala,
                        "IdSala",
                        "Id",
                        "id"
                    );

                    CorFundoSala1 =
                        id != 0 && id == idSalaUsuario
                        ? Color.FromArgb("#FFF1E6")
                        : Colors.White;
                }
                else
                {
                    Sala1lugar = "-";
                    Pts_Sala1lugar = "0 pts";
                    CorFundoSala1 = Colors.White;
                }

                // SEGUNDO LUGAR

                if (classificacao.Count > 1)
                {
                    var sala = classificacao[1];

                    Sala2lugar = ObterTexto(
                        sala,
                        "NomeSala",
                        "Nome",
                        "nome"
                    );

                    Pts_Sala2lugar =
                        $"{ObterInteiro(sala, "Pontos", "pontos")} pts";

                    int id = ObterInteiro(
                        sala,
                        "IdSala",
                        "Id",
                        "id"
                    );

                    CorFundoSala2 =
                        id != 0 && id == idSalaUsuario
                        ? Color.FromArgb("#FFF1E6")
                        : Colors.White;
                }
                else
                {
                    Sala2lugar = "-";
                    Pts_Sala2lugar = "0 pts";
                    CorFundoSala2 = Colors.White;
                }

                // TERCEIRO LUGAR

                if (classificacao.Count > 2)
                {
                    var sala = classificacao[2];

                    Sala3lugar = ObterTexto(
                        sala,
                        "NomeSala",
                        "Nome",
                        "nome"
                    );

                    Pts_Sala3lugar =
                        $"{ObterInteiro(sala, "Pontos", "pontos")} pts";

                    int id = ObterInteiro(
                        sala,
                        "IdSala",
                        "Id",
                        "id"
                    );

                    CorFundoSala3 =
                        id != 0 && id == idSalaUsuario
                        ? Color.FromArgb("#FFF1E6")
                        : Colors.White;
                }
                else
                {
                    Sala3lugar = "-";
                    Pts_Sala3lugar = "0 pts";
                    CorFundoSala3 = Colors.White;
                }
            }
            catch (Exception ex)
            {
                PosicaoMinhaSala =
                    "Não foi possível carregar o ranking";

                Sala1lugar = "-";
                Sala2lugar = "-";
                Sala3lugar = "-";

                Pts_Sala1lugar = "0 pts";
                Pts_Sala2lugar = "0 pts";
                Pts_Sala3lugar = "0 pts";

                CorFundoSala1 = Colors.White;
                CorFundoSala2 = Colors.White;
                CorFundoSala3 = Colors.White;

                System.Diagnostics.Debug.WriteLine(
                    $"Erro ao carregar classificação: {ex.Message}"
                );
            }
        }


        // ATUALIZAR PÁGINA

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (Login.idUsuario != 0)
            {
                NomeLogin = Login.nomeUsuario;
                IsLoggedIn = true;
            }
            else
            {
                NomeLogin = "Fazer Login";
                IsLoggedIn = false;

                FecharMenu();
            }

            OnPropertyChanged(nameof(WelcomeMessage));

            CarregarMinhaSala();
            CarregarProximoJogo();
            CarregarClassificacao();
        }


        // NOME DO BOTÃO DE LOGIN

        private string _nomeLogin = "Fazer Login";

        public string NomeLogin
        {
            get => _nomeLogin;
            set
            {
                if (_nomeLogin != value)
                {
                    _nomeLogin = value;
                    OnPropertyChanged();
                }
            }
        }


        // ESTADO DE LOGIN

        private bool _isLoggedIn;

        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            set
            {
                _isLoggedIn = value;
                OnPropertyChanged();
            }
        }


        // NAVEGAÇÃO

        private async void IrCalendario(object sender, EventArgs e)
        {
            FecharMenu();
            await Shell.Current.GoToAsync(nameof(Calendario));
        }

        private async void IrMinhaSala(object sender, EventArgs e)
        {
            FecharMenu();
            await Shell.Current.GoToAsync(nameof(MinhaSala));
        }

        private async void IrClassificacao(object sender, EventArgs e)
        {
            FecharMenu();
            await Shell.Current.GoToAsync(nameof(Classificacao));
        }

        private async void IrModalidade(object sender, EventArgs e)
        {
            FecharMenu();
            await Shell.Current.GoToAsync(nameof(Modalidades));
        }

        private async void IrEditarSenha(object sender, EventArgs e)
        {
            FecharMenu();
            await Shell.Current.GoToAsync(nameof(EditarSenha));
        }
    }
}
