/*
 * Autor: Sergio Monich
 * Data: 24/12/2026
 * Linguagem: C#
 * Exercício 05 — Cadastro interativo
 * Objetivo: Solicite ao usuário:
 * - Nome.
 * - Idade.
 * - Profissão.
 * - Cidade.
 * Apresente uma mensagem personalizada.
 * Conceitos aplicados:
 * - Declaração e inicialização de variáveis
 * - Tipos de dados
 * - Tipos anuláveis (Nullable)
 * - Entrada e saída de dados
 * - Conversão de tipos
 * - Validação de dados
 * - Estruturas condicionais
 * - Operadores lógicos e relacionais
 * - Interpolação de strings
 * - Controle do fluxo de execução
*/

namespace ex05;

class Program
{
    static void Main()
    {

        Console.WriteLine("=== CADASTRO DE USUARIO ===");
        Console.Write("Nome.......: ");
        string? name = Console.ReadLine(); // O ? indica que a variável aceita valores nulos. Como o Console.ReadLine() pode retornar null, essa declaração é adequada.
        if (string.IsNullOrWhiteSpace(name))
        {

            Console.WriteLine("O nome é obrigatório!");
            return;

        }

        /*
         *O método IsNullOrWhiteSpace() identifica três situações:
         * - null — valor nulo
         * - "" — texto vazio
         * - "    " — texto contendo apenas espaços em branco
        */


        Console.Write("Idade......: ");
        // Validacao para garantir apenas numeros validos na idade. Caso tenha problemas o sistema fecha.
        if (!int.TryParse(Console.ReadLine(), out int age) || age < 0 || age > 120)
        {

            Console.WriteLine("Idade Invalida!");
            return;

        }

        Console.Write("Profissao..: ");
        string? occupation = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(occupation))
        {
            
            Console.WriteLine("A profissao é obrigatório!");
            return;

        }

            Console.Write("Cidade.....: ");
        string? city = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(city))
        {
            
            Console.WriteLine("A cidade é obrigatória!");
            return;

        }

        Console.WriteLine();
        Console.WriteLine($"Ola {name}!");
        Console.WriteLine($"Voce tem {age} anos, trabalha como {occupation} e reside em {city}.");

    }

}
