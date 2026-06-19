namespace StrategyPatternFrete.Estrategias;

/// <summary>
/// Estratégia concreta: Retirada na Loja.
/// Não há custo de frete, independente de peso ou distância,
/// pois o próprio cliente busca o produto.
/// </summary>
public class RetiradaNaLoja : IEstrategiaFrete
{
    public string Nome => "Retirada na Loja";

    public decimal Calcular(decimal pesoEmKg, decimal distanciaEmKm)
    {
        return 0m;
    }
}
