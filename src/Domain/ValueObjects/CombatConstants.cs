using FightingGameCLI.Application.States;

namespace FightingGameCLI.Domain.ValueObjects;

public static class CombatConstants
{
  public const int TOTAL_WAVES = 3;
  public const int DEFAULT_WAVE = 0;
  public static readonly ICombatState INITIAL_STATE = new BetweenWavesState();
}