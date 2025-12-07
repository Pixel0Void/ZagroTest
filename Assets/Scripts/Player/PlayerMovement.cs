using UnityEngine;
using ZagroTest.Core;

namespace ZagroTest.Player
{
    [RequireComponent(typeof(PlayerInput), typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private GameConfig gameConfig;
        private PlayerInput input;
        private Rigidbody2D rb;

        private void Awake()
        {
            input = GetComponent<PlayerInput>();
            rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            Vector2 dir = input.MoveInput.normalized;

            Vector2 newPos = rb.position +
                 dir * gameConfig.PlayerSpeed * Time.fixedDeltaTime;

            newPos.x = Mathf.Clamp(newPos.x, gameConfig.SpawnMin.x, gameConfig.SpawnMax.x);
            newPos.y = Mathf.Clamp(newPos.y, gameConfig.SpawnMin.y, gameConfig.SpawnMax.y);

            rb.MovePosition(newPos);
        }
    }
}