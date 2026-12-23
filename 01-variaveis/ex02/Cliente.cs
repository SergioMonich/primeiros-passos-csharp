/* * Autor: Sergio Monich
 * Data: 20/12/2026
 * Linguagem: C#
 * Exercício 02 — Cadastro de cliente
 * Crie variáveis para armazenar:
 * - Nome completo
 * - CPF
 * - Idade
 * - Cidade
 * - Estado
 * - Limite de crédito
 * - Situação cadastral
 * Apresente os dados utilizando interpolação de strings ($)
 * Desafio: reflita sobre por que o CPF deve ser armazenado como string
 * Objetivo: simular o cadastro e a apresentação de clientes em um sistema de gestão empresarial
 * Conceitos aplicados:
 * - Tipos de dados
 * - Interpolação de strings
 * - Classes e objetos
 * - Instanciação de objetos
 * - Construtores
 * - Encapsulamento
 * - Modificadores de acesso
 * - Membros estáticos
 * - Propriedades calculadas
 * - Identificador autoincrementável
 * - Estruturas condicionais
 * - Operadores lógicos
 * - Validação estrutural de CPF
 * - Formatação de CPF e datas
 * - Early Return
*/

namespace ex02;

class Client
{
    private static int _nextId = 1; // Variavel acumuladora que será usada no construtor

    public int Id {get;} //Como queremos que o identificador seja gerado automaticamente, removemos o set. Assim, o identificador poderá ser consultado, mas não poderá ser alterado externamente
    public string Name {get; set;} = "";
    public string Cpf {get; set;} = "";
    // Tratamento de erros (estrutural, nao verificador) ao informar o CPF, com mascara para apresentar o CPF formatado.
    public string FormattedCpf
    {
        
        get
        {

            if (string.IsNullOrWhiteSpace(Cpf))
            {
                
                return "CPF nao informado!";

            }

            if (Cpf.Length != 11 || !Cpf.All(char.IsAsciiDigit))
            {
                
                return "CPF inválido!";

            }

            return Cpf.Insert(3, ".")
            .Insert(7, ".")
            .Insert(11, "-");

        }
        
    }
        
    public DateOnly BirthDate {get; set;}
    // Mascara para apresentar data no formato BR
    public string FormattedBirthDate =>
        BirthDate.ToString("dd/MM/yyyy");
    public string CityState {get; set;} = "";
    public decimal CreditLimit {get; set;}
    public bool IsActive;
    
    // O construtor é executado automaticamente sempre que instanciamos um objeto utilizando new Client(). O operador ++ realiza o incremento de uma unidade
    public Client()
    {
        
        Id = _nextId++;

    }

}
