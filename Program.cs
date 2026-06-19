using StrategyPatternFrete.Estrategias;

namespace StrategyPatternFrete;

/// <summary>
/// Programa de demonstração do padrão Strategy aplicado
/// ao cálculo de frete de um pedido.
/// </summary>
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Demonstração do Design Pattern Strategy ===");
        Console.WriteLine("Cenário: cálculo de frete com diferentes estratégias\n");

        // Criando um pedido já com a estratégia "Frete Normal"
        var pedido1 = new Pedido("Lucas", pesoEmKg: 5m, distanciaEmKm: 120m, new FreteNormal());
        pedido1.ExibirResumo();

        // Mesmos dados, mas trocando a estratégia para Frete Expresso em tempo de execução
        pedido1.DefinirEstrategiaFrete(new FreteExpresso());
        pedido1.ExibirResumo();

        // Outro pedido, optando por Retirada na Loja (frete grátis)
        var pedido2 = new Pedido("Maria", pesoEmKg: 8m, distanciaEmKm: 50m, new RetiradaNaLoja());
        pedido2.ExibirResumo();

        // Comparando as três estratégias para o mesmo pedido
        Console.WriteLine("=== Comparando estratégias para o mesmo pedido ===");
        var estrategias = new List<IEstrategiaFrete>
        {
            new FreteNormal(),
            new FreteExpresso(),
            new RetiradaNaLoja()
        };

        var pedidoComparacao = new Pedido("João", pesoEmKg: 10m, distanciaEmKm: 300m, estrategias[0]);

        foreach (var estrategia in estrategias)
        {
            pedidoComparacao.DefinirEstrategiaFrete(estrategia);
            pedidoComparacao.ExibirResumo();
        }
    }
}
