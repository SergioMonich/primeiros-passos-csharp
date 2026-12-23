/*
 * Autor: Sergio Monich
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

class Program
{
    static void Main()
    {
        // Objetos
        Client client1 = new Client
        {
            
            Name = "Sergio Monich",
            Cpf = "",
            BirthDate = new DateOnly(2005, 7, 5),
            CityState = "Sao Paulo-SP",
            CreditLimit = 260.8M,
            IsActive = true

        };

        /*
        * OBSERVACAO SOBRE TIPO PRIMITIVO DE CPF
        * CPF deve ser declarado como STRING porque ele é uma sequência de caracteres identificadora, não um valor numérico para operações matemáticas. ⁠
        * - Zeros à esquerda: tipos numéricos como int descartam zeros iniciais; muitos CPFs começam com 0 e seriam corrompidos ao armazenar. ⁠
        * - Sem operações aritméticas: o CPF não se soma, multiplica ou divide — a validação (dígito verificador) é feita dígito a dígito.         ⁠
        * - Formatação: manter como string facilita exibir o CPF com máscara original (ex.: 123.456.789-00) sem conversões extras.
        */

        Client client2 = new Client
        {
            
            Name = "Micheli Monich",
            Cpf = "11abc233344",
            BirthDate = new DateOnly(1995, 12, 23), //Instanciando com tipo DateOnly (aaaa-mm-dd)
            CityState = "Piracicaba-SP",
            CreditLimit = 850.5M,
            IsActive = true

        };
        
        Client client3 = new Client
        {
            
            Name = "Lucas Monich",
            Cpf = "00011122233",
            BirthDate = new DateOnly(1954, 3, 12),
            CityState = "Joao Pessoa-PB",
            CreditLimit = 200M,
            IsActive = true

        };

        Client client4 = new Client
        {

          Name = "Milena Barbazelli",
          Cpf = "999887766",
          BirthDate = new DateOnly(1982, 9, 15),
          CityState = "Criciuma-SC",
          CreditLimit = 350M,
          IsActive = true

        };

        Console.WriteLine($"=== LISTA DE CLIENTES ===");
        Console.WriteLine(); // Para inserir uma linha vazia podemos usar também \n\n
        Console.WriteLine
        (
            $"CODIGO CLIENTE.......: {client1.Id}\n" +
            $"NOME.................: {client1.Name}\n" + 
            $"CPF..................: {client1.FormattedCpf}\n" +
            $"DATA DE NASCIMENTO...: {client1.FormattedBirthDate}\n" +
            $"CIDADE/ESTADO........: {client1.CityState}\n" +
            $"LIMITE DE CREDITO....: {client1.CreditLimit:C2}"
        );
        Console.WriteLine();
        Console.WriteLine
        (
            $"CODIGO CLIENTE.......: {client2.Id}\n" +
            $"NOME.................: {client2.Name}\n" + 
            $"CPF..................: {client2.FormattedCpf}\n" +
            $"DATA DE NASCIMENTO...: {client2.FormattedBirthDate} \n" + 
            $"CIDADE/ESTADO........: {client2.CityState}\n" +
            $"LIMITE DE CREDITO....: {client2.CreditLimit:C2}"
        );
        Console.WriteLine();
        Console.WriteLine
        (
            $"CODIGO CLIENTE.......: {client3.Id}\n" +
            $"NOME.................: {client3.Name}\n" +
            $"CPF..................: {client3.FormattedCpf}\n" +
            $"DATA DE NASCIMENTO...: {client3.FormattedBirthDate}\n" +
            $"CIDADE/ESTADO........: {client3.CityState}\n" +
            $"LIMITE DE CREDITO....: {client3.CreditLimit:C2}"
        );
        Console.WriteLine();
        Console.WriteLine
        (

            $"CODIGO CLIENTE.......: {client4.Id}\n" +
            $"NOME.................: {client4.Name}\n" +
            $"CPF..................: {client4.FormattedCpf}\n" +
            $"DATA DE NASCIMENTO...: {client4.FormattedBirthDate}\n" +
            $"CIDADE/ESTADO........: {client4.CityState}\n" +
            $"LIMITE DE CREDITO....: {client4.CreditLimit:C2}"

        );

    }
}
