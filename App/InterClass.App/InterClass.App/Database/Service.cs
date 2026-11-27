using BCrypt.Net;
using MySqlConnector;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using static InterClass.App.MainPage;

namespace InterClass.App.Database
{
    public class DadosSala
    {
        public int Posicao { get; set; }
        public int IdSala { get; set; }
        public string NomeSala { get; set; }
        public int QuantidadeAlunos { get; set; }
    }

    public class DadosClassificacao
    {
        public int Posicao { get; set; }
        public int IdSala { get; set; }
        public string NomeSala { get; set; } = "";
        public int Pontos { get; set; }

        public bool IsMinhaSala { get; set; }

        public string PosicaoFormatada => $"{Posicao}º";

        public string PontosFormatados => $"{Pontos} pontos";

        public string CorFundo =>
            IsMinhaSala ? "#FFF1E6" : "#FFFFFF";

        public string CorBorda =>
            IsMinhaSala ? "#F97316" : "#E2E8F0";

        public string CorPosicao =>
            IsMinhaSala ? "#F97316" : "#64748B";

        public string Identificacao =>
            IsMinhaSala ? "MINHA SALA" : "";
    }
    public class DadosAluno
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Modalidades { get; set; }
    }
    public class DadosJogo
    {
        public int Id { get; set; }
        public string Modalidade { get; set; }
        public string TimeA { get; set; }
        public string TimeB { get; set; }
        public DateTime Dia { get; set; }
        public TimeSpan Horario { get; set; }
        public string Quadra { get; set; }
        public string Status { get; set; }
        public bool IsMinhaSala { get; set; }

        public DateTime DataHora => Dia.Date.Add(Horario);

        public string DiaFormatado =>
            Dia.ToString("dddd, dd/MM/yyyy",
                new System.Globalization.CultureInfo("pt-BR"));

        public string HorarioFormatado =>
            Horario.ToString(@"hh\:mm");

        public string CorFundo =>
            IsMinhaSala ? "#FFF1E6" :
            DataHora < DateTime.Now ? "#F1F5F9" : "#FFFFFF";

        public string CorBorda =>
            IsMinhaSala ? "#F97316" : "#E2E8F0";

        public string Identificacao =>
            IsMinhaSala ? "JOGO DA SUA SALA" : "INTERCLASSE";

        public string StatusExibicao
        {
            get
            {
                if (Status == "finalizado")
                    return "Finalizado";

                if (DataHora < DateTime.Now)
                    return "Data passada";

                return "Agendado";
            }
        }

        public string DescricaoProximoJogo =>
            $"{TimeA} × {TimeB} — {Modalidade}";

        }
    public class DadosModalidade
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string Genero { get; set; } = "";

        public ObservableCollection<DadosTimeModalidade> Times { get; set; } = new();
    }

    public class DadosTimeModalidade
    {
        public int Id { get; set; }
        public string NomeSala { get; set; } = "";

        public ObservableCollection<string> Integrantes { get; set; } = new();

        public int QuantidadeIntegrantes => Integrantes.Count;
    }
    public class DadosAlunoGerenciamento
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public long Rm { get; set; }
        public string Genero { get; set; } = "";
        public string Times { get; set; } = "";
    }

    public class DadosTimeOpcao
    {
        public int Id { get; set; }
        public string NomeSala { get; set; } = "";
        public string NomeModalidade { get; set; } = "";
        public string Genero { get; set; } = "";

        public string Descricao =>
            $"{NomeModalidade} - {NomeSala} ({Genero})";
    }
    public class DadosTimeGerenciamento
    {
        public int Id { get; set; }

        public int IdModalidade { get; set; }

        public string NomeModalidade { get; set; } = "";

        public string Genero { get; set; } = "";

        public int LimiteJogadores { get; set; }

        public ObservableCollection<DadosJogadorTime> Jogadores { get; set; } = new();

        public int QuantidadeJogadores => Jogadores.Count;

        public int VagasDisponiveis =>
            Math.Max(0, LimiteJogadores - QuantidadeJogadores);

        public string TextoJogadores =>
            $"{QuantidadeJogadores}/{LimiteJogadores} jogadores";

        public string TextoVagas =>
            $"{VagasDisponiveis} vagas disponíveis";

    }


    public class DadosJogadorTime
    {
        public int Id { get; set; }

        public int IdTime { get; set; }

        public string Nome { get; set; } = "";

        public int Rm { get; set; }

        public string Genero { get; set; } = "";
    }


    public class DadosModalidadeTime
    {
        public int Id { get; set; }

        public string Nome { get; set; } = "";

        public string Genero { get; set; } = "";

        public int MaxJogadores { get; set; }

        public string Descricao =>
            $"{Nome} - {Genero} ({MaxJogadores} jogadores)";
    }
    public class Service
    {
        private string _connectionString;

        public Service()
        {
            _connectionString =
                "Server=mainline.proxy.rlwy.net;" +
                "Port=21045;" +
                "Database=railway;" +
                "User=root;" +
                "Password=BmETEcRNGNQJJKztvnjwQmNqfhQgbxaG;" +
                "SslMode=Required;" +
                "Pooling=true;" +
                "MinimumPoolSize=1;" +
                "MaximumPoolSize=10;" +
                "ConnectionIdleTimeout=60;" +
                "ConnectionTimeout=15;";
        }
        public async Task<bool> TestarConexaoAsync()
        {
            try
            {
                using var connection =
                    new MySqlConnection(_connectionString);

                await connection.OpenAsync();

                using var cmd = new MySqlCommand(
                    "SELECT 1",
                    connection
                );

                await cmd.ExecuteScalarAsync();

                return true;
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Erro de conexão MySQL: {ex.Message}");

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Erro de conexão: {ex.Message}");

                return false;
            }
        }
        public void InserirUsuario(string nome, int idade)
        {
            using var connection =
                new MySqlConnection(_connectionString);

            connection.Open();

            using var cmd = new MySqlCommand(
                "INSERT INTO usuario (nome, idade) VALUES (@nome, @idade)",
                connection);

            cmd.Parameters.AddWithValue("@nome", nome);
            cmd.Parameters.AddWithValue("@idade", idade);

            cmd.ExecuteNonQuery();
        }

        public bool VerificarUsuario(int rm)
        {
            using var connection =
                new MySqlConnection(_connectionString);

            connection.Open();

            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM usuario WHERE rm = @rm",
                connection);

            cmd.Parameters.AddWithValue("@rm", rm);

            long count = (long)cmd.ExecuteScalar();

            return count > 0;
        }
        public bool VerificarUsuarioeSenha(int rm, string senha)
        {
            using var connection = new MySqlConnection(_connectionString);

            connection.Open();

            using var cmd = new MySqlCommand(
                "SELECT senha FROM usuario WHERE rm = @rm",
                connection);

            cmd.Parameters.AddWithValue("@rm", rm);

            var resultado = cmd.ExecuteScalar();

            if (resultado == null || resultado == DBNull.Value)
                return false;

            string senhaHash = resultado.ToString();

            return BCrypt.Net.BCrypt.Verify(senha, senhaHash);
        }


        public void InserirUsuario(string nome, string cargo)
        {
            using var connection =
                new MySqlConnection(_connectionString);
            connection.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO usuario (nome, rm, senha, cargo) VALUES (@nome, @rm, @senha, @cargo)",
                connection);
            cmd.Parameters.AddWithValue("@nome", nome);
            cmd.Parameters.AddWithValue("@cargo", cargo);
            cmd.ExecuteNonQuery();
        }

        public bool Senha(int rm)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var cmd = new MySqlCommand(
                "SELECT senha FROM usuario WHERE rm = @rm",
                connection);

            cmd.Parameters.AddWithValue("@rm", rm);

            var resultado = cmd.ExecuteScalar();

            return resultado != null &&
                   resultado != DBNull.Value &&
                   !string.IsNullOrWhiteSpace(resultado.ToString());
        }

        public string Cargo(int idUsuario)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var cmd = new MySqlCommand(
                "SELECT tipo FROM usuario WHERE id = @idUsuario",
                connection);

            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

            var resultado = cmd.ExecuteScalar();

            return resultado != null &&
                   resultado != DBNull.Value
                ? resultado.ToString().Trim()
                : "";
        }


        public string NomeUsuario(int id)
        {
            using var connection =
                new MySqlConnection(_connectionString);
            connection.Open();
            using var cmd = new MySqlCommand(
        "SELECT nome FROM usuario WHERE id = @id",
        connection);

            cmd.Parameters.AddWithValue("@id", id);

            var resultado = cmd.ExecuteScalar();

            if (resultado != null)
            {
                return resultado.ToString();
            }

            return "";
        }
        public int IdUsuario(int rm)
        {
            using var connection =
                new MySqlConnection(_connectionString);

            connection.Open();

            using var cmd = new MySqlCommand(
                "SELECT id FROM usuario WHERE rm = @rm",
                connection);

            cmd.Parameters.AddWithValue(
                "@rm",
                rm);

            var resultado =
                cmd.ExecuteScalar();

            if (resultado != null)
            {
                return Convert.ToInt32(
                    resultado);
            }

            return 0;
        }
        public int CargaCurso(int idCurso)
        {
            using var connection =
                new MySqlConnection(_connectionString);
            connection.Open();
            using var cmd = new MySqlCommand(
        "SELECT carga_horaria FROM cursos WHERE id = @id",
        connection);

            cmd.Parameters.AddWithValue("@id", idCurso);

            var resultado = cmd.ExecuteScalar();

            if (resultado != null)
            {
                return Convert.ToInt32(resultado);
            }

            return 0;
        }

        

        public DadosSala BuscarDadosSala(int idUsuario)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string sql = @"
        SELECT 
            s.id,
            s.nome,
            COUNT(u.id) AS quantidade_alunos
        FROM usuario u
        INNER JOIN sala s ON u.id_sala = s.id
        WHERE s.id = (
            SELECT id_sala
            FROM usuario
            WHERE id = @idUsuario
        )
        GROUP BY s.id, s.nome";

            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new DadosSala
                {
                    IdSala = Convert.ToInt32(reader["id"]),
                    NomeSala = reader["nome"].ToString(),
                    QuantidadeAlunos = Convert.ToInt32(reader["quantidade_alunos"])
                };
            }

            return null;
        }
         
        public DadosClassificacao BuscarClassificacaoSala(int idSala)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string sql = @"
        SELECT 
            id,
            nome,
            pontos,
            (SELECT COUNT(*) + 1
             FROM sala AS s2
             WHERE s2.pontos > s1.pontos) AS posicao
        FROM sala AS s1
        WHERE id = @idSala";

            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@idSala", idSala);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new DadosClassificacao
                {
                    Posicao = Convert.ToInt32(reader["posicao"]),
                    IdSala = Convert.ToInt32(reader["id"]),
                    NomeSala = reader["nome"].ToString(),
                    Pontos = Convert.ToInt32(reader["pontos"])
                };
            }

            return null;
        }
        public List<DadosAluno> BuscarAlunosSala(int idUsuario)
        {
            var alunos = new List<DadosAluno>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string sql = @"
        SELECT
            u.id,
            u.nome,
            '' AS modalidades
        FROM usuario u
        WHERE u.id_sala = (
            SELECT id_sala
            FROM usuario
            WHERE id = @idUsuario
        )
        ORDER BY
            CASE WHEN u.id = @idUsuario THEN 0 ELSE 1 END,
            u.nome ASC";

            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                alunos.Add(new DadosAluno
                {
                    Id = Convert.ToInt32(reader["id"]),
                    Nome = reader["nome"].ToString(),
                    Modalidades = reader["modalidades"].ToString()
                });
            }

            return alunos;
        }
        public List<DadosJogo> BuscarJogos(int idUsuario)
        {
            var jogos = new List<DadosJogo>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string sql = @"
        SELECT
            j.id,
            m.nome AS modalidade,
            sA.nome AS timeA,
            sB.nome AS timeB,
            j.dia,
            j.horario,
            j.quadra,
            j.status,

            CASE
                WHEN u.id_sala IS NOT NULL
                AND (tA.id_sala = u.id_sala OR tB.id_sala = u.id_sala)
                THEN 1
                ELSE 0
            END AS minha_sala

        FROM jogo j

        INNER JOIN modalidade m
            ON j.id_modalidade = m.id

        INNER JOIN `time` tA
            ON j.id_timeA = tA.id

        INNER JOIN `time` tB
            ON j.id_timeB = tB.id

        INNER JOIN sala sA
            ON tA.id_sala = sA.id

        INNER JOIN sala sB
            ON tB.id_sala = sB.id

        LEFT JOIN usuario u
            ON u.id = @idUsuario

        ORDER BY j.dia ASC, j.horario ASC";

            using var cmd = new MySqlCommand(sql, connection);

            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                jogos.Add(new DadosJogo
                {
                    Id = Convert.ToInt32(reader["id"]),
                    Modalidade = reader["modalidade"].ToString(),
                    TimeA = reader["timeA"].ToString(),
                    TimeB = reader["timeB"].ToString(),
                    Dia = Convert.ToDateTime(reader["dia"]),
                    Horario = reader["horario"] == DBNull.Value
                        ? TimeSpan.Zero
                        : TimeSpan.Parse(reader["horario"].ToString()),
                    Quadra = reader["quadra"].ToString(),
                    Status = reader["status"].ToString(),
                    IsMinhaSala = Convert.ToInt32(reader["minha_sala"]) == 1
                });
            }

            return jogos;
        }
        public List<DadosClassificacao> BuscarClassificacao()
        {
            var salas = new List<DadosClassificacao>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string sql = @"
    SELECT
        s1.id,
        s1.nome,
        COALESCE(s1.pontos, 0) AS pontos,

        (
            SELECT COUNT(*) + 1
            FROM sala s2
            WHERE s2.id <> 1
              AND COALESCE(s2.pontos, 0) >
                  COALESCE(s1.pontos, 0)
        ) AS posicao

    FROM sala s1

    WHERE s1.id <> 1

    ORDER BY
        COALESCE(s1.pontos, 0) DESC,
        s1.nome ASC";

            using var cmd = new MySqlCommand(sql, connection);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                salas.Add(new DadosClassificacao
                {
                    IdSala = Convert.ToInt32(reader["id"]),
                    NomeSala = reader["nome"]?.ToString() ?? "",
                    Pontos = Convert.ToInt32(reader["pontos"]),
                    Posicao = Convert.ToInt32(reader["posicao"])
                });
            }

            return salas;
        }
        public List<DadosModalidade> BuscarModalidades()
        {
            List<DadosModalidade> modalidades = new();

            using (MySqlConnection conexao = new MySqlConnection(_connectionString))
            {
                conexao.Open();

                string sql = @"
            SELECT
                m.id AS id_modalidade,
                m.nome AS nome_modalidade,
                m.genero,
                t.id AS id_time,
                s.nome AS nome_sala,
                u.id AS id_usuario,
                u.nome AS nome_usuario

            FROM modalidade m

            LEFT JOIN time t
                ON t.id_modalidade = m.id

            LEFT JOIN sala s
                ON s.id = t.id_sala
                AND s.id <> 1

            LEFT JOIN time_jogador tj
                ON tj.id_time = t.id

            LEFT JOIN usuario u
                ON u.id = tj.id_usuario

            WHERE t.id IS NULL OR s.id IS NOT NULL

            ORDER BY
                m.nome,
                m.genero,
                s.nome,
                u.nome;
        ";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                using (MySqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int idModalidade = Convert.ToInt32(reader["id_modalidade"]);

                        var modalidade = modalidades.FirstOrDefault(m => m.Id == idModalidade);

                        if (modalidade == null)
                        {
                            modalidade = new DadosModalidade
                            {
                                Id = idModalidade,
                                Nome = reader["nome_modalidade"].ToString() ?? "",
                                Genero = reader["genero"].ToString() ?? ""
                            };

                            modalidades.Add(modalidade);
                        }

                        if (reader["id_time"] == DBNull.Value)
                            continue;

                        int idTime = Convert.ToInt32(reader["id_time"]);

                        var time = modalidade.Times.FirstOrDefault(t => t.Id == idTime);

                        if (time == null)
                        {
                            time = new DadosTimeModalidade
                            {
                                Id = idTime,
                                NomeSala = reader["nome_sala"].ToString() ?? ""
                            };

                            modalidade.Times.Add(time);
                        }

                        if (reader["id_usuario"] != DBNull.Value)
                        {
                            string nomeUsuario = reader["nome_usuario"].ToString() ?? "";

                            if (!time.Integrantes.Contains(nomeUsuario))
                            {
                                time.Integrantes.Add(nomeUsuario);
                            }
                        }
                    }
                }
            }

            return modalidades;
        }

        // BUSCAR A SALA DO REPRESENTANTE
        private int ObterSalaRepresentante(
            MySqlConnection connection,
            MySqlTransaction transaction,
            int idRepresentante)
        {
            string sql = @"
        SELECT id_sala
        FROM usuario
        WHERE id = @idRepresentante
        AND tipo = 'representante'
        LIMIT 1";

            using var cmd = new MySqlCommand(sql, connection, transaction);

            cmd.Parameters.AddWithValue("@idRepresentante", idRepresentante);

            var resultado = cmd.ExecuteScalar();

            if (resultado == null || resultado == DBNull.Value)
                throw new Exception("Usuário não é um representante válido.");

            if (!int.TryParse(resultado.ToString(), out int idSala))
                throw new Exception("O representante não possui uma sala vinculada.");

            return idSala;
        }


        // BUSCAR OS TIMES DA SALA DO REPRESENTANTE
        public List<DadosTimeOpcao> BuscarTimesRepresentante(int idRepresentante)
        {
            var times = new List<DadosTimeOpcao>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            int idSala = ObterSalaRepresentante(
                connection,
                transaction,
                idRepresentante
            );

            string sql = @"
        SELECT
            t.id,
            s.nome AS nome_sala,
            m.nome AS nome_modalidade,
            m.genero
        FROM `time` t
        INNER JOIN sala s ON s.id = t.id_sala
        INNER JOIN modalidade m ON m.id = t.id_modalidade
        WHERE t.id_sala = @idSala
        AND s.id <> 1
        ORDER BY m.nome";

            using var cmd = new MySqlCommand(sql, connection, transaction);

            cmd.Parameters.AddWithValue("@idSala", idSala);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                times.Add(new DadosTimeOpcao
                {
                    Id = Convert.ToInt32(reader["id"]),
                    NomeSala = reader["nome_sala"].ToString() ?? "",
                    NomeModalidade = reader["nome_modalidade"].ToString() ?? "",
                    Genero = reader["genero"].ToString() ?? ""
                });
            }

            reader.Close();
            transaction.Commit();

            return times;
        }


        // VALIDAR SE O TIME PERTENCE À SALA E ACEITA O GÊNERO
        private void ValidarTimeAluno(
            MySqlConnection connection,
            MySqlTransaction transaction,
            int idTime,
            int idSala,
            string generoAluno)
        {
            string sql = @"
        SELECT COUNT(*)
        FROM `time` t
        INNER JOIN modalidade m ON m.id = t.id_modalidade
        WHERE t.id = @idTime
        AND t.id_sala = @idSala
        AND (
            LOWER(TRIM(m.genero)) = 'misto'
            OR LOWER(TRIM(m.genero)) = 'mista'
            OR LOWER(TRIM(m.genero)) = LOWER(TRIM(@genero))
        )";

            using var cmd = new MySqlCommand(sql, connection, transaction);

            cmd.Parameters.AddWithValue("@idTime", idTime);
            cmd.Parameters.AddWithValue("@idSala", idSala);
            cmd.Parameters.AddWithValue("@genero", generoAluno);

            int quantidade = Convert.ToInt32(cmd.ExecuteScalar());

            if (quantidade == 0)
            {
                throw new Exception(
                    "Este time não pertence à sua sala ou não aceita alunos deste gênero."
                );
            }
        }


        // CADASTRAR ALUNO
        public void CadastrarAlunoRepresentante(
            int idRepresentante,
            string nome,
            int rm,
            string genero,
            int? idTime)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new Exception("Informe o nome do aluno.");

            if (rm < 1000)
                throw new Exception("O RM deve possuir no mínimo 4 números.");

            if (string.IsNullOrWhiteSpace(genero))
                throw new Exception("Selecione o gênero do aluno.");

            genero = genero.Trim().ToLower();

            if (genero != "masculino" && genero != "feminino")
                throw new Exception("Gênero inválido.");

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                int idSala = ObterSalaRepresentante(
                    connection,
                    transaction,
                    idRepresentante
                );

                // Verifica se o RM já existe.
                string sqlVerificar = @"
            SELECT COUNT(*)
            FROM usuario
            WHERE rm = @rm";

                using var cmdVerificar = new MySqlCommand(
                    sqlVerificar,
                    connection,
                    transaction
                );

                cmdVerificar.Parameters.AddWithValue("@rm", rm);

                int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (existe > 0)
                    throw new Exception("Este RM já está cadastrado.");

                // Valida o time, caso tenha sido selecionado.
                if (idTime.HasValue && idTime.Value > 0)
                {
                    ValidarTimeAluno(
                        connection,
                        transaction,
                        idTime.Value,
                        idSala,
                        genero
                    );
                }

                // Insere o aluno automaticamente na sala do representante.
                string sqlInserir = @"
            INSERT INTO usuario
                (nome, rm, tipo, id_sala, genero)
            VALUES
                (@nome, @rm, 'aluno', @idSala, @genero)";

                using var cmdInserir = new MySqlCommand(
                    sqlInserir,
                    connection,
                    transaction
                );

                cmdInserir.Parameters.AddWithValue("@nome", nome.Trim());
                cmdInserir.Parameters.AddWithValue("@rm", rm);
                cmdInserir.Parameters.AddWithValue("@idSala", idSala);
                cmdInserir.Parameters.AddWithValue("@genero", genero);

                cmdInserir.ExecuteNonQuery();

                int idAluno = (int)cmdInserir.LastInsertedId;

                // Vincula o aluno ao time, se selecionado.
                if (idTime.HasValue && idTime.Value > 0)
                {
                    string sqlTime = @"
                INSERT INTO time_jogador
                    (id_time, id_usuario)
                VALUES
                    (@idTime, @idAluno)";

                    using var cmdTime = new MySqlCommand(
                        sqlTime,
                        connection,
                        transaction
                    );

                    cmdTime.Parameters.AddWithValue("@idTime", idTime.Value);
                    cmdTime.Parameters.AddWithValue("@idAluno", idAluno);

                    cmdTime.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        // BUSCAR ALUNOS PARA GERENCIAMENTO
        public List<DadosAlunoGerenciamento> BuscarAlunosGerenciamento(
            int idRepresentante)
        {
            var alunos = new List<DadosAlunoGerenciamento>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            int idSala = ObterSalaRepresentante(
                connection,
                transaction,
                idRepresentante
            );

            string sql = @"
        SELECT
            u.id,
            u.nome,
            u.rm,
            u.genero,
            COALESCE(
                GROUP_CONCAT(
                    DISTINCT m.nome
                    SEPARATOR ', '
                ),
                'Sem time'
            ) AS times
        FROM usuario u
        LEFT JOIN time_jogador tj ON tj.id_usuario = u.id
        LEFT JOIN `time` t ON t.id = tj.id_time
        LEFT JOIN modalidade m ON m.id = t.id_modalidade
        WHERE u.id_sala = @idSala
        AND u.tipo = 'aluno'
        GROUP BY u.id, u.nome, u.rm, u.genero
        ORDER BY u.nome";

            using var cmd = new MySqlCommand(sql, connection, transaction);

            cmd.Parameters.AddWithValue("@idSala", idSala);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                alunos.Add(new DadosAlunoGerenciamento
                {
                    Id = Convert.ToInt32(reader["id"]),
                    Rm = Convert.ToInt64(reader["rm"]),
                    Nome = reader["nome"].ToString() ?? "",
                    Genero = reader["genero"].ToString() ?? "",
                    Times = reader["times"].ToString() ?? "Sem time"
                });
            }

            reader.Close();
            transaction.Commit();

            return alunos;
        }


        // EDITAR NOME E RM DO ALUNO
        public void EditarAlunoRepresentante(
            int idRepresentante,
            int idAluno,
            string nome,
            int rm)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new Exception("Informe o nome do aluno.");

            if (rm < 1000)
                throw new Exception("O RM deve possuir no mínimo 4 números.");

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                int idSala = ObterSalaRepresentante(
                    connection,
                    transaction,
                    idRepresentante
                );

                // Confere se o aluno pertence à sala do representante.
                string sqlVerificar = @"
            SELECT COUNT(*)
            FROM usuario
            WHERE id = @idAluno
            AND id_sala = @idSala
            AND tipo = 'aluno'";

                using var cmdVerificar = new MySqlCommand(
                    sqlVerificar,
                    connection,
                    transaction
                );

                cmdVerificar.Parameters.AddWithValue("@idAluno", idAluno);
                cmdVerificar.Parameters.AddWithValue("@idSala", idSala);

                if (Convert.ToInt32(cmdVerificar.ExecuteScalar()) == 0)
                    throw new Exception("Aluno não encontrado na sua sala.");

                // Confere se outro usuário já utiliza o RM.
                string sqlRm = @"
            SELECT COUNT(*)
            FROM usuario
            WHERE rm = @rm
            AND id <> @idAluno";

                using var cmdRm = new MySqlCommand(
                    sqlRm,
                    connection,
                    transaction
                );

                cmdRm.Parameters.AddWithValue("@rm", rm);
                cmdRm.Parameters.AddWithValue("@idAluno", idAluno);

                if (Convert.ToInt32(cmdRm.ExecuteScalar()) > 0)
                    throw new Exception("Este RM já está cadastrado.");

                string sqlAtualizar = @"
            UPDATE usuario
            SET nome = @nome,
                rm = @rm
            WHERE id = @idAluno
            AND id_sala = @idSala
            AND tipo = 'aluno'";

                using var cmdAtualizar = new MySqlCommand(
                    sqlAtualizar,
                    connection,
                    transaction
                );

                cmdAtualizar.Parameters.AddWithValue("@nome", nome.Trim());
                cmdAtualizar.Parameters.AddWithValue("@rm", rm);
                cmdAtualizar.Parameters.AddWithValue("@idAluno", idAluno);
                cmdAtualizar.Parameters.AddWithValue("@idSala", idSala);

                cmdAtualizar.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        // EXCLUIR ALUNO
        public void ExcluirAlunoRepresentante(
            int idRepresentante,
            int idAluno)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                int idSala = ObterSalaRepresentante(
                    connection,
                    transaction,
                    idRepresentante
                );

                string sqlVerificar = @"
            SELECT COUNT(*)
            FROM usuario
            WHERE id = @idAluno
            AND id_sala = @idSala
            AND tipo = 'aluno'";

                using var cmdVerificar = new MySqlCommand(
                    sqlVerificar,
                    connection,
                    transaction
                );

                cmdVerificar.Parameters.AddWithValue("@idAluno", idAluno);
                cmdVerificar.Parameters.AddWithValue("@idSala", idSala);

                if (Convert.ToInt32(cmdVerificar.ExecuteScalar()) == 0)
                    throw new Exception("Aluno não encontrado na sua sala.");

                // Remove os vínculos com os times.
                string sqlVinculos = @"
            DELETE FROM time_jogador
            WHERE id_usuario = @idAluno";

                using var cmdVinculos = new MySqlCommand(
                    sqlVinculos,
                    connection,
                    transaction
                );

                cmdVinculos.Parameters.AddWithValue("@idAluno", idAluno);
                cmdVinculos.ExecuteNonQuery();

                // Remove o aluno.
                string sqlExcluir = @"
            DELETE FROM usuario
            WHERE id = @idAluno
            AND id_sala = @idSala
            AND tipo = 'aluno'";

                using var cmdExcluir = new MySqlCommand(
                    sqlExcluir,
                    connection,
                    transaction
                );

                cmdExcluir.Parameters.AddWithValue("@idAluno", idAluno);
                cmdExcluir.Parameters.AddWithValue("@idSala", idSala);

                cmdExcluir.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        public List<DadosModalidadeTime> BuscarModalidadesDisponiveis(int idRepresentante)
        {
            var modalidades = new List<DadosModalidadeTime>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            int idSala = ObterSalaRepresentante(
                connection,
                transaction,
                idRepresentante
            );

            string sql = @"
        SELECT
            m.id,
            m.nome,
            m.genero,
            m.max_jogadores
        FROM modalidade m
        WHERE NOT EXISTS (
            SELECT 1
            FROM `time` t
            WHERE t.id_modalidade = m.id
            AND t.id_sala = @idSala
        )
        ORDER BY m.nome";

            using var cmd = new MySqlCommand(sql, connection, transaction);

            cmd.Parameters.AddWithValue("@idSala", idSala);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                modalidades.Add(new DadosModalidadeTime
                {
                    Id = Convert.ToInt32(reader["id"]),
                    Nome = reader["nome"].ToString() ?? "",
                    Genero = reader["genero"].ToString() ?? "",
                    MaxJogadores = Convert.ToInt32(reader["max_jogadores"])
                });
            }

            reader.Close();
            transaction.Commit();

            return modalidades;
        }


        // CRIAR TIME PARA UMA MODALIDADE
        public void CriarTimeRepresentante(
            int idRepresentante,
            int idModalidade)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                int idSala = ObterSalaRepresentante(
                    connection,
                    transaction,
                    idRepresentante
                );

                string sqlVerificar = @"
            SELECT COUNT(*)
            FROM modalidade
            WHERE id = @idModalidade
            AND max_jogadores > 0";

                using var cmdVerificar = new MySqlCommand(
                    sqlVerificar,
                    connection,
                    transaction
                );

                cmdVerificar.Parameters.AddWithValue("@idModalidade", idModalidade);

                if (Convert.ToInt32(cmdVerificar.ExecuteScalar()) == 0)
                    throw new Exception("Modalidade não encontrada ou sem limite válido.");

                string sqlInserir = @"
            INSERT INTO `time` (id_sala, id_modalidade)
            VALUES (@idSala, @idModalidade)";

                using var cmdInserir = new MySqlCommand(
                    sqlInserir,
                    connection,
                    transaction
                );

                cmdInserir.Parameters.AddWithValue("@idSala", idSala);
                cmdInserir.Parameters.AddWithValue("@idModalidade", idModalidade);

                cmdInserir.ExecuteNonQuery();

                transaction.Commit();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                transaction.Rollback();

                throw new Exception(
                    "Sua sala já possui um time para essa modalidade."
                );
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        // BUSCAR TIMES E JOGADORES DA SALA
        public List<DadosTimeGerenciamento> BuscarTimesGerenciamento(
            int idRepresentante)
        {
            var times = new List<DadosTimeGerenciamento>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            int idSala = ObterSalaRepresentante(
                connection,
                transaction,
                idRepresentante
            );

            string sql = @"
        SELECT
            t.id AS id_time,
            m.id AS id_modalidade,
            m.nome AS nome_modalidade,
            m.genero,
            m.max_jogadores,
            u.id AS id_usuario,
            u.nome AS nome_jogador,
            u.rm,
            u.genero AS genero_jogador
        FROM `time` t
        INNER JOIN modalidade m ON m.id = t.id_modalidade
        LEFT JOIN time_jogador tj ON tj.id_time = t.id
        LEFT JOIN usuario u
            ON u.id = tj.id_usuario
            AND u.id_sala = t.id_sala
            AND u.tipo = 'aluno'
        WHERE t.id_sala = @idSala
        AND t.id_sala <> 1
        ORDER BY m.nome, u.nome";

            using var cmd = new MySqlCommand(sql, connection, transaction);

            cmd.Parameters.AddWithValue("@idSala", idSala);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int idTime = Convert.ToInt32(reader["id_time"]);

                var time = times.FirstOrDefault(t => t.Id == idTime);

                if (time == null)
                {
                    time = new DadosTimeGerenciamento
                    {
                        Id = idTime,
                        IdModalidade = Convert.ToInt32(reader["id_modalidade"]),
                        NomeModalidade = reader["nome_modalidade"].ToString() ?? "",
                        Genero = reader["genero"].ToString() ?? "",
                        LimiteJogadores = Convert.ToInt32(reader["max_jogadores"])
                    };

                    times.Add(time);
                }

                if (reader["id_usuario"] != DBNull.Value)
                {
                    time.Jogadores.Add(new DadosJogadorTime
                    {
                        Id = Convert.ToInt32(reader["id_usuario"]),
                        Nome = reader["nome_jogador"].ToString() ?? "",
                        Rm = Convert.ToInt32(reader["rm"]),
                        IdTime = idTime,
                        Genero = reader["genero_jogador"].ToString() ?? ""
                    });
                }
            }

            reader.Close();
            transaction.Commit();

            return times;
        }


        // BUSCAR ALUNOS QUE PODEM ENTRAR NO TIME
        public List<DadosJogadorTime> BuscarAlunosDisponiveisTime(
            int idRepresentante,
            int idTime)
        {
            var alunos = new List<DadosJogadorTime>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            int idSala = ObterSalaRepresentante(
                connection,
                transaction,
                idRepresentante
            );

            string sql = @"
        SELECT
            u.id,
            u.nome,
            u.rm,
            u.genero
        FROM usuario u
        INNER JOIN `time` t
            ON t.id = @idTime
            AND t.id_sala = u.id_sala
        INNER JOIN modalidade m
            ON m.id = t.id_modalidade
        WHERE u.id_sala = @idSala
        AND u.tipo = 'aluno'
        AND (
            LOWER(TRIM(m.genero)) = 'misto'
            OR LOWER(TRIM(m.genero)) = 'mista'
            OR LOWER(TRIM(m.genero)) = LOWER(TRIM(u.genero))
        )
        AND NOT EXISTS (
            SELECT 1
            FROM time_jogador tj
            WHERE tj.id_time = t.id
            AND tj.id_usuario = u.id
        )
        ORDER BY u.nome";

            using var cmd = new MySqlCommand(sql, connection, transaction);

            cmd.Parameters.AddWithValue("@idTime", idTime);
            cmd.Parameters.AddWithValue("@idSala", idSala);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                alunos.Add(new DadosJogadorTime
                {
                    Id = Convert.ToInt32(reader["id"]),
                    Nome = reader["nome"].ToString() ?? "",
                    Rm = Convert.ToInt32(reader["rm"]),
                    Genero = reader["genero"].ToString() ?? ""
                });
            }

            reader.Close();
            transaction.Commit();

            return alunos;
        }


        // ADICIONAR ALUNO AO TIME
        public void AdicionarAlunoTime(
            int idRepresentante,
            int idTime,
            int idAluno)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                int idSala = ObterSalaRepresentante(
                    connection,
                    transaction,
                    idRepresentante
                );

                // Bloqueia a linha do time durante a validação
                // para evitar ultrapassar o limite em inclusões simultâneas.
                string sqlTime = @"
            SELECT
                m.genero,
                m.max_jogadores
            FROM `time` t
            INNER JOIN modalidade m ON m.id = t.id_modalidade
            WHERE t.id = @idTime
            AND t.id_sala = @idSala
            FOR UPDATE";

                using var cmdTime = new MySqlCommand(
                    sqlTime,
                    connection,
                    transaction
                );

                cmdTime.Parameters.AddWithValue("@idTime", idTime);
                cmdTime.Parameters.AddWithValue("@idSala", idSala);

                string generoModalidade = "";
                int limite = 0;

                using (var reader = cmdTime.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new Exception("Time não encontrado na sua sala.");

                    generoModalidade = reader["genero"].ToString() ?? "";
                    limite = Convert.ToInt32(reader["max_jogadores"]);
                }

                string sqlAluno = @"
            SELECT genero
            FROM usuario
            WHERE id = @idAluno
            AND id_sala = @idSala
            AND tipo = 'aluno'";

                using var cmdAluno = new MySqlCommand(
                    sqlAluno,
                    connection,
                    transaction
                );

                cmdAluno.Parameters.AddWithValue("@idAluno", idAluno);
                cmdAluno.Parameters.AddWithValue("@idSala", idSala);

                var resultadoGenero = cmdAluno.ExecuteScalar();

                if (resultadoGenero == null || resultadoGenero == DBNull.Value)
                    throw new Exception("Aluno não encontrado na sua sala.");

                string generoAluno = resultadoGenero.ToString() ?? "";

                bool modalidadeMista =
                    generoModalidade.Trim().Equals(
                        "misto",
                        StringComparison.OrdinalIgnoreCase
                    ) ||
                    generoModalidade.Trim().Equals(
                        "mista",
                        StringComparison.OrdinalIgnoreCase
                    );

                if (!modalidadeMista &&
                    !generoModalidade.Trim().Equals(
                        generoAluno.Trim(),
                        StringComparison.OrdinalIgnoreCase
                    ))
                {
                    throw new Exception(
                        "O gênero do aluno não é compatível com essa modalidade."
                    );
                }

                string sqlQuantidade = @"
            SELECT COUNT(*)
            FROM time_jogador
            WHERE id_time = @idTime";

                using var cmdQuantidade = new MySqlCommand(
                    sqlQuantidade,
                    connection,
                    transaction
                );

                cmdQuantidade.Parameters.AddWithValue("@idTime", idTime);

                int quantidade = Convert.ToInt32(
                    cmdQuantidade.ExecuteScalar()
                );

                if (quantidade >= limite)
                    throw new Exception("Esse time já atingiu o limite de jogadores.");

                string sqlDuplicado = @"
            SELECT COUNT(*)
            FROM time_jogador
            WHERE id_time = @idTime
            AND id_usuario = @idAluno";

                using var cmdDuplicado = new MySqlCommand(
                    sqlDuplicado,
                    connection,
                    transaction
                );

                cmdDuplicado.Parameters.AddWithValue("@idTime", idTime);
                cmdDuplicado.Parameters.AddWithValue("@idAluno", idAluno);

                if (Convert.ToInt32(cmdDuplicado.ExecuteScalar()) > 0)
                    throw new Exception("Esse aluno já está nesse time.");

                string sqlInserir = @"
            INSERT INTO time_jogador (id_time, id_usuario)
            VALUES (@idTime, @idAluno)";

                using var cmdInserir = new MySqlCommand(
                    sqlInserir,
                    connection,
                    transaction
                );

                cmdInserir.Parameters.AddWithValue("@idTime", idTime);
                cmdInserir.Parameters.AddWithValue("@idAluno", idAluno);

                cmdInserir.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        // REMOVER ALUNO DO TIME
        public void RemoverAlunoTime(
            int idRepresentante,
            int idTime,
            int idAluno)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                int idSala = ObterSalaRepresentante(
                    connection,
                    transaction,
                    idRepresentante
                );

                string sql = @"
            DELETE tj
            FROM time_jogador tj
            INNER JOIN `time` t ON t.id = tj.id_time
            INNER JOIN usuario u ON u.id = tj.id_usuario
            WHERE tj.id_time = @idTime
            AND tj.id_usuario = @idAluno
            AND t.id_sala = @idSala
            AND u.id_sala = @idSala
            AND u.tipo = 'aluno'";

                using var cmd = new MySqlCommand(sql, connection, transaction);

                cmd.Parameters.AddWithValue("@idTime", idTime);
                cmd.Parameters.AddWithValue("@idAluno", idAluno);
                cmd.Parameters.AddWithValue("@idSala", idSala);

                int removidos = cmd.ExecuteNonQuery();

                if (removidos == 0)
                    throw new Exception("Não foi possível encontrar esse jogador no time.");

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        public int QuantidadeTimes(int idUsuario)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var cmd = new MySqlCommand(
                @"SELECT s.qtdtimes
          FROM usuario u
          INNER JOIN sala s ON u.id_sala = s.id
          WHERE u.id = @idUsuario",
                connection);

            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

            var resultado = cmd.ExecuteScalar();

            return resultado != null && resultado != DBNull.Value
                ? Convert.ToInt32(resultado)
                : 0;
        }
        public bool AtualizarSenha(int idUsuario, string novaSenha)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var cmd = new MySqlCommand(
                "UPDATE usuario SET senha = @senha WHERE id = @idUsuario",
                connection);

            cmd.Parameters.AddWithValue("@senha", novaSenha);
            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

            return cmd.ExecuteNonQuery() > 0;
        }

    }
}