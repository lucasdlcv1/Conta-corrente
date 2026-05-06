using System;
using ContaCorrente.ConsoleApp.Entidades;

namespace ContaCorrente.ConsoleApp.Entidades;

public class Conta
{
    public int id;

    public string titular;
    public decimal saldo;
    public decimal limiteDebito;


    public void Sacar(decimal valorsaque)
    {
        decimal limiteSaque = saldo + limiteDebito;

        if (valorsaque > limiteSaque)
        {
            Console.WriteLine("Nao eh possilvo fazer o saque. Limite ultrapassado.");
            Console.ReadLine();
        }

        else
        {
            saldo -= valorsaque;

            Console.WriteLine($"O saque de R$ {valorsaque} foi efetuado com sucesso.");
            Console.ReadLine();
        }
    }

    public void Depositar(decimal valorDeposito)
    {
        saldo += valorDeposito;

        Console.WriteLine($"O deposito de R$ {valorDeposito} foi efetuado com sucesso.");
        Console.ReadLine();
    }

    public void Transferir(decimal valorTransferencia, Conta contaDestino)
    {
        decimal limiteSaque = saldo + limiteDebito;

        if (valorTransferencia > limiteSaque)
        {
            Console.WriteLine("Nao eh possilvo fazer o saque. Limite ultrapassado.");
            Console.ReadLine();
        }

        this.Sacar(valorTransferencia);
        contaDestino.Depositar(valorTransferencia);
    }
    public void VisualizarSaldo()
    {
        Console.WriteLine($"O saldo da conta de {titular} eh de: {saldo}");
        Console.ReadLine();
    }

}