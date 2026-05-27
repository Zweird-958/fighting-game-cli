namespace FightingGameCLI.Application.Factories;

using FightingGameCLI.Domain.Enums;
using FightingGameCLI.Domain.Interfaces;
using FightingGameCLI.Application.Classes;
using FightingGameCLI.Domain.Entitites;

public class EnemyFactory
{
  private readonly Dictionary<EnemyType, Func<IEnemy>> _registre = new()
  {
    [EnemyType.Goblin] = () => new Goblin(),
  };

  public Enemy Create(EnemyType type)
  {
    if (!_registre.TryGetValue(type, out var factory))
      throw new ArgumentException($"Héros inconnu : {type}");


    return new Enemy(factory());
  }
};

