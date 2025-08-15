double saldo = 1000;
int action;
do
{
    Console.WriteLine("Bem-vindo ao nosso sistema!");
    Console.WriteLine("Digite a opção desejada:");
    Console.WriteLine("1 - Ver saldo");
    Console.WriteLine("2 - Sacar");
    Console.WriteLine("3 - Depositar");
    Console.WriteLine("4 - Sair");
    action = Convert.ToInt32(Console.ReadLine());
    switch (action)
    {
        case 1:
            Console.WriteLine($"Seu saldo é {saldo}");
            break;
        case 2:
            Console.WriteLine("Digite o valor que deseja sacar: ");
            double saque = Convert.ToDouble(Console.ReadLine());
            if (saque > saldo)
            {
                Console.WriteLine("Valor indisponível");
            }
            else
            {
                saldo -= saque;
                Console.WriteLine($"Saque de {saque} efetuado!");
            }
            break;
        case 3:
            Console.WriteLine("Digite o valor que deseja depositar: ");
            double depositar = Convert.ToDouble(Console.ReadLine());
            if (depositar > 0)
            {
                saldo += depositar;
                Console.WriteLine($"Depósito de {depositar} efetuado");
            }
            else
            {
                Console.WriteLine("Não é possível depositar um valor negativo!");  
            }
            break;
        case 4:
            Console.WriteLine("Tchau!");
            break;  
        default:
            Console.WriteLine("Digite um valor válido");
            continue;
    }       
    
} while (action != 4);
