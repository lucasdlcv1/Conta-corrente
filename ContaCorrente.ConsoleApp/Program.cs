
//Conta

using ContaCorrente.ConsoleApp.Entidades;

Conta contaLucas = new Conta();
contaLucas.id = 1;
contaLucas.titular = "Lucas";
contaLucas.saldo = 1000;
contaLucas.limiteDebito = 800;

Conta contaTiago = new Conta();
contaTiago.id = 2;
contaTiago.titular = "Tiago";
contaTiago.saldo = 6000;
contaTiago.limiteDebito = 4000;

while (true)
{
   // Console.Clear();
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine($"Conta Corrente");
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine("1 - Saque");
    Console.WriteLine("2 - Depósito");
    Console.WriteLine("3 - Realizar Transferencia");
    Console.WriteLine("4 - Consulta de Saldo");
    Console.WriteLine("S - Sair");
    Console.WriteLine("---------------------------------------------");
    Console.Write("> ");
    string? opcaoMenu = Console.ReadLine();

    if (opcaoMenu?.ToUpper() == "S")
        break;


    if (opcaoMenu == "1")
    {
        Console.Write("Digite o valor do saque: R$ ");
        decimal valorsaque = Convert.ToDecimal(Console.ReadLine());

        contaLucas.Sacar(valorsaque);
        continue;
    }
    else if (opcaoMenu == "2")
    {
        Console.Write("Digite o valor do deposito? R$ ");
        decimal valorDeposito = Convert.ToDecimal(Console.ReadLine());

        contaLucas.Depositar(valorDeposito);
        continue;
    }

    else if (opcaoMenu == "3")
    {
        Console.Write("Digite o valor que deseja transferir? R$ ");
        decimal valorTransferencia = Convert.ToDecimal(Console.ReadLine());

        contaLucas.Transferir(valorTransferencia, contaTiago);
    }

    else if (opcaoMenu == "4")
    {
        contaLucas.VisualizarSaldo();
        continue;
    }
}