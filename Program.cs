namespace CP1_CSharp;

internal class Program
{
    static void Main(string[] args)
    {
        int Opcao = 0;

        while (Opcao != 5)
        {
            Console.WriteLine("Calculadora (Adição / Subtração / Multiplicação / Divisão)");
            Console.WriteLine("Escolha uma opção:");
            Console.WriteLine("1 - Adição");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Multiplicação");
            Console.WriteLine("4 - Divisão");
            Console.WriteLine("5 - Sair");

            Opcao = Convert.ToInt32(Console.ReadLine());

            if (Opcao >= 1 && Opcao <= 4)
            {
                Console.Write("Digite o primeiro número: ");
                double Numero1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Digite o segundo número: ");
                double Numero2 = Convert.ToDouble(Console.ReadLine());

                double Resultado = 0;

                switch (Opcao)
                {
                    case 1:
                        Resultado = Numero1 + Numero2;
                        Console.WriteLine("Resultado: " + Resultado);
                        break;

                    case 2:
                        Resultado = Numero1 - Numero2;
                        Console.WriteLine("Resultado: " + Resultado);
                        break;

                    case 3:
                        Resultado = Numero1 * Numero2;
                        Console.WriteLine("Resultado: " + Resultado);
                        break;

                    case 4:
                        if (Numero2 == 0)
                        {
                            Console.WriteLine("Erro: divisão por zero não é permitida.");
                        }
                        else
                        {
                            Resultado = Numero1 / Numero2;
                            Console.WriteLine("Resultado: " + Resultado);
                        }
                        break;
                }
            }
            else if (Opcao == 5)
            {
                Console.WriteLine("Encerrando a calculadora...");
            }
            else
            {
                Console.WriteLine("Opção inválida.");
            }

            Console.WriteLine();
        }
    }
}