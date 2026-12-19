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

namespace Estudy;

class Product
{ 
    public int Code {get; set;} // Em C#, a convenção é utilizar PascalCase para propriedades públicas.
    public string Name {get; set;} = "";
    public decimal Price {get; set;}
    public int Stock {get; set;}
    public bool IsActive {get; set;}

}