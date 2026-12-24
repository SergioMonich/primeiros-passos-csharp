/*
 * Autor: Sergio Monich
 * Data: 22/12/2026
 * Linguagem: C#
 * Exercício 04 — Troca de valores
 * Declare duas variáveis; troque os valores entre elas utilizando uma variável auxiliar
 * Objetivo: realizar a troca de valores entre duas variáveis utilizando uma variável auxiliar, preservando os valores originais durante o processo.
 * Requisitos:
 * - Declarar duas variáveis com valores diferentes
 * - Exibir os valores antes da troca
 * - Realizar a troca utilizando uma variável auxiliar
 * - Exibir os valores após a troca
 * Conceitos aplicados:
 * - Declaração e inicialização de variáveis
 * - Tipos de dados
 * - Operador de atribuição
 * - Variável auxiliar
 * - Manipulação de valores em memória
 * - Interpolação de strings
 * - Saída de dados no console
 * - Fluxo sequencial de execução
*/

namespace ex04;

class Program
{
    static void Main()
    {
        
        // Declaracao de variaveis
        int firstValue = 10;
        int secondValue = 20;

        // Saidas
        Console.WriteLine
        (

            $"Variavel A: {firstValue}\n" +
            $"Variavel B: {secondValue}\n"

        );

        // Logica para troca de valores
        int tempValue = firstValue;
        firstValue = secondValue;
        secondValue = tempValue;

        /* Outra possibilidade oferecida pelo C#:
        * -
        * (firstValue, secondValue) = (secondValue, firstValue);
        * -
        * Esse recurso é chamado de atribuição por desconstrução de tupla (Tuple Deconstruction Assignment). O C# avalia os valores do lado direito antes de realizar as atribuições às variáveis do lado esquerdo, permitindo a troca sem declarar explicitamente uma variável auxiliar.
        */ 

        // Saidas
        Console.WriteLine
        (

            $"TROCA DE VALORES\n" +
            $"Variavel A: {firstValue}\n" +
            $"Variavel B: {secondValue}"

        );

    }
}
