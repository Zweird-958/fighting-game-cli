using FightingGameCLI.Application.Factories;
using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Domain.Enums;
using FightingGameCLI.Domain.ValueObjects;

namespace FightingGameCLI.Application.States;

public class CombatSession
{
  private readonly List<Enemy> _enemies = [];
  private readonly EnemyFactory _enemyFactory = new();

  public Hero Hero { get; }
  public int CurrentWave { get; private set; } = CombatConstants.DEFAULT_WAVE;
  public int TotalWaves { get; } = CombatConstants.TOTAL_WAVES;
  public bool IsFinished { get; private set; }
  public ICombatState CurrentState { get; private set; }

  public IReadOnlyList<Enemy> Enemies => _enemies;
  public bool HasLivingEnemies => _enemies.Any(enemy => enemy.Health > 0);
  public bool IsLastWave => CurrentWave >= TotalWaves;

  public CombatSession(Hero hero)
  {
    Hero = hero;
    CurrentState = CombatConstants.INITIAL_STATE;
  }


  public void SetEnemies()
  {
    _enemies.Clear();
    _enemies.AddRange(_enemyFactory.Create(EnemyType.Goblin));
  }

  public void Start()
  {
    CurrentState.Execute(this);
  }

  public void ExecuteCurrentState()
  {
    if (IsFinished)
    {
      return;
    }

    CurrentState.Execute(this);
  }

  public void ChangeState(ICombatState state)
  {
    CurrentState = state;
    CurrentState.Execute(this);
  }

  public void ChangeWave()
  {
    CurrentWave++;
  }

  public void MarkAsFinished()
  {
    IsFinished = true;
  }
}
