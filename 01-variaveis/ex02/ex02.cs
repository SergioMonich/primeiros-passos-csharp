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

using System.Runtime.CompilerServices;

namespace ex02;

class Program
{
    static void Main()
    {
        // Objetos
        Client client1 = new Client
        {
            
            Name = "Sergio Monich",
            CPF = "03101459966",
            Birth = "13-05-1981",
            CityEstate = "Maringa-PR",
            CreditLimit = 200.00M,
            IsActive = true

        };

        Client client2 = new Client
        {
            
            Name = "Micheli Monich",
            CPF = "04110940923",
            Birth = "14-01-1980",
            CityEstate = "Ilha Solteira-SP",
            CreditLimit = 200.00M,
            IsActive = true

        };
        
        Client client3 = new Client
        {
            
            Name = "Lucas Monich",
            CPF = "00011122233",
            Birth = "09-01-2008",
            CityEstate = "Maringa-PR",
            CreditLimit = 200.00M,
            IsActive = true

        };

    }
}
