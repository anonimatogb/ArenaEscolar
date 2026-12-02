
<?php
session_start();

if (!isset($_SESSION['id_usuario']) || ($_SESSION['tipo'] ?? '') !== 'ADM') {
    header('Location: Login.php');
    exit();
}

require_once dirname(__DIR__, 3) . '/DB/database.php';
require_once dirname(__DIR__, 2) . '/Controller/ModalidadeC.php';
    
$modalidadeController = new ModalidadeController();

$idEnviado = $_GET['id_modalidade'] ?? null;
$id = filter_var($idEnviado, FILTER_VALIDATE_INT);

if ($id === false || $id === null || $id < 1) {
    header('Location: ../Administrador/inicio.php?erro=ID da modalidade inválido');
    exit();
}

try {
    $deletado = $modalidadeController->deletar($id);

    if ($deletado) {
        header('Location: ../Administrador/inicio.php?mensagem=Modalidade deletada com sucesso');
        exit();
    }

    header('Location: ../Administrador/inicio.php?erro=Erro ao deletar a modalidade');
    exit();

} catch (Throwable $e) {
    error_log('Erro ao excluir modalidade: ' . $e->getMessage());

    header('Location: ../Administrador/inicio.php?erro=Erro interno ao deletar modalidade');
    exit();
}
