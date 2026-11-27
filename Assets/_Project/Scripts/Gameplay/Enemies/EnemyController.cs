using System;
using _Project.Scripts.Gameplay.Character;
using UnityEngine;
using UnityEngine.XR;

namespace _Project.Scripts.Gameplay.Enemies
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private float attackRange = 0.8f;
        private Rigidbody2D _rigidbody;
        private EnemyStats _stats;
        private EnemyHealth _health;
        private Transform _playerTransform;
        private PlayerHealth _playerHealth;
        [SerializeField] private float detectionRange = 5f;
        [SerializeField] private float leashRange = 8f;

        private Vector2 _homePosition;


        private enum EnemyState
        {
            Idle,
            Chase,
            Return,
            Windup,
            Attack,
            Recovery
        }

        [SerializeField] private float windupDuration = 0.5f;

        private EnemyState _currentState = EnemyState.Idle;
        private float _stateTimer;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _stats = GetComponent<EnemyStats>();
            _health = GetComponent<EnemyHealth>();
            if (_stats == null)
            {
                Debug.LogError("Missing enemy Stats", this);
                enabled = false;
                return;
            }

            if (attackRange <= 0f || _stats.AttackCooldown <= 0f || windupDuration <= 0f)
            {
                Debug.LogError(
                    "Attack range and cooldown must be greater than zero, and windup duration cannot be negative.",
                    this);
                enabled = false;
            }
        }

        private void FixedUpdate()
        {
            if (_playerHealth == null || _playerHealth.IsDead)
            {
                _rigidbody.linearVelocity = Vector2.zero;
                return;
            }

            switch (_currentState)
            {
                case EnemyState.Idle:
                    UpdateIdle();
                    break;
                case EnemyState.Chase:
                    UpdateChase();
                    break;
                case EnemyState.Return:
                    UpdateReturn();
                    break;
                case EnemyState.Windup:
                    UpdateWindup();
                    break;
                case EnemyState.Attack:
                    UpdateAttack();
                    break;
                case EnemyState.Recovery:
                    UpdateRecovery();
                    break;
            }
        }

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError(
                    "EnemyController could not find a GameObject tagged Player.",
                    this
                );
                enabled = false;
                return;
            }

            _homePosition = _rigidbody.position;
            _playerTransform = player.transform;
            _playerHealth = _playerTransform.GetComponent<PlayerHealth>();
            if (_playerHealth == null)
            {
                Debug.LogError(
                    "Player requires PlayerHealth on the same GameObject.",
                    player
                );
                enabled = false;
            }
        }

        private void UpdateIdle()
        {
            _rigidbody.linearVelocity = Vector2.zero;
            Vector2 toPlayer = (Vector2)_playerTransform.position - _rigidbody.position;
            Vector2 playerFromHome = (Vector2)_playerTransform.position - _homePosition;

            bool playerIsClose = toPlayer.sqrMagnitude <= detectionRange * detectionRange;
            bool playerIsInsideLeash = playerFromHome.sqrMagnitude <= leashRange * leashRange;

            if (playerIsClose && playerIsInsideLeash)
            {
                ChangeState(EnemyState.Chase);
            }
        }

        private void UpdateChase()
        {
            Vector2 toPlayer = (Vector2)(_playerTransform.position - transform.position);
            Vector2 toHome = (Vector2)(_homePosition - _rigidbody.position);
            if (toPlayer.sqrMagnitude <= attackRange * attackRange)
            {
                _rigidbody.linearVelocity = Vector2.zero;
                ChangeState(EnemyState.Windup);
                return;
            }

            if (toHome.sqrMagnitude >= leashRange * leashRange)
            {
                _rigidbody.linearVelocity = Vector2.zero;
                ChangeState(EnemyState.Return);
                return;
            }

            _rigidbody.linearVelocity = toPlayer.normalized * _stats.MoveSpeed;
        }

        private void UpdateReturn()
        {
            if (_health == null)
            {
                Debug.LogError("Chưa tìm thấy thông tin Heath Enemy", this);
                enabled = false;
                return;
            }

            Vector2 toHome = _homePosition - _rigidbody.position;
            if (toHome.sqrMagnitude < 0.01f)
            {
                _rigidbody.linearVelocity = Vector2.zero;

                ChangeState(EnemyState.Idle);
                return;
            }

            _rigidbody.linearVelocity = toHome.normalized * _stats.MoveSpeed;
        }

        private void UpdateWindup()
        {
            _rigidbody.linearVelocity = Vector2.zero;
            _stateTimer -= Time.fixedDeltaTime;
            if (_stateTimer <= 0f)
            {
                ChangeState(EnemyState.Attack);
            }
        }

        private void UpdateAttack()
        {
            _rigidbody.linearVelocity = Vector2.zero;
            Vector2 toPlayer = (Vector2)(_playerTransform.position - transform.position);
            if (toPlayer.sqrMagnitude <= attackRange * attackRange)
            {
                _playerHealth.TakeDamage(_stats.Attack, _stats.AttackDamageType);
            }

            ChangeState(EnemyState.Recovery);
        }

        private void UpdateRecovery()
        {
            _rigidbody.linearVelocity = Vector2.zero;
            _stateTimer -= Time.fixedDeltaTime;
            if (_stateTimer <= 0f)
            {
                Vector2 toPlayer = (Vector2)(_playerTransform.position - transform.position);
                if (toPlayer.sqrMagnitude <= attackRange * attackRange)
                {
                    ChangeState(EnemyState.Windup);
                }
                else
                {
                    ChangeState(EnemyState.Chase);
                }
            }
        }

        private void ChangeState(EnemyState newState)
        {
            _currentState = newState;
            if (newState == EnemyState.Windup)
            {
                _stateTimer = windupDuration;
            }
            else if (newState == EnemyState.Recovery)
            {
                _stateTimer = _stats.AttackCooldown;
            }
        }
    }
}