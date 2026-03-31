/* APLICAÇÃO DE HEURÍSTICAS DE NIELSEN:
#1 Visibilidade do Status: Implementada com as mensagens de [Passo X de 3] em cada etapa.
#3 Controle e Liberdade: Implementada com o comando 'voltar' para corrigir etapas anteriores e 'sair'.
#9 Ajuda e Erros: Implementada com mensagens específicas que explicam o erro e mostram o intervalo correto (1 a 10).
*/

using System;

int etapa = 1;
string produtoId = "";
int quantidade = 0;

Console.WriteLine("--- Bem-vindo à Cantina Universitária ---");

while (etapa <= 3)
{
    if (etapa == 1) 
    {
        Console.WriteLine("\n[Passo 1 de 3] Seleção de Item");
        Console.Write("Digite o código do produto (1 a 10) ou 'sair': ");
        string entrada = Console.ReadLine().ToLower();

        if (entrada == "sair") break;

        if (int.TryParse(entrada, out int cod) && cod >= 1 && cod <= 10)
        {
            produtoId = entrada;
            etapa = 2; 
        }
        else
        {
            Console.WriteLine(">> Erro: Código {0} não encontrado. Nossos códigos vão de 1 a 10. Tente novamente.", entrada);
        }
    }
    else if (etapa == 2)
    {
        Console.WriteLine("\n[Passo 2 de 3] Quantidade");
        Console.Write("Quantas unidades? (ou digite 'voltar'): ");
        string entrada = Console.ReadLine().ToLower();

        if (entrada == "voltar") 
        {
            etapa = 1;
            continue;
        }

        if (int.TryParse(entrada, out int qtd) && qtd > 0)
        {
            quantidade = qtd;
            etapa = 3;
        }
        else
        {
            Console.WriteLine(">> Erro: Digite um número válido maior que zero.");
        }
    }
    else if (etapa == 3)
    {
        Console.WriteLine("\n[Passo 3 de 3] Confirmação");
        Console.WriteLine($"Resumo: {quantidade}x Produto {produtoId}");
        Console.Write("Confirmar pedido? (s/n) ou 'voltar': ");
        string confirma = Console.ReadLine().ToLower();

        if (confirma == "voltar")
        {
            etapa = 2;
        }
        else if (confirma == "s")
        {
            Console.WriteLine("\nPedido finalizado com sucesso! Bom apetite.");
            etapa = 4;
        }
        else
        {
            Console.WriteLine("Operação cancelada.");
            break;
        }
    }
}