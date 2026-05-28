// Proposer un menu numéroté :
// 1 — Attaque de base
// 2 — Compétence de classe (si cooldown = 0, sinon message d’erreur)
// 3 — Se soigner (+25 PV, 2 utilisations maximum par combat)
// 4 — Afficher le journal du combat (derniers événements)

namespace FightingGameCLI.Domain.Enums;

public enum PlayerAction
{
  BasicAttack = 1,
  ClassSkill = 2,
  Heal = 3,
  ShowCombatLog = 4
}