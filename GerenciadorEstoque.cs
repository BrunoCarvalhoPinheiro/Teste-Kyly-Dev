using System;
using System.Collections.Generic;

namespace TesteDeveloper
{
    public class GerenciadorEstoque
    {

        private readonly IList<EstoqueProduto> _estoques;

        public GerenciadorEstoque(IList<EstoqueProduto> estoques)
        {
            _estoques = estoques ?? throw new ArgumentNullException(nameof(estoques));
        }

        public bool EstoqueDisponivel(string referencia, int quantidadeRequerida)
        {

            foreach (EstoqueProduto estoque in _estoques)
            {
                if (estoque.Referencia == referencia)
                {
                    if (estoque.SaldoEstoque >= quantidadeRequerida)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            return false;
        }
        public int GetSaldo(string referencia)
        {
            foreach (EstoqueProduto estoque in _estoques)
            {
                if (estoque.Referencia == referencia)
                {
                    return estoque.SaldoEstoque;
                }
            }
            return 0;
        }

        public override string ToString()
        {
             string resultado = "";

            foreach (EstoqueProduto estoque in _estoques)
            {
                resultado += $"Referência: {estoque.Referencia} Saldo: {estoque.SaldoEstoque}{Environment.NewLine}";

            }

            return resultado;
        }


    }
}
