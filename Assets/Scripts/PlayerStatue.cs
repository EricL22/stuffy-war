using UnityEngine;

public class PlayerStatue : Statue
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    new void Start()
    {
        float oldHealth = health;
        health += PlayerData.instance.GetStatUpgrade("Statue", "Health");
        healthScaleFactor = health / oldHealth;
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override bool IsEnemy(Team otherTeam)
    {
        return otherTeam != Team.Player;
    }

    protected override void OnHealthDepleted()
    {
        base.OnHealthDepleted();
        gameOverMenu.DisplayLose();
    }
}
