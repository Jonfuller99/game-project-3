using System.Collections.Generic;

namespace game_project_3
{
    /// <summary>Everything that has to survive moving between screens</summary>
    public class GameProgress
    {
        public int Gems;
        public int Health = -1;                       // -1 = never set, use full health
        public bool HasBow;
        public bool RelicCollected;
        public bool BruteDefeated;
        public bool ReturningFromLevel;
        public HashSet<int> CollectedGemIndices = new HashSet<int>();   // index into the lobby's gem list

        public HashSet<int> Level1GemIndices = new HashSet<int>();
        public HashSet<int> DeadEnemyIndices = new HashSet<int>();
    }
}