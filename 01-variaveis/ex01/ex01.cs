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

using System;

namespace Estudy;

class Program
{
    
    static void Main()
    {
        // Objetos
        Product product1 = new Product // O C# possui um recurso chamado Object Initializer (inicializador de objetos). Isso reduz a repetição do nome da variável e melhora a organização.
        {
            
            Code = 1,
            Name = "Suporte de Monitor",
            Price = 99.90M, // A letra M identifica um literal do tipo decimal
            Stock = 8,
            IsActive = true  

        };
            
        Product produtc2 = new Product(); // Evitar usar essa construcao para instanciar um objeto, apesar de funcionar perfeitamente
            produtc2.Code = 2;
            produtc2.Name = "Monitor 21 pol";
            produtc2.Price = 479.90M;
            produtc2.Stock = 23;
            produtc2.IsActive = true;

        Product produtc3 = new Product
        {
            
            Code = 3,
            Name = "Kit Mouse + Teclado sem fio",
            Price = 99.90M,
            Stock = 27,
            IsActive = false  

        };

        // Declaracao de variaveis acumuladoras. Essa variavel armazena um valor e recebe sucessivas adições durante a execução do programa.
        int totalStock = 0;
        decimal totalStockValue = 0.00m;

        // Saidas
        Console.WriteLine("=== LISTA DE PRODUTOS ATIVOS ===");
        Console.WriteLine();

        if (product1.IsActive) // Nao é preciso explicitar a condicao como verdadeira
        {
            // Declaracao de variavies locais
            decimal stockValue = product1.Price * product1.Stock;

            // Somatoria das variaveis acumuladoras
            totalStock += product1.Stock;
            totalStockValue += stockValue;
            
            Console.WriteLine // O símbolo $ permite inserir variáveis e expressões diretamente dentro de uma string. Quando existem muitas informações, a interpolação facilita bastante a leitura.
            (
                $"Nome: {product1.Name} | " +
                $"Código: {product1.Code} | " +
                $"Preço: R$ {product1.Price:C2} | " +
                $"Estoque: {product1.Stock} | " + 
                $"Valor em estoque: R$ {stockValue}"
            );

        }
        
        if (produtc2.IsActive == true) 
        {
            decimal stockValue = produtc2.Price * produtc2.Stock;
            totalStock += produtc2.Stock;
            totalStockValue += stockValue;

            Console.WriteLine
            (
                $"Nome: {produtc2.Name} | " +
                $"Código: {produtc2.Code} | " +
                $"Preço: {produtc2.Price:C2} | " +
                $"Estoque: {produtc2.Stock} | " +
                $"Valor em estoque: R$ {stockValue}"
            );
        }
        
        if (produtc3.IsActive)
        {
            decimal stockValue = produtc3.Price * produtc3.Stock;
            totalStock += produtc3.Stock;
            totalStockValue += stockValue;

            Console.WriteLine
            (
                $"Nome: {produtc3.Name} | " +
                $"Código: {produtc3.Code} | " +
                $"Preço: {produtc3.Price:C2} | " +
                $"Estoque: {produtc3.Stock} | " +
                $"Valor em estoque: R$ {stockValue}"
            );
        }

        Console.WriteLine
        (
            $"Valor total do estoque: R${totalStockValue} "
        );
        Console.WriteLine
        (
            $"Quantidade total do estoque: {totalStock}"
        );

    }

}
