using StrategyPatternFrete.Estrategias;

namespace StrategyPatternFrete;

/// <summary>
/// Contexto do padrão Strategy.
/// O Pedido mantém uma referência a uma estratégia de frete (IEstrategiaFrete),
/// mas não conhece os detalhes de como cada uma calcula o valor.
/// A estratégia pode ser definida na criação do pedido ou trocada
/// depois, em tempo de execução, através do método DefinirEstrategiaFrete.
/// </summary>
public class Pedido
{
    public string Cliente { get; }
    public decimal PesoEmKg { get; }
    public decimal DistanciaEmKm { get; }

    private IEstrategiaFrete _estrategiaFrete;

    public Pedido(string cliente, decimal pesoEmKg, decimal distanciaEmKm, IEstrategiaFrete estrategiaFrete)
    {
        Cliente = cliente;
        PesoEmKg = pesoEmKg;
        DistanciaEmKm = distanciaEmKm;
        _estrategiaFrete = estrategiaFrete;
    }

    /// <summary>
    /// Permite trocar a estratégia de frete em tempo de execução,
    /// por exemplo quando o cliente muda de opção no carrinho.
    /// </summary>
    public void DefinirEstrategiaFrete(IEstrategiaFrete novaEstrategia)
    {
        _estrategiaFrete = novaEstrategia;
    }

    public decimal CalcularFrete()
    {
        return _estrategiaFrete.Calcular(PesoEmKg, DistanciaEmKm);
    }

    public void ExibirResumo()
    {
        decimal valorFrete = CalcularFrete();
        Console.WriteLine($"Cliente: {Cliente}");
        Console.WriteLine($"Peso: {PesoEmKg} kg | Distância: {DistanciaEmKm} km");
        Console.WriteLine($"Estratégia escolhida: {_estrategiaFrete.Nome}");
        Console.WriteLine($"Valor do frete: R$ {valorFrete:F2}");
        Console.WriteLine(new string('-', 40));
    }
}
