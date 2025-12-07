using UnityEngine;

namespace ZagroTest.Core
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Game/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Player")]
        public float PlayerSpeed = 5f;
    }
}