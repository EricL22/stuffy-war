using UnityEngine;
using TMPro;
using System.Linq;

public enum Command
{
    Garrison,
    Defend,
    Attack
}

public class GameController : MonoBehaviour
{
    public static GameController instance;

    public int playerEnergy;
    public int playerPopulation;
    public int playerPassiveIncome;
    public Command playerCommand;
    int playerUnitsInGarrison;
    int playerGarrisonSize;

    public int enemyEnergy;
    public int enemyPopulation;
    public int enemyPassiveIncome;
    public Command enemyCommand;
    int enemyUnitsInGarrison;
    int enemyGarrisonSize;

    public GameObject energyDepositPrefab;
    public int numberOfDeposits = 10;
    public Vector2 spawnAreaMin = new Vector2(-28f, -5f);
    public Vector2 spawnAreaMax = new Vector2(28f, -2.65f);
    public TextMeshProUGUI infoText;

    public GameObject startingUnit;
    public GameObject guardUnit;
    public GameObject bossUnit;
    public Vector3 playerSpawnPos = new Vector3(-34f, -3.825f);
    public Material enemyMaterial;
    public int popLimit = 40;
    public float garrisonXPos = -36f;
    public GameObject[] enemyPreferredUnits;

    private float timer = 0f;    // Timer to track time elapsed

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        SpawnEnergyDeposits();
    }

    private void Start()
    {
        int newPopulation = startingUnit.GetComponent<Unit>().popUsage;
        SpawnUnit(startingUnit, playerSpawnPos, Team.Player);
        playerPopulation += newPopulation;

        int startingEnemy = 1;
        if (PlayerData.instance.currentLevel > 6) startingEnemy++;
        if (PlayerData.instance.currentLevel > 9) startingEnemy += 4;
        for (int i = 0; i < startingEnemy; i++)
        {
            SpawnUnit(startingUnit, new Vector3(-playerSpawnPos.x, playerSpawnPos.y), Team.Enemy);
            enemyPopulation += newPopulation;
            numberOfCollectors++;
        }

        // the later levels get a bonus in starting income
        if (PlayerData.instance.currentLevel > 9) enemyEnergy += 250;

        playerPassiveIncome += PlayerData.instance.incomeBonus;
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        // Increment timer by the time elapsed since the last frame
        timer += Time.deltaTime;

        // Check if 1 second has passed
        if (timer >= 1f)
        {
            // Add exactly 2 units of energy
            playerEnergy += playerPassiveIncome;
            enemyEnergy += enemyPassiveIncome;

            // Reset timer for the next second
            timer -= 1f;  // or timer = 0f;
        }

        EvaluateGuardSpawn();
        EvaluateEnemyAI();
        UpdateEnergyDisplay();
    }

    private int numberOfCollectors;
    private bool isTraining = false;
    private bool waitingForDefense = false;

    public void NotifyEnemyCollectorDeath()
    {
        numberOfCollectors--;
    }

    void EvaluateEnemyAI()
    {
        // choose between spawning Collector or any other unit
        // if preferred unit is set, always choose that
        if (!isTraining)
        {
            if (Random.Range(1, 4) == 1 && (numberOfCollectors < 2
                || PlayerData.instance.currentLevel > 3 && numberOfCollectors < 4
                || PlayerData.instance.currentLevel > 6 && numberOfCollectors < 6
                || PlayerData.instance.currentLevel > 9 && numberOfCollectors < 8))
            {
                HandleSpawnEnemyUnit(startingUnit); // decouple Collector from starting unit?
            }
            else
            {
                if (PlayerData.instance.currentLevel <= enemyPreferredUnits.Length
                    && enemyPreferredUnits[PlayerData.instance.currentLevel - 1] != null)
                    HandleSpawnEnemyUnit(enemyPreferredUnits[PlayerData.instance.currentLevel - 1]);
                else
                {
                    var nonNullUnits = enemyPreferredUnits.Where(unit => unit != null).ToArray();
                    HandleSpawnEnemyUnit(nonNullUnits[Random.Range(0, nonNullUnits.Length)]);
                }
            }
        }

        // choose battle mode:
        // Attack if number of units > player's
        // Defend if number of units < player's
        // Garrison if number of units << player's and player is attacking
        if (enemyPopulation > playerPopulation || enemyPopulation == popLimit && Random.Range(0, 100) < 5)
            enemyCommand = Command.Attack;
        else
        {
            if (!waitingForDefense)
            {
                StartCoroutine(DelayDefense(5f));  // wait 5 seconds to respond
                if (enemyPopulation < playerPopulation / 4 && playerCommand == Command.Attack
                    && GameObject.FindFirstObjectByType<EnemyStatue>().GetHealth() > 600)
                    enemyCommand = Command.Garrison;
                else enemyCommand = Command.Defend;
            }
            // if the player can do 300 damage in less than 5 seconds, ignore the wait, defend immediately!
            if (GameObject.FindFirstObjectByType<EnemyStatue>().GetHealth() < 300)
                enemyCommand = Command.Defend;
        }
    }

    private System.Collections.IEnumerator DelayDefense(float time)
    {
        waitingForDefense = true;
        yield return new WaitForSeconds(time);
        waitingForDefense = false;
    }

    void HandleSpawnEnemyUnit(GameObject unitPrefab)
    {
        Unit unitUnit = unitPrefab.GetComponent<Unit>();
        int unitPop = unitUnit.popUsage;
        float trainingTime = unitUnit.trainingTime;
        int cost = unitUnit.cost;
        if (enemyPopulation + unitPop <= popLimit && enemyEnergy >= cost)
        {
            enemyEnergy -= cost;
            enemyPopulation += unitPop;
            if (unitPrefab == startingUnit) numberOfCollectors++;
            isTraining = true;
            StartCoroutine(DelaySpawnEnemyUnit(unitPrefab, trainingTime));
        }
    }

    private System.Collections.IEnumerator DelaySpawnEnemyUnit(GameObject unit, float time)
    {
        yield return new WaitForSeconds(time);
        SpawnUnit(unit, new Vector3(-playerSpawnPos.x, playerSpawnPos.y), Team.Enemy);
        isTraining = false;
    }

    void EvaluateGuardSpawn()
    {
        if (playerUnitsInGarrison >= 5 && playerGarrisonSize < 4)
        {
            SpawnUnit(guardUnit, new Vector3(garrisonXPos, -3.825f), Team.Player);
            playerUnitsInGarrison -= 5;
            playerGarrisonSize++;
        }
        if (enemyUnitsInGarrison >= 5 && enemyGarrisonSize < 4)
        {
            SpawnUnit(guardUnit, new Vector3(-garrisonXPos, -3.825f), Team.Enemy);
            enemyUnitsInGarrison -= 5;
            enemyGarrisonSize++;
        }
    }

    void UpdateEnergyDisplay()
    {
        infoText.text = "Energy: " + playerEnergy.ToString() + "\nPopulation: " + playerPopulation.ToString() + "/" + popLimit.ToString();
    }

    void SpawnEnergyDeposits()
    {
        for (int i = 0; i < numberOfDeposits; i++)
        {
            // Generate random position within the spawn area bounds
            float randomX = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
            float randomY = Random.Range(spawnAreaMin.y, spawnAreaMax.y);

            // Create a random position
            Vector3 randomPosition = new Vector3(randomX, randomY, 0f);

            // Instantiate the energy deposit prefab at the random position
            Instantiate(energyDepositPrefab, randomPosition, Quaternion.identity);
        }
    }

    public void SpawnUnit(GameObject prefab, Vector3 position, Team team, bool useMaterial = true)
    {
        Quaternion rot = team == Team.Player ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f);
        GameObject unit = Instantiate(prefab, position, rot);
        UnitController unitController = unit.GetComponent<UnitController>();
        unitController.team = team;
        unitController.RegisterForRows();

        if (team == Team.Enemy)
        {
            Destroy(unit.GetComponent<PlayerController>());
            if (useMaterial)
                unit.GetComponentInChildren<SpriteRenderer>().material = enemyMaterial;
        }
    }

    public void IncreaseGarrison(Team team)
    {
        if (team == Team.Player) playerUnitsInGarrison++;
        else enemyUnitsInGarrison++;
    }

    public void ClearGarrison(Team team)
    {
        if (team == Team.Player)
        {
            playerUnitsInGarrison = 0;
            playerGarrisonSize = 0;
        }
        else
        {
            enemyUnitsInGarrison = 0;
            enemyGarrisonSize = 0;
        }
    }

    // For UI use only
    public void SetPlayerCommand(int newCommand)
    {
        playerCommand = (Command) newCommand;
    }
}
