using System;
using FreteApp;

class Program
{
    static void Main()
    {
        Pedido pedido = new Pedido();

        Console.WriteLine("1-PAC  2-SEDEX  3-TRANSPORTADORA");
        int opcao = Convert.ToInt32(Console.ReadLine());

        string modalidade = "";

        if (opcao == 1) modalidade = "PAC";
        if (opcao == 2) modalidade = "SEDEX";
        if (opcao == 3) modalidade = "TRANSPORTADORA";

        Console.Write("Peso: ");
        double peso = Convert.ToDouble(Console.ReadLine());

        Console.Write("Distância: ");
        double distancia = Convert.ToDouble(Console.ReadLine());

        double valor = pedido.CalcularFrete(modalidade, peso, distancia);

        Console.WriteLine("Frete: R$ " + valor);
    }
}