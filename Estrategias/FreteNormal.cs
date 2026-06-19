namespace StrategyPatternFrete.Estrategias;

/// <summary>
/// Estratégia concreta: frete Normal (rodoviário).
/// Custo baseado em uma taxa fixa por km mais um adicional por kg.
/// </summary>
public class FreteNormal : IEstrategiaFrete
{
    public string Nome => "Frete Normal";

    private const decimal TaxaPorKm = 0.10m;
    private const decimal TaxaPorKg = 0.50m;

    public decimal Calcular(decimal pesoEmKg, decimal distanciaEmKm)
    {
        return (distanciaEmKm * TaxaPorKm) + (pesoEmKg * TaxaPorKg);
    }
}
