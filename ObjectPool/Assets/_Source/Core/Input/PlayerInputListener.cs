using Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core.Input
{
    public class PlayerInputListener : MonoBehaviour
    {
        [SerializeField] private PlayerMovement playerMove;
        [SerializeField] private PlayerShoot playerShoot;
        private InputAction _playerMoveAction;
        private InputAction _playerShootAction;

        private void OnEnable()
        {
            _playerMoveAction = InputManager.Instance.GameInput.Game.Jump;
            _playerShootAction = InputManager.Instance.GameInput.Game.Attack;
            _playerMoveAction.performed += DoMove;
            _playerShootAction.performed += DoShoot;
        }
        private void DoMove(InputAction.CallbackContext ctx)
        {
            playerMove.Move();
        }

        private void DoShoot(InputAction.CallbackContext ctx)
        {
            playerShoot.Shoot();
        }

        private void OnDisable()
        {
            _playerMoveAction.performed -= DoMove;
            _playerShootAction.performed -= DoShoot;
            _playerMoveAction = null;
            _playerShootAction = null;
        }
    }
}