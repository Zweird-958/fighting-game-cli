// ── Contrat commun ──────────────────────────────────────────────
public interface IFightState
{
  void Execute(FightContext ctx);
  string Description { get; }
}

// ── Contexte ────────────────────────────────────────────────────
public class FightContext
{
  private IFightState _state = new IdleState();

  public void SetState(IFightState state)
  {
    _state = state;
  }

  public void Execute()
  {
    _state.Execute(this);
  }
}

public class PlayerTurnState : IFightState
{
  public string Description => "En attente";

  public void Execute(FightContext ctx)
  {
    Console.WriteLine("  Lancement du brassage...");
    ctx.SetState(new BrewingState());
  }
}

// ── État 2 : Brewing ─────────────────────────────────────────────
public class BrewingState : ICoffeeMachineState
{
  public string Description => "En train de brasser";

  public void PressButton(CoffeeMachine ctx)
  {
    // Simulons soit un succès, soit une panne
    bool reservoirVide = new Random().Next(2) == 0;

    if (reservoirVide)
    {
      Console.WriteLine("  Réservoir vide — panne !");
      ctx.SetState(new ErrorState("Réservoir vide"));
    }
    else
    {
      Console.WriteLine("  Café prêt !");
      ctx.SetState(new IdleState());
    }
  }
}

// ── État 3 : Error ───────────────────────────────────────────────
public class ErrorState : ICoffeeMachineState
{
  private readonly string _raison;

  public ErrorState(string raison) => _raison = raison;
  public string Description => $"Erreur ({_raison})";

  public void PressButton(CoffeeMachine ctx)
  {
    Console.WriteLine($"  Reset — erreur '{_raison}' effacée.");
    ctx.SetState(new IdleState());
  }
}

// ── Programme principal ──────────────────────────────────────────
var machine = new CoffeeMachine();

machine.PressButton();  // Idle → Brewing
machine.PressButton();  // Brewing → Idle ou Error
machine.PressButton();  // selon résultat précédent