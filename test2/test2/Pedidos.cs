using System;

namespace FreteApp
{
    public class Pedido
    {
        public double CalcularFrete(string modalidade, double peso, double distancia)
        {
            if (modalidade == "PAC")
            {
                return 5 + (peso * 0.5) + (distancia * 0.01);
            }
            else if (modalidade == "SEDEX")
            {
                return 10 + (peso * 0.8) + (distancia * 0.02);
            }
            else if (modalidade == "TRANSPORTADORA")
            {
                return 15 + (peso * 0.4) + (distancia * 0.015);
            }
            else
            {
                return 0; // caso a modalidade seja inválida
            }
        }
    }
}