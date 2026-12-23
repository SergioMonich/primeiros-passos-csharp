/*
 * Autor: Sergio Monich
 * Data: 20/12/2026
 * Linguagem: C#
 * Exercício 03 — Cadastro de funcionário
 * Armazene os seguintes dados:
 * - Matrícula
 * - Nome
 * - Cargo
 * - Salário
 * - Carga horária semanal
 * - Funcionário ativo
 * Apresente uma ficha cadastral organizada no terminal
 * Objetivo: simular o cadastro e a apresentação de funcionários em um sistema de gestão empresarial
 * Conceitos aplicados:
 * - Tipos de dados
 * - Interpolação de strings
 * - Classes e objetos
 * - Instanciação de objetos
 * - Inicializadores de objetos
 * - Construtores
 * - Encapsulamento
 * - Modificadores de acesso
 * - Membros estáticos
 * - Propriedades calculadas
 * - Propriedades somente leitura
 * - Identificador autoincrementável
 * - Operador ternário
 * - Formatação monetária
 * - Métodos com parâmetros
 * - Reutilização de código (DRY)
*/

using System.Globalization; //Para garantir a formatação brasileira
namespace ex03;

class Program
{
    static void Main()
    {
        CultureInfo.CurrentCulture = new CultureInfo("pt-BR"); //Para garantir a formatação brasileira
        
        // Objetos
        Worker worker1 = new Worker ("Ana Beatriz Oliverira", "Gerente de Loja", 4800M, 44);
        Worker worker2 = new Worker ("Carlos Eduardo Lima", "Vendedor", 2100M, 44);
        Worker worker3 = new Worker ("Camila Duarte Nogueira", "Caixa", 1950M, 40);
        Worker worker4 = new Worker ("Lucas Gabriel Pereira", "Estoquista", 1980M , 44, false);
        Worker worker5 = new Worker ("Patricia Almeida Santos", "Auxiliar de Limpeza", 1600M, 36);

        // Saídas
        Console.WriteLine("=== LISTA DE FUNCIONÁRIOS ===\n");
        DisplayWorker(worker1);
        DisplayWorker(worker2);
        DisplayWorker(worker3);
        DisplayWorker(worker4);
        DisplayWorker(worker5);

        Console.WriteLine("=== RESUMO GERENCIAL ===\n");
        Console.WriteLine
        (

            $"QUANTIDADE TOTAL DE FUNCIONÁRIOS......: {Worker.TotalWorker}\n" +
            $"QUANTIDADE DE FUNCIONÁRIOS ATIVOS.....: {Worker.ActiveWorker}\n" +
            $"QUANTIDADE DE FUNCIONARIOS INATIVOS...: {Worker.NotActiveWorker}\n" +
            $"FOLHA SALARIAL........................: {Worker.Payroll:C2}\n" +
            $"MÉDIA SALARIAL........................: {Worker.AverageSalary:C2}\n" + 
            $"TOTAL DE CARGA HORÁRIA................: {Worker.TotalWorkLoad}\n" +
            $"MAIOR SALÁRIO.........................: {Worker.BiggestSalary:C2}"

        );



    }

    // Aplicando o conceito de DRY - Don't Repeat Yourself. Se precisar modificar a apresentação dos funcionários, terá apenas um lugar para alterar
    static void DisplayWorker (Worker worker)
    {
        
        Console.WriteLine
        (

            $"CODIGO FUNCIONARIO....: {worker.Id}\n" +
            $"STATUS FUNCIONARIO....: {worker.FormattedIsActive}\n" +
            $"NOME FUNCIONARIO......: {worker.Name}\n" +
            $"CARGO FUNCIONARIO.....: {worker.Position}\n" +
            $"SALARIO FUNCIONARIO...: {worker.Salary:C2}\n" + // O especificador C2 já inclui o símbolo monetário conforme a configuração regional do sistema
            $"CARGA HORARIA.........: {worker.Workload} horas/semana\n\n"

        );

    }

}
