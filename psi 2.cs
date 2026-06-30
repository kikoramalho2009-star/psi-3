using System;

class Program
{
    static void Main()
    {
        // Cria um objeto Random para gerar números aleatórios.
        Random random = new Random();

        // Cria um array com espaço para 5 números.
        int[] numeros = new int[5];

        // O primeiro número será considerado o maior inicialmente.
        int maior;

        Console.WriteLine("Números gerados:");

        // O ciclo for preenche o array com 5 números aleatórios.
        for (int i = 0; i < numeros.Length; i++)
        {
            // Gera um número aleatório entre 1 e 100.
            numeros[i] = random.Next(1, 101);

            // Mostra o número gerado.
            Console.WriteLine(numeros[i]);
        }

        // Assume que o primeiro número é o maior.
        maior = numeros[0];

        // Percorre o array para verificar se existe um número maior.
        for (int i = 1; i < numeros.Length; i++)
        {
            // Se encontrar um número maior, guarda-o na variável maior.
            if (numeros[i] > maior)
            {
                maior = numeros[i];
            }
        }

        // Mostra o maior número encontrado.
        Console.WriteLine("O maior número é: " + maior);

        // Espera que o utilizador carregue numa tecla.
        Console.ReadKey();
    }
}