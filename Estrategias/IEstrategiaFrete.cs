namespace StrategyPatternFrete.Estrategias;

/// <summary>
/// Interface que define o contrato comum a todas as estratégias de cálculo de frete.
/// É essa abstração que permite ao Contexto (Pedido) trocar de algoritmo
/// em tempo de execução, sem conhecer os detalhes de cada implementação.
/// </summary>
public interface IEstrategiaFrete
{
    /// <summary>
    /// Calcula o valor do frete com base no peso (kg) e na distância (km).
    /// </summary>
    decimal Calcular(decimal pesoEmKg, decimal distanciaEmKm);

    /// <summary>
    /// Nome amigável da estratégia, usado apenas para exibição.
    /// </summary>
    string Nome { get; }
}
