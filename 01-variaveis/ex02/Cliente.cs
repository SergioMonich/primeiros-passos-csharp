
/*
 * Autor: Sergio Monich
 * Data: 19/12/2026
 * Linguagem: C#
 * Objetivo: Declarar variáveis para armazenar informações de um produto e apresentar os dados no console
 * Conceitos aplicados:
 * - Declaração de variáveis
 * - Tipos de dados
 * - Interpolação de strings
 * - Saída de dados no console
 * - Classes e objetos
 * Em C#, a convenção é utilizar PascalCase para propriedades públicas.
 * Elemento       | Convenção  | Exemplo
 * Classe	      | PascalCase | Product
 * Propriedade    | PascalCase | ProductName
 * Método	      | PascalCase | CalculatePrice()
 * Variável local |	camelCase  | productName
 * Parâmetro	  | camelCase  | productPrice
 * Campo privado  |	_camelCase | _productPrice
 * Constante	  | PascalCase | MaximumDiscount
*/

using System.Dynamic;

namespace ex02;

class Client
{
    private static int _nextId = 1; // Variavel acumuladora que será usada no construtor

    public int IdClient {get;} //Como queremos que o identificador seja gerado automaticamente, removemos o set. Assim, o identificador poderá ser consultado, mas não poderá ser alterado externamente
    public string Name {get; set;} = "";
    public string CPF {get; set;} = "";
    public string Birth {get; set;} = "";
    public string CityEstate {get; set;} = "";
    public decimal CreditLimit {get; set;}
    public bool IsActive;
    
    // O construtor é executado automaticamente sempre que instanciamos um objeto utilizando new Client(). O operador ++ realiza o incremento de uma unidade
    public Client()
    {
        
        IdClient = _nextId++;

    }

}
