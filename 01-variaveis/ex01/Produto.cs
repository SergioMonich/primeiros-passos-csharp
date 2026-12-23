/*
 * Autor: Sergio Monich
 * Data: 19/12/2026
 * Linguagem: C#
 * Exercício 01 — Cadastro de produto
 * Declare variáveis para armazenar:
 * - Código do produto
 * - Nome do produto
 * - Preço de venda
 * - Quantidade em estoque
 * - Situação do produto (ativo ou inativo)
 * Atribua valores diretamente às variáveis e apresente as informações no console
 * Objetivo: Declarar variáveis para armazenar informações de um produto e apresentar os dados no console
 * Conceitos aplicados:
 * - Declaração de variáveis
 * - Tipos de dados
 * - Interpolação de strings
 * - Saída de dados no console
 * - Classes e objetos
 * ====================================================================
 * Em C#, a convenção é utilizar PascalCase para propriedades públicas.
 * Elemento       | Convenção  | Exemplo
 * Classe	      | PascalCase | Product
 * Propriedade    | PascalCase | ProductName
 * Método	      | PascalCase | CalculatePrice()
 * Variável local |	camelCase  | productName
 * Parâmetro	  | camelCase  | productPrice
 * Campo privado  |	_camelCase | _productPrice
 * Constante	  | PascalCase | MaximumDiscount
 * ====================================================================
*/

namespace Estudy;

class Product
{ 

    private static int _nextId = 1;

    public int Id {get; set;} // Em C#, a convenção é utilizar PascalCase para propriedades públicas.
    public string Name {get; set;} = "";
    public decimal Price {get; set;}
    public int Stock {get; set;}
    public bool IsActive {get; set;}

    public Product()
    {
        
        Id = _nextId++;

    }

}