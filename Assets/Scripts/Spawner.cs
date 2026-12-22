using UnityEngine;

public class Spawner : MonoBehaviour {

    // TODO: public -> [SerializeField] (still shown in the Inspector, hidden from other scripts)
    public Wave[] waves;

    public Enemy enemy;

    // TODO: these four fields can shrink to a single `int waveIndex = -1;` once spawning is a coroutine
    Wave currentWave;
    int currentWaveNumber;

    int enemiesRemainingToSpawn;
    int enemiesRemainingAlive;
    float nextSpawnTime;


    void Start() {
        NextWave ();
    }

    // TODO: replace this per-frame timer with a coroutine:
    //   IEnumerator SpawnWave(Wave wave) {
    //       var delay = new WaitForSeconds(wave.timeBetweenSpawns);
    //       for (int i = 0; i < wave.enemyCount; i++) {
    //           Enemy spawnedEnemy = Instantiate(enemy, Vector3.zero, Quaternion.identity);
    //           spawnedEnemy.OnDeath += OnEnemyDeath;
    //           yield return delay;
    //       }
    //   }
    // and start it from NextWave() with StartCoroutine(SpawnWave(waves[waveIndex]));
    void Update() {
        if(enemiesRemainingToSpawn > 0 && Time.time > nextSpawnTime){
            enemiesRemainingToSpawn--;
            nextSpawnTime = Time.time + currentWave.timeBetweenSpawns;
            // TODO: drop `as Enemy` (Instantiate already returns Enemy)
            Enemy spawnedEnemy = Instantiate(enemy, Vector3.zero, Quaternion.identity) as Enemy;
            spawnedEnemy.OnDeath += OnEnemyDeath;
        }

    }
    

    void OnEnemyDeath() {
        // print("Enemy died");
        enemiesRemainingAlive --;
        if (enemiesRemainingAlive == 0) {
            NextWave();
        }
    }

    // TODO: count from 0 (waveIndex) and return early when waveIndex >= waves.Length,
    //       otherwise calling this after the last wave throws IndexOutOfRangeException
    void NextWave(){
        currentWaveNumber ++;
        print("Wave: " + currentWaveNumber);
        if (currentWaveNumber - 1 < waves.Length){
            currentWave = waves [currentWaveNumber - 1];

            enemiesRemainingToSpawn = currentWave.enemyCount;
            enemiesRemainingAlive = enemiesRemainingToSpawn;
        }
    }


    [System.Serializable]
    public class Wave {
        public int enemyCount;
        public float timeBetweenSpawns;
    }
}