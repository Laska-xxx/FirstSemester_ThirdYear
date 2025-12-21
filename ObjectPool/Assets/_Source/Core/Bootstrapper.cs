using Core.ObjectPool;
using Core.Input;
using UnityEngine;
using Player;
using HitIfCollision;
using Bullet;
using Enemy;
using Obstacle;
using Score;

namespace Core
{
    public class Bootstrapper : MonoBehaviour
    {
        [Header("Bullet")]
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private Transform bulletContainer;
        [SerializeField] int bulletCount;
        [Header("Enemy")]
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private Transform enemyContainer;
        [SerializeField] int enemyCount;
        [SerializeField] private EnemySpawnController enemySpawnController;
        [Header("Obstacle")]
        [SerializeField] private GameObject obstaclePrefab;
        [SerializeField] private Transform obstacleContainer;
        [SerializeField] int obstacleCount;
        [SerializeField] private ObstacleSpawnController obstacleSpawnController;
        [Header("Player")]
        [SerializeField] private PlayerShoot playerShoot;
        [SerializeField] private PlayerHealth playerHealth;
        [Header("Score")]
        [SerializeField] private int pointsPerSecond;
        [SerializeField] private ScoreView scoreView;
        [SerializeField] private ScoreController _scoreController;
        private ScoreModel _scoreModel;
        
        [Header("Health")]
        [SerializeField] private ViewPlayerHealth viewPlayerHealth;



        private IObjectPool<BulletBase> _bulletPool;
        private IPoolebleItemCreator<BulletBase> _bulletCreator;
        private IObjectPool<EnemyBase> _enemyPool;
        private IPoolebleItemCreator<EnemyBase> _enemyCreator;
        private IObjectPool<ObstacleBase> _obstaclePool;
        private IPoolebleItemCreator<ObstacleBase> _obstacleCreator;

        
        private void Awake()
        {
            InputManager.Init();
            InitObjectPool();
            obstacleSpawnController.Init(_obstaclePool);
            enemySpawnController.Init(_enemyPool);

            _scoreModel = new ScoreModel(pointsPerSecond);
            _scoreController.Init(_scoreModel, scoreView);
            StartCoroutine(_scoreController.ScoreCountine());

            playerShoot.Init(_bulletPool);
            playerHealth.Init(viewPlayerHealth);
        }

        private void InitObjectPool()
        {
            _bulletCreator = new PoolebleItemCreator<BulletBase>(bulletPrefab, bulletContainer, bulletCount);
            _bulletPool = new ObjectPool<BulletBase>(_bulletCreator.CreateQueueItems(), _bulletCreator.GetCreateAction());

            _enemyCreator = new PoolebleItemCreator<EnemyBase>(enemyPrefab, enemyContainer, enemyCount);
            _enemyPool = new ObjectPool<EnemyBase>(_enemyCreator.CreateQueueItems(), _enemyCreator.GetCreateAction());

            _obstacleCreator = new PoolebleItemCreator<ObstacleBase>(obstaclePrefab, obstacleContainer, obstacleCount);
            _obstaclePool = new ObjectPool<ObstacleBase>(_obstacleCreator.CreateQueueItems(), _obstacleCreator.GetCreateAction());
        }
    }
}