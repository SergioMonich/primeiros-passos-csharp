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

using System.Dynamic;
using System.Security.Cryptography.X509Certificates;

namespace ex03;

class Worker
{

    private static int _nextId = 1; // Variavel acumuladora que será usada no construtor
    public static int TotalWorker {get; private set;} = 0; // O static determina que um membro pertence à classe e é compartilhado entre todas as suas instâncias. I private set permite alterar o valor somente dentro da classe
    public static int ActiveWorker {get; private set;} = 0;
    public static int NotActiveWorker {get; private set;} = 0;
    public static decimal Payroll {get; private set;} = 0;
    //public static decimal AverageSalary {get; private set;} = 0;
    public static decimal AverageSalary => ActiveWorker > 0 ? Payroll / ActiveWorker : 0; //Operador ternario aplicado na propriedade de media salarial
    public static decimal TotalWorkLoad {get; private set;} = 0;
    public static decimal BiggestSalary {get; private set;} 
    
    public int Id {get;}
    public string Name {get; set;}= "";
    public string Position {get; set;} = "";
    public decimal Salary {get; set;}
    public decimal Workload {get; set;}
    public bool IsActive {get; set;} = true;

    // Propriedade calculada por operador ternário para exibir o status do funcionario
    public string FormattedIsActive
    {
        
        get
        {
            
            return IsActive ? "Ativo" : "Inativo";

        }

    }

    /*
    * O C# permite simplificar essa propriedade utilizando uma sintaxe chamada Expression-bodied Member
    * -
    * public string FormattedIsActive => IsActive ? "Ativo" : "Inativo";
    * -
    */

    // O construtor é executado automaticamente sempre que instanciamos um objeto utilizando new Worker(). O operador ++ realiza o incremento de uma unidade
    public Worker(string name, string position, decimal salary, decimal workload, bool isActive = true)
    {
        // Inicializacao das propriedades dos objetos
        Id = _nextId++;
        Name = name;
        Position = position;
        Salary = salary;
        Workload = workload;
        IsActive = isActive;
        
        // Contador de funcionários
        TotalWorker ++;

        if (IsActive)
        {
            
            ActiveWorker++;
            Payroll += Salary;
            //AverageSalary = Payroll / ActiveWorker;
            TotalWorkLoad += Workload;
            if (Salary >= BiggestSalary)
            {
                
                BiggestSalary = Salary;

            }

        } else
        {
            
            NotActiveWorker++;

        }

    }

}
