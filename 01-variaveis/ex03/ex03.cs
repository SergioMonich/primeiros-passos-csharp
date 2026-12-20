/*
 * Autor: Sergio Monich
 * Data: 20/12/2026
 * Linguagem: C#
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
        Worker worker1 = new Worker
        {
            
            Name = "Ana Beatriz Oliveira",
            Position = "Gerente de loja",
            Salary = 4800M,
            Workload = 44

        };

        Worker worker2 = new Worker
        {
            
            Name = "Carlos Eduardo Lima",
            Position = "Vendedor",
            Salary = 2100M,
            Workload = 44

        };

        Worker worker3 = new Worker
        {
            
            Name = "Camila Duarte Nogueira",
            Position = "Caixa",
            Salary = 1950M,
            Workload = 40

        }; 

        Worker worker4 = new Worker
        {
            
            Name = "Lucas Gabriel Pereira",
            Position = "Estoquista",
            Salary = 1850M,
            Workload = 44,
            IsActive = false

        };

        Worker worker5 = new Worker
        {
            
            Name = "Patricia Almeida Santos",
            Position = "Auxiliar de limpeza",
            Salary = 1600M,
            Workload = 36

        };

        // Saídas
        Console.WriteLine("=== LISTA DE FUNCIONÁRIOS ===\n\n");
        DisplayWorker(worker1);
        DisplayWorker(worker2);
        DisplayWorker(worker3);
        DisplayWorker(worker4);
        DisplayWorker(worker5);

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
