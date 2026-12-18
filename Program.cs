<<<<<<< HEAD
﻿const int LimiteEmprestimos = 2;
const int PrazoDias = 7;

// 0: disponivel | 1: reservado | 2: emprestado | 3: em manutencao
int statusEquipamento = 0;

bool usuarioAtivo = true;
bool possuiAtraso = true;
int emprestimosAtivosOuPendentes = 1; // pendentes + ativos
int diaRetirada = 18;

string nomeEstado = statusEquipamento switch
{
=======
const int LimiteEmprestimos = 2;
const int PrazoDias = 7;


int statusEquipamento = 0;

bool usuarioAtivo = true;
bool possuiAtraso = false;
int emprestimosAtivosOuPendentes = 1;
int diaRetirada = 18;


string nomeEstado = statusEquipamento switch
{
    // 0: disponivel | 1: reservado | 2: emprestado | 3: em manutencao
>>>>>>> ae45876e2792d249622780e34e3863b80781562f
    0 => "disponivel",
    1 => "reservado",
    2 => "emprestado",
    3 => "em manutencao",
    _ => "desconhecido"
};

Console.WriteLine($"Estado atual do equipamento: {nomeEstado}");

// 1. Validacao de solicitacao (RF04 / RF05)
if (!usuarioAtivo)
{
    Console.WriteLine("Solicitacao bloqueada: usuario inativo.");
}
else if (possuiAtraso)
{
    Console.WriteLine("Solicitacao bloqueada: usuario possui emprestimo em atraso.");
}
else if (emprestimosAtivosOuPendentes >= LimiteEmprestimos)
{
    Console.WriteLine("Solicitacao bloqueada: limite de 2 emprestimos (pendentes + ativos) atingido.");
}
else if (statusEquipamento != 0)
{
    Console.WriteLine($"Solicitacao bloqueada: equipamento nao esta disponivel ({nomeEstado}).");
}
else
{
    int diaPrevistoDevolucao = diaRetirada + PrazoDias;
    Console.WriteLine($"Solicitacao permitida. Previsao de devolucao: dia {diaPrevistoDevolucao}.");
}

// 2. Checagem simples de devolucao (RF07)
bool podeRegistrarDevolucao = statusEquipamento == 2;
Console.WriteLine(podeRegistrarDevolucao
    ? "Devolucao valida: emprestimo ativo pode ser encerrado."
<<<<<<< HEAD
    : "Devolucao invalida: so se aplica a equipamento emprestado.");
=======
    : "Devolucao invalida: so se aplica a equipamento emprestado.");
>>>>>>> ae45876e2792d249622780e34e3863b80781562f
