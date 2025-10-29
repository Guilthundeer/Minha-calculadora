using System;

class Program
{
    static void Main()
    {
        // Mensagem de boas-vindas
        Console.WriteLine("=== MINHA CALCULADORA ===");
        Console.WriteLine();
        
        // Pedir o primeiro número
        Console.Write("Digite o primeiro número: ");
        double numero1 = Convert.ToDouble(Console.ReadLine());
        
        // Pedir o segundo número
        Console.Write("Digite o segundo número: ");
        double numero2 = Convert.ToDouble(Console.ReadLine());
        
        // Mostrar as opções
        Console.WriteLine();
        Console.WriteLine("O que você quer fazer?");
        Console.WriteLine("1 - Somar (+)");
        Console.WriteLine("2 - Subtrair (-)");
        Console.WriteLine("3 - Multiplicar (×)");
        Console.WriteLine("4 - Dividir (÷)");
        Console.Write("Escolha (1, 2, 3 ou 4): ");
        
        int opcao = Convert.ToInt32(Console.ReadLine());
        
        double resultado = 0;
        
        // Fazer o cálculo baseado na escolha
        if (opcao == 1)
        {
            resultado = numero1 + numero2;
            Console.WriteLine($"\n{numero1} + {numero2} = {resultado}");
        }
        else if (opcao == 2)
        {
            resultado = numero1 - numero2;
            Console.WriteLine($"\n{numero1} - {numero2} = {resultado}");
        }
        else if (opcao == 3)
        {
            resultado = numero1 * numero2;
            Console.WriteLine($"\n{numero1} × {numero2} = {resultado}");
        }
        else if (opcao == 4)
        {
            if (numero2 != 0)
            {
                resultado = numero1 / numero2;
                Console.WriteLine($"\n{numero1} ÷ {numero2} = {resultado}");
            }
            else
            {
                Console.WriteLine("\nOpa! Não pode dividir por zero!");
            }
        }
        else
        {
            Console.WriteLine("\nEscolha inválida!");
        }
        
        Console.WriteLine("\nAperte qualquer tecla para sair...");
        Console.ReadKey();
    }
}