<?php
session_start();

if (!isset($_SESSION['id_usuario']) || ($_SESSION['tipo'] ?? '') !== 'ADM') {
    header('Location: Login.php');
    exit();
}

require_once dirname(__DIR__, 3) . '/DB/database.php';
require_once __DIR__ . '/../../Controller/UsuarioController.php';
require_once __DIR__ . '/../../Controller/SalaController.php';
require_once __DIR__ . '/../../Controller/JogoController.php';
require_once __DIR__ . '/../../Model/AdministradorModel.php';
require_once __DIR__ . '/../../Model/ModalidadeM.php';

$usuarioController = new UsuarioController($pdo);
$salaController = new SalaController($pdo);
$jogoController = new JogoController($pdo);
$administradorModel = new AdministradorModel($pdo);
$mensagem = '';
$tipoMensagem = 'success';
$ancora = 'inicio';
if (!isset($_SESSION['csrf_reiniciar_ano']) || !is_string($_SESSION['csrf_reiniciar_ano'])) {
    $_SESSION['csrf_reiniciar_ano'] = bin2hex(random_bytes(32));
}
if (!isset($_SESSION['csrf_excluir_jogo']) || !is_string($_SESSION['csrf_excluir_jogo'])) {
    $_SESSION['csrf_excluir_jogo'] = bin2hex(random_bytes(32));
}
$postValue = static function (string $key): string {
    return is_string($_POST[$key] ?? null) ? $_POST[$key] : '';
};

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $acao = is_string($_POST['acao'] ?? null) ? $_POST['acao'] : '';
    $nome = is_string($_POST['nome'] ?? null) ? trim($_POST['nome']) : '';
    $senha = is_string($_POST['senha'] ?? null) ? $_POST['senha'] : '';

    switch ($acao) {
        case 'cadastrar_representante':
            $rm = is_string($_POST['rm'] ?? null) ? trim($_POST['rm']) : '';
            $idSalaEnviado = $_POST['id_sala'] ?? null;
            $idSala = is_string($idSalaEnviado)
                ? filter_var($idSalaEnviado, FILTER_VALIDATE_INT)
                : false;
            $genero = is_string($_POST['genero'] ?? null) ? $_POST['genero'] : '';
            $ancora = 'representantes';

            if (
                $nome === '' ||
                $rm === '' ||
                $idSala === false ||
                $idSala < 1 ||
                !in_array($genero, ['masculino', 'feminino'], true) ||
                strlen($senha) < 4
            ) {
                $mensagem = 'Preencha os dados corretamente. A senha deve ter pelo menos 4 caracteres.';
                $tipoMensagem = 'error';
            } elseif ($usuarioController->cadastrarRepresentante(
                $nome,
                $rm,
                $idSala,
                $genero,
                $senha
            )) {
                $mensagem = 'Representante cadastrado com sucesso.';
            } else {
                $mensagem = 'Não foi possível cadastrar. Verifique o RM e o limite de representantes da sala.';
                $tipoMensagem = 'error';
            }
            break;

        case 'cadastrar_administrador':
            $ancora = 'administradores';
            if ($nome === '' || $senha === '') {
                $mensagem = 'Preencha o nome de usuário e a senha.';
                $tipoMensagem = 'error';
            } elseif ($usuarioController->cadastrarAdministrador($nome, $senha)) {
                $mensagem = 'Administrador cadastrado com sucesso.';
            } else {
                $mensagem = 'Não foi possível cadastrar o administrador.';
                $tipoMensagem = 'error';
            }
            break;

        case 'cadastrar_modalidade':
            $ancora = 'modalidades';
            $quantidadeEnviada = $_POST['quantidade'] ?? null;
            $quantidade = is_string($quantidadeEnviada)
                ? filter_var($quantidadeEnviada, FILTER_VALIDATE_INT)
                : false;
            $genero = is_string($_POST['genero'] ?? null) ? $_POST['genero'] : '';

            if (
                $nome === '' ||
                $quantidade === false ||
                $quantidade < 1 ||
                !in_array($genero, ['Masculino', 'Feminino', 'Misto'], true)
            ) {
                $mensagem = 'Preencha os dados da modalidade corretamente.';
                $tipoMensagem = 'error';
                break;
            }

            try {
                $modalidade = new Modalidade($pdo);
                $modalidade->nome = $nome;
                $modalidade->quantidade = $quantidade;
                $modalidade->genero = $genero;

                if ($modalidade->existeComMesmasCaracteristicas()) {
                    $mensagem = 'Já existe uma modalidade com esse nome e gênero.';
                    $tipoMensagem = 'error';
                } elseif ($modalidade->salvar()) {
                    $mensagem = 'Modalidade cadastrada com sucesso.';
                } else {
                    $mensagem = 'Não foi possível cadastrar a modalidade.';
                    $tipoMensagem = 'error';
                }
            } catch (PDOException $e) {
                error_log('Erro ao cadastrar modalidade pelo painel ADM: ' . $e->getMessage());
                $mensagem = 'Não foi possível cadastrar a modalidade no banco de dados.';
                $tipoMensagem = 'error';
            }
            break;



        case 'agendar_jogo':
            $ancora = 'jogos';
            $mensagem = $jogoController->cadastrar([
                'id_modalidade' => $postValue('id_modalidade'),
                'id_salaA' => $postValue('id_salaA'),
                'id_salaB' => $postValue('id_salaB'),
                'dia' => $postValue('dia'),
                'horario' => $postValue('horario'),
                'quadra' => $postValue('quadra'),
            ]);
            $tipoMensagem = strpos($mensagem, 'sucesso') !== false ? 'success' : 'error';
            break;

        case 'registrar_placar':
            $ancora = 'jogos';
            $mensagem = $jogoController->registrarPlacar([
                'id_jogo' => $postValue('id_jogo'),
                'gols_pts_a' => $postValue('gols_pts_a'),
                'gols_pts_b' => $postValue('gols_pts_b'),
            ]);
            $tipoMensagem = strpos($mensagem, 'sucesso') !== false ? 'success' : 'error';
            break;

        case 'excluir_jogo':
            $ancora = 'jogos';
            $token = $_POST['csrf_token'] ?? null;

            if (
                !is_string($token) ||
                !hash_equals($_SESSION['csrf_excluir_jogo'], $token)
            ) {
                $mensagem = 'Solicitação inválida ou expirada. Atualize a página e tente novamente.';
                $tipoMensagem = 'error';
                break;
            }

            $mensagem = $jogoController->excluir($_POST);
            $tipoMensagem = strpos($mensagem, 'sucesso') !== false ? 'success' : 'error';
            $_SESSION['csrf_excluir_jogo'] = bin2hex(random_bytes(32));
            break;

        case 'reiniciar_ano':
            $ancora = 'reiniciar-ano';
            $token = $_POST['csrf_token'] ?? null;

            if (
                !is_string($token) ||
                !hash_equals($_SESSION['csrf_reiniciar_ano'], $token)
            ) {
                $mensagem = 'Solicitação inválida ou expirada. Atualize a página e tente novamente.';
                $tipoMensagem = 'error';
                break;
            }

            if ($postValue('confirmacao') !== 'REINICIAR') {
                $mensagem = 'Digite REINICIAR para confirmar a operação.';
                $tipoMensagem = 'error';
                break;
            }

            try {
                $administradorModel->reiniciarAnoLetivo();
                $mensagem = 'Ano reiniciado. Times, jogos, representantes e alunos foram removidos; administradores, salas e modalidades foram mantidos.';
            } catch (Throwable $e) {
                error_log('Erro ao reiniciar o ano letivo pelo painel ADM: ' . $e->getMessage());
                $mensagem = 'Não foi possível reiniciar o ano. Nenhum dado foi alterado.';
                $tipoMensagem = 'error';
            }

            $_SESSION['csrf_reiniciar_ano'] = bin2hex(random_bytes(32));
            break;

     case 'cadastrar_sala':
    $ancora = 'salas';

    $nomeSala = is_string($_POST['nome'] ?? null)
        ? trim($_POST['nome'])
        : '';

    if ($nomeSala === '') {
        $mensagem = 'Preencha o nome da sala corretamente.';
        $tipoMensagem = 'error';
        break;
    }

    try {
        $sala = new salaModel($pdo);

        if ($sala->cadastrarsala($nomeSala)) {
            $mensagem = 'Sala cadastrada com sucesso.';
            $tipoMensagem = 'success';
        } else {
            $mensagem = 'Não foi possível cadastrar a sala.';
            $tipoMensagem = 'error';
        }

    } catch (PDOException $e) {
        error_log('Erro ao cadastrar sala: ' . $e->getMessage());
        $mensagem = 'Erro ao cadastrar sala no banco de dados.';
        $tipoMensagem = 'error';
    }

    break;

        default:
            $mensagem = 'Ação inválida.';
            $tipoMensagem = 'error';
    }

    $_SESSION['painel_adm_flash'] = [
        'mensagem' => $mensagem,
        'tipo' => $tipoMensagem,
    ];
    header('Location: inicio.php#' . $ancora);
    exit();
}

$flash = $_SESSION['painel_adm_flash'] ?? null;
unset($_SESSION['painel_adm_flash']);

$salas = $salaController->listarSalas();
$salasJogo = $jogoController->listarSalas();
$modalidades = $jogoController->listarModalidades();
$jogos = $jogoController->listar();
$escape = static function ($valor): string {
    return htmlspecialchars((string) $valor, ENT_QUOTES, 'UTF-8');
};
?>
<!DOCTYPE html>
<html lang="pt-BR">

<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Painel do professor</title>
    <link rel="stylesheet" href="../../Style/common.css">
    <link rel="stylesheet" href="../../Style/Dashboard.css?v=20261127">
        <link rel="apple-touch-icon" sizes="180x180" href="../../../CSS/img/apple-touch-icon.png">
    <link rel="icon" type="image/png" sizes="32x32" href="../../../CSS/img/favicon-32x32.png">
    <link rel="icon" type="image/png" sizes="16x16" href="../../../CSS/img/favicon-16x16.png">
    <link rel="manifest" href="../../../CSS/img/site.webmanifest">
</head>

<body class="dashboard-page">
    <header class="dashboard-header">
        <div>
            <p class="dashboard-eyebrow">INTERCLASS</p>
            <h1>Painel do professor</h1>
            <p>Bem-vindo, <?= $escape($_SESSION['nome'] ?? '') ?>.</p>
        </div>
        <nav class="dashboard-nav" aria-label="Navegação do painel">
            <a href="../../../index.php">Ver site</a>
            <a href="../Usuario/sair.php">Sair</a>
        </nav>
    </header>

    <main class="dashboard-main">
        <?php if (is_array($flash)): ?>
            <p class="dashboard-flash <?= $escape($flash['tipo']) ?>" role="status">
                <?= $escape($flash['mensagem']) ?>
            </p>
        <?php endif; ?>


        <div class="dashboard-grid">
            <section class="dashboard-card" id="representantes">
                <h2>Cadastrar representante</h2>
                <form action="inicio.php#representantes" method="POST">
                    <input type="hidden" name="acao" value="cadastrar_representante">
                    <label for="rep_nome">Nome</label>
                    <input id="rep_nome" name="nome" type="text" maxlength="150" required>
                    <label for="rep_rm">RM</label>
                    <input id="rep_rm" name="rm" type="text" maxlength="30" required>
                    <label for="rep_senha">Senha</label>
                    <input id="rep_senha" name="senha" type="password" minlength="4" required>
                    <label for="rep_sala">Sala</label>
                    <select id="rep_sala" name="id_sala" required>
                        <option value="">Selecione uma sala</option>
                        <?php foreach ($salas as $sala): ?>
                            <option value="<?= (int) $sala['id'] ?>"><?= $escape($sala['nome']) ?></option>
                        <?php endforeach; ?>
                    </select>
                    <label for="rep_genero">Gênero</label>
                    <select id="rep_genero" name="genero" required>
                        <option value="masculino">Masculino</option>
                        <option value="feminino">Feminino</option>
                    </select>
                    <button type="submit">Cadastrar representante</button>
                </form>
            </section>

            <section class="dashboard-card" id="administradores">
                <h2>Cadastrar professor</h2>
                <form action="inicio.php#administradores" method="POST">
                    <input type="hidden" name="acao" value="cadastrar_administrador">
                    <label for="adm_nome">Nome de usuário</label>
                    <input id="adm_nome" name="nome" type="text" maxlength="255" required>
                    <label for="adm_senha">Senha</label>
                    <input id="adm_senha" name="senha" type="password" required>
                    <button type="submit">Cadastrar professor</button>
                </form>
            </section>

            <section class="dashboard-card" id="modalidades">
                <h2>Cadastrar modalidade</h2>
                <form action="inicio.php#modalidades" method="POST">
                    <input type="hidden" name="acao" value="cadastrar_modalidade">
                    <label for="modalidade_nome">Nome da modalidade</label>
                    <input id="modalidade_nome" name="nome" type="text" maxlength="100" required>
                    <label for="modalidade_quantidade">Máximo de participantes para cada time</label>
                    <input id="modalidade_quantidade" name="quantidade" type="number" min="1" required>
                    <label for="modalidade_genero">Gênero</label>
                    <select id="modalidade_genero" name="genero" required>
                        <option value="">Selecione</option>
                        <option value="Masculino">Masculino</option>
                        <option value="Feminino">Feminino</option>
                        <option value="Misto">Misto</option>
                    </select>
                    <button type="submit">Salvar modalidade</button>
                </form>
                <h3>Modalidades cadastradas</h3>
                <?php if ($modalidades === []): ?>
                    <p>Nenhuma modalidade cadastrada.</p>
                <?php else: ?>
                    <ul>
                        <?php foreach ($modalidades as $modalidade): ?>
                            <li>
                                <?= $escape($modalidade['nome']) ?>
                                (<?= $escape($modalidade['genero']) ?>) —
                                <?= (int) $modalidade['max_jogadores'] ?> participantes
                                <a href="../Modalidade/deletarModalidade.php?id_modalidade=<?= (int) $modalidade['id'] ?>" onclick="return confirm('Deseja realmente deletar esta modalidade?')">Deletar</a>
                            </li>
                        <?php endforeach; ?>
                    </ul>
                <?php endif; ?>
            </section>

            <section class="dashboard-card" id="salas">
                <h2>Cadastrar Sala</h2>
                <form action="inicio.php#salas" method="POST">
                    <input type="hidden" name="acao" value="cadastrar_sala">

                    <label for="sala_nome">Nome da sala</label>
                    <input id="sala_nome" name="nome" type="text" maxlength="100" required>

                    <button type="submit">Salvar Sala</button>
                </form>
                <h3>Salas cadastradas</h3>
                <?php if ($salas === []): ?>
                    <p>Nenhuma sala cadastrada.</p>
                <?php else: ?>
                    <ul>
                        <?php foreach ($salas as $sala): ?>
                            <li><?= $escape($sala['nome']) ?><a href="deletar.php?id_sala=<?= (int) $sala['id'] ?>" onclick="return confirm('Deseja realmente deletar esta sala?')">Deletar</a></li>
                        <?php endforeach; ?>
                    </ul>
                <?php endif; ?>
                <a class="dashboard-secondary-link" href="salas.php">Abrir consulta de salas</a>
            </section>

            <section class="dashboard-card dashboard-card-wide" id="jogos">
                <h2>Agendar confronto</h2>
                <?php if ($modalidades === []): ?>
                    <p>Cadastre uma modalidade antes de agendar jogos.</p>
                <?php elseif (count($salasJogo) < 2): ?>
                    <p>É necessário cadastrar pelo menos duas salas.</p>
                <?php else: ?>
                    <form class="dashboard-form-grid" action="inicio.php#jogos" method="POST">
                        <input type="hidden" name="acao" value="agendar_jogo">
                        <div>
                            <label for="jogo_modalidade">Modalidade</label>
                            <select id="jogo_modalidade" name="id_modalidade" required>
                                <option value="">Selecione</option>
                                <?php foreach ($modalidades as $modalidade): ?>
                                    <option value="<?= (int) $modalidade['id'] ?>">
                                        <?= $escape($modalidade['nome'] . ' - ' . $modalidade['genero']) ?>
                                    </option>
                                <?php endforeach; ?>
                            </select>
                        </div>
                        <div>
                            <label for="jogo_sala_a">Primeira sala</label>
                            <select id="jogo_sala_a" name="id_salaA" required>
                                <option value="">Selecione</option>
                                <?php foreach ($salasJogo as $sala): ?>
                                    <option value="<?= (int) $sala['id'] ?>"><?= $escape($sala['nome']) ?></option>
                                <?php endforeach; ?>
                            </select>
                        </div>
                        <div>
                            <label for="jogo_sala_b">Segunda sala</label>
                            <select id="jogo_sala_b" name="id_salaB" required>
                                <option value="">Selecione</option>
                                <?php foreach ($salasJogo as $sala): ?>
                                    <option value="<?= (int) $sala['id'] ?>"><?= $escape($sala['nome']) ?></option>
                                <?php endforeach; ?>
                            </select>
                        </div>
                        <div>
                            <label for="jogo_dia">Dia</label>
                            <input id="jogo_dia" name="dia" type="date" required>
                        </div>
                        <div>
                            <label for="jogo_horario">Horário</label>
                            <input id="jogo_horario" name="horario" type="time" required>
                        </div>
                        <div>
                            <label for="jogo_quadra">Quadra</label>
                            <input id="jogo_quadra" name="quadra" type="text" maxlength="100" required>
                        </div>
                        <button type="submit">Agendar confronto</button>
                    </form>
                <?php endif; ?>

                
<h2>Jogos e lançamento de placares</h2>

<div class="jogos-toolbar">
    <input
        type="search"
        id="buscarJogos"
        placeholder="Pesquisar por sala, modalidade, data ou quadra..."
        autocomplete="off"
        aria-label="Pesquisar jogos">

    <span id="contadorJogos"></span>
</div>

<?php if ($jogos === []): ?>
    <p>Nenhum jogo cadastrado.</p>
<?php else: ?>

    <div class="jogos-lista" id="listaJogos">

        <?php foreach ($jogos as $jogo): ?>

            <details class="dashboard-game jogo-accordion" data-jogo-item>

                <summary class="jogo-resumo">

                    <div class="jogo-confronto">
                        <strong>
                            <?= $escape($jogo['sala_a']) ?>
                            <span class="jogo-vs">X</span>
                            <?= $escape($jogo['sala_b']) ?>
                        </strong>

                        <span class="jogo-modalidade">
                            <?= $escape($jogo['modalidade']) ?>
                            (<?= $escape($jogo['genero']) ?>)
                        </span>

                        <span class="jogo-informacoes">
                            <?= $escape(date('d/m/Y', strtotime($jogo['dia']))) ?>
                        </span>
                    </div>

                    <div class="jogo-resumo-direita">
                        <span class="jogo-status <?= $jogo['status'] === 'finalizado' ? 'status-finalizado' : 'status-agendado' ?>">
                            <?= $jogo['status'] === 'finalizado' ? 'Finalizado' : 'Agendado' ?>
                        </span>

                        
                    </div>

                </summary>

                <div class="jogo-conteudo">

                    <p>
                        <strong>Modalidade:</strong>
                        <?= $escape($jogo['modalidade']) ?>
                        (<?= $escape($jogo['genero']) ?>)
                    </p>

                    <p>
                        <strong>Confronto:</strong>
                        <?= $escape($jogo['sala_a']) ?>
                        x
                        <?= $escape($jogo['sala_b']) ?>
                    </p>

                    <p>
                        <strong>Data:</strong>
                        <?= $escape(date('d/m/Y', strtotime($jogo['dia']))) ?>
                    </p>

                    <p>
                        <strong>Horário:</strong>
                        <?= $jogo['horario'] ? $escape(substr($jogo['horario'], 0, 5)) : 'Não definido' ?>
                    </p>

                    <p>
                        <strong>Quadra:</strong>
                        <?= $escape($jogo['quadra']) ?>
                    </p>

                    <?php if ($jogo['status'] === 'finalizado'): ?>
                        <div class="jogo-placar-final">
                            <strong>Placar final</strong>
                            <span>
                                <?= (int) $jogo['gols_pts_a'] ?>
                                x
                                <?= (int) $jogo['gols_pts_b'] ?>
                            </span>
                        </div>
                    <?php endif; ?>

                    <div class="dashboard-game-actions">

                        <?php if ($jogo['status'] !== 'finalizado'): ?>

                            <form class="dashboard-open-score" action="placar.php" method="GET">
                                <input type="hidden" name="id_jogo" value="<?= (int) $jogo['id'] ?>">
                                <button type="submit">Alterar placar</button>
                            </form>

                            <form
                                class="dashboard-delete-game"
                                action="inicio.php#jogos"
                                method="POST"
                                onsubmit="return confirm('Deseja realmente excluir este confronto e seu placar?')">

                                <input type="hidden" name="acao" value="excluir_jogo">
                                <input type="hidden" name="id_jogo" value="<?= (int) $jogo['id'] ?>">
                                <input type="hidden" name="csrf_token" value="<?= $escape($_SESSION['csrf_excluir_jogo']) ?>">

                                <button class="dashboard-danger-button" type="submit">
                                    Excluir confronto
                                </button>
                            </form>

                        <?php endif; ?>

                    </div>

                </div>

            </details>

        <?php endforeach; ?>

    </div>

    <p id="nenhumJogoEncontrado" hidden>
        Nenhum jogo encontrado para essa pesquisa.
    </p>
    <div id="paginacaoJogos" class="paginacao-jogos"></div>

<?php endif; ?>


        <section style="margin-top: 24px;" class="dashboard-card dashboard-danger-zone" id="reiniciar-ano">
            <h2><strong style="color:red">Reiniciar ano letivo</strong></h2>
            <p>
                Esta ação apaga todos os jogos, times, representantes e alunos.
                Os administradores, as salas e as modalidades serão mantidos.
                Os pontos e a quantidade de times das salas serão zerados.
            </p>
            <form action="inicio.php#reiniciar-ano" method="POST">
                <input type="hidden" name="acao" value="reiniciar_ano">
                <input type="hidden" name="csrf_token" value="<?= $escape($_SESSION['csrf_reiniciar_ano']) ?>">
                <label for="confirmacao_reset">
                    Para confirmar, digite <strong style="color:red">REINICIAR</strong>
                </label>
                <input
                    id="confirmacao_reset"
                    name="confirmacao"
                    type="text"
                    autocomplete="off"
                    required>
                <button style="background: #b91c1c; border-color: #b91c1c;" type="submit">
                    Reiniciar ano e apagar dados
                </button>
            </form>
        </section>

    </main>

<script>
const campoBuscaJogos = document.getElementById('buscarJogos');
const listaJogos = document.getElementById('listaJogos');
const contadorJogos = document.getElementById('contadorJogos');
const mensagemSemResultados = document.getElementById('nenhumJogoEncontrado');
const paginacaoJogos = document.getElementById('paginacaoJogos');

if (campoBuscaJogos && listaJogos && paginacaoJogos) {

    // Seleciona de forma estrita apenas os direct-children ou elementos com o atributo
    const jogos = Array.from(listaJogos.querySelectorAll(':scope > [data-jogo-item]'));

    const jogosPorPagina = 10; // Garantido exatamente 10 por página
    let paginaAtual = 1;
    let jogosFiltrados = [...jogos];

    function normalizarTexto(texto) {
        return texto
            .toLowerCase()
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '');
    }

    function pesquisarJogos() {
        const pesquisa = normalizarTexto(campoBuscaJogos.value.trim());

        jogosFiltrados = jogos.filter(jogo => {
            return normalizarTexto(jogo.textContent).includes(pesquisa);
        });

        paginaAtual = 1;
        atualizarListagem();
    }

    function atualizarListagem() {
        const totalJogos = jogosFiltrados.length;
        const totalPaginas = Math.ceil(totalJogos / jogosPorPagina) || 1;

        if (paginaAtual > totalPaginas) {
            paginaAtual = totalPaginas;
        }

        const inicio = (paginaAtual - 1) * jogosPorPagina;
        const fim = inicio + jogosPorPagina;

        // Esconde absolutamente todos os jogos primeiro
        jogos.forEach(jogo => {
            jogo.style.display = 'none';
        });

        // Mostra apenas os da página atual usando style.display para garantir que sobrepõe regras de CSS
        const jogosVisiveis = jogosFiltrados.slice(inicio, fim);
        jogosVisiveis.forEach(jogo => {
            jogo.style.display = 'block';
        });

        // Atualiza contador
        if (contadorJogos) {
            contadorJogos.textContent = totalJogos + (totalJogos === 1 ? ' jogo encontrado' : ' jogos encontrados');
        }

        // Mensagem quando não há resultados
        if (mensagemSemResultados) {
            mensagemSemResultados.hidden = totalJogos !== 0;
        }

        criarBotoesPaginacao(totalPaginas);
    }

    function criarBotoesPaginacao(totalPaginas) {
    paginacaoJogos.innerHTML = '';

    if (totalPaginas <= 1) {
        return;
    }

    // Botão Anterior (‹)
    const anterior = document.createElement('button');
    anterior.textContent = '‹';
    anterior.type = 'button';
    anterior.disabled = paginaAtual === 1;
    anterior.classList.add('pagina-botao');
    anterior.addEventListener('click', () => mudarPagina(paginaAtual - 1));
    paginacaoJogos.appendChild(anterior);

    // Função auxiliar para criar botões de número ou reticências
    const criarBotaoPagina = (numero) => {
        const botao = document.createElement('button');
        botao.textContent = numero;
        botao.type = 'button';
        botao.classList.add('pagina-botao');

        if (numero === paginaAtual) {
            botao.classList.add('pagina-ativa');
        }

        botao.addEventListener('click', () => mudarPagina(numero));
        paginacaoJogos.appendChild(botao);
    };

    const criarReticencias = () => {
        const span = document.createElement('span');
        span.textContent = '...';
        span.style.cssText = 'padding: 0 8px; color: #777; display: flex; align-items: center;';
        paginacaoJogos.appendChild(span);
    };

    // Lógica para exibir de forma resumida quando há muitas páginas
    const delta = 2; // Quantas páginas mostrar antes e depois da atual
    const left = paginaAtual - delta;
    const right = paginaAtual + delta;

    let range = [];
    let rangeWithDots = [];
    let l;

    for (let i = 1; i <= totalPaginas; i++) {
        if (i === 1 || i === totalPaginas || (i >= left && i <= right)) {
            range.push(i);
        }
    }

    for (let i of range) {
        if (l) {
            if (i - l === 2) {
                rangeWithDots.push(l + 1);
            } else if (i - l !== 1) {
                rangeWithDots.push('...');
            }
        }
        rangeWithDots.push(i);
        l = i;
    }

    // Cria os botões com base no array compactado
    rangeWithDots.forEach(item => {
        if (item === '...') {
            criarReticencias();
        } else {
            criarBotaoPagina(item);
        }
    });

    // Botão Próximo (›)
    const proximo = document.createElement('button');
    proximo.textContent = '›';
    proximo.type = 'button';
    proximo.disabled = paginaAtual === totalPaginas;
    proximo.classList.add('pagina-botao');
    proximo.addEventListener('click', () => mudarPagina(paginaAtual + 1));
    paginacaoJogos.appendChild(proximo);
}

    function mudarPagina(numero) {
        const totalPaginas = Math.ceil(jogosFiltrados.length / jogosPorPagina);

        if (numero < 1 || numero > totalPaginas) {
            return;
        }

        paginaAtual = numero;
        atualizarListagem();

        listaJogos.scrollIntoView({
            behavior: 'smooth',
            block: 'start'
        });
    }

    campoBuscaJogos.addEventListener('input', pesquisarJogos);

    // Executa a contagem e exibição inicial de forma forçada
    atualizarListagem();
}
</script>
</body>

</html>