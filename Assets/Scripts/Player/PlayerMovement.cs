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
            rb.MovePosition(rb.position + dir * gameConfig.PlayerSpeed * Time.fixedDeltaTime);
        }
    }
}