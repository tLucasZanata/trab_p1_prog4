namespace StrategyPatternFrete.Estrategias;

/// <summary>
/// Estratégia concreta: frete Expresso (aéreo).
/// Mais caro, pois aplica uma taxa por km maior, um adicional fixo
/// de urgência e multiplica o valor final por kg.
/// </summary>
public class FreteExpresso : IEstrategiaFrete
{
    public string Nome => "Frete Expresso";

    private const decimal TaxaPorKm = 0.30m;
    private const decimal TaxaPorKg = 1.20m;
    private const decimal TaxaDeUrgencia = 15.00m;

    public decimal Calcular(decimal pesoEmKg, decimal distanciaEmKm)
    {
        return (distanciaEmKm * TaxaPorKm) + (pesoEmKg * TaxaPorKg) + TaxaDeUrgencia;
    }
}
