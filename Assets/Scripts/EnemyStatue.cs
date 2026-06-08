using UnityEngine;

public class EnemyStatue : Statue
{
    [Header("Model Prefabs")]
    public GameObject[] statueModelPrefabs; // Array of different statue model prefabs

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    new void Start()
    {
        // Safety check
        if (statueModelPrefabs.Length == 0)
        {
            Debug.LogError("Statue models or visuals parent is not assigned.");
            return;
        }

        // Instantiate the model for this level
        if (PlayerData.instance != null)
        {
            int index = PlayerData.instance.currentLevel - 1;
            GameObject selectedModel = statueModelPrefabs[index];

            Instantiate(selectedModel, this.transform);
        }

        healthBar.SetMaxHealth(health);
    }

    public override bool IsEnemy(Team otherTeam)
    {
        return otherTeam != Team.Enemy;
    }

    protected override void OnHealthDepleted()
    {
        if (PlayerData.instance.currentLevel < 12)
        {
            base.OnHealthDepleted();
            gameOverMenu.DisplayWin();
            PlayerData.instance.currentLevel++;
        }
        else
        {
            var children = GetComponentsInChildren<Transform>();

            // Destroy all children first
            foreach (Transform child in children)
            {
                if (gameObject != child.gameObject)
                    Destroy(child.gameObject);
            }

            Instantiate(statueModelPrefabs[12], this.transform);

            GameController.instance.SpawnUnit(GameController.instance.bossUnit,
                GameController.instance.bossUnit.transform.position, Team.Enemy, false);
        }
    }
}
