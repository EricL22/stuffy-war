using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Attack
{
    public string name;
    public float damage;
    public float range;
    public KeyCode attackKey;
    public GameObject shotPrefab;
    public AudioClip attackSound;
    public float spawnTimeFactor; // if ranged, spawns the projectile after animation length * factor seconds
}

public class Unit : MonoBehaviour, IDamageable
{
    [Header("Unit Stats")]
    public float health = 100f;
    public float moveSpeed = 5f;
    public int popUsage = 1;
    // P, Lotso, Mobring, Roboman: 2
    // Dakbot: 4
    // Giant: 5
    public float trainingTime = 1f;
    // Shape\Bear:4, Bear\Shape:5, P,Stuffuman:6, Lotso:8, Mobring:10, Roboman:12, Dakbot:16, Giant:20
    public int cost;
    // Shape\Bear:140, Lotso:150, Bear\Shape:160, P:200, Stuffuman:220, Mobring:240, Roboman:300, Dakbot:500, Giant:1000
    public int minLevel;    // level at which to unlock this unit
    // (from 3) P, Lotso, Stuffuman, Bear, Mobring, Roboman, Shape, Dakbot, Giant
    public Sprite frozenSprite;
    public bool isFrozen = false;
    public string type { get; private set; }

    [Header("Attacks")]
    public Attack[] attacks;

    protected UnitAnimator ua;
    protected UnitController uc;
    bool isDead = false;

    protected virtual void Start()
    {
        type = gameObject.name.Replace("(Clone)", "");
        ua = GetComponent<UnitAnimator>();
        uc = GetComponent<UnitController>();

        if (uc != null && uc.team == Team.Player)
        {
            health += PlayerData.instance.GetStatUpgrade(type, "Health");
            moveSpeed += PlayerData.instance.GetStatUpgrade(type, "Speed");
            foreach (Attack a in attacks)
            {
                if (a.name == "Phaser")
                    a.damage += PlayerData.instance.GetStatUpgrade(type, "Damage");
                else
                    a.damage += PlayerData.instance.GetStatUpgrade(a.name, "Damage");
            }
        }
    }

    public virtual void PerformAttack(Attack attack)
    {
        if (attack.range <= 1) HandleMelee(attack);
        else HandleRanged(attack);
    }

    void HandleMelee(Attack a)
    {
        // Define the horizontal range (based on attack.range) and vertical range (fixed ±0.5)
        float horizontalRange = a.range;
        float verticalRange = 0.5f;

        // Get all colliders within a box area based on the range
        Collider2D[] colliders = Physics2D.OverlapBoxAll(
            transform.position, // Center of the box
            new Vector2(horizontalRange * 2, verticalRange * 2), // Width and height of the box
            0f // No rotation
        );

        IDamageable closestUnit = null;
        float closestDistance = float.MaxValue;

        // If there are any colliders, try to interact with the first one
        foreach (Collider2D collider in colliders)
        {
            // Skip colliders belonging to this GameObject or its children
            if (collider.gameObject == this.gameObject)
                continue;

            ITargetable unitController = collider.GetComponentInParent<ITargetable>();

            if (unitController != null && unitController.IsEnemy(uc.team))
            {
                // Calculate distance to the enemy unit
                float distance = Vector2.Distance(transform.position, collider.transform.parent.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestUnit = collider.GetComponentInParent<IDamageable>();
                }
            }
        }

        if (closestUnit != null)
        {
            AudioManager.instance.PlaySound(a.attackSound);
            ua.TriggerAnimation(a.name);

            // Damage the other unit
            closestUnit.TakeDamage(a.damage);
        }
    }

    void HandleRanged(Attack a)
    {
        AudioManager.instance.PlaySound(a.attackSound);
        ua.TriggerAnimation(a.name);
        if (a.spawnTimeFactor != 0f) StartCoroutine(SpawnRangedProjectileOnAnimEnd(a));
        else SpawnRangedProjectile(a);
    }

    void SpawnRangedProjectile(Attack a)
    {
        try
        {
            IProjectile shot = Instantiate(a.shotPrefab,
                transform.Find("ShotSpawn").position,
                transform.Find("ShotSpawn").rotation).GetComponent<IProjectile>();
            shot.team = uc.team;
            shot.damage = a.damage;
            shot.trueYPos = transform.position.y;
            shot.range = a.range;
        }
        catch (System.NullReferenceException)
        {
            if (a.shotPrefab == null) Debug.LogError($"Missing shotPrefab for {a.name} on {gameObject.name}");
            if (transform.Find("ShotSpawn") == null) Debug.LogError($"Missing ShotSpawn object on {gameObject.name}");
        }
    }

    System.Collections.IEnumerator SpawnRangedProjectileOnAnimEnd(Attack a)
    {
        UnitAnimator ua = GetComponent<UnitAnimator>();

        if (ua != null)
        {
            // Wait a tiny amount for the state to change
            yield return new WaitForSeconds(0.1f);

            // Get the current animation's length
            float animationLength = ua.GetAnimatorState().length * a.spawnTimeFactor;

            // Wait for the length of the animation to finish
            yield return new WaitForSeconds(animationLength);

            // Once animation finishes, spawn the projectile
            SpawnRangedProjectile(a);
        }
    }

    public float GetHealth() { return health; }
    public virtual void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            if (!isDead)
            {
                isDead = true;
                Die();
            }
            else Debug.Log($"{gameObject.name} detecting extraneous collisions!");
        }
    }

    protected virtual void Die()
    {
        if (isFrozen) Unfreeze();
        if (SelectionManager.instance.selectedUnit == GetComponent<PlayerController>()) SelectionManager.instance.SelectDefault();
        if (uc.team == Team.Player) GameController.instance.playerPopulation -= popUsage;
        else GameController.instance.enemyPopulation -= popUsage;
        uc.UnregisterForRows();
        PlayRandomDieTrigger();
        DisableAllControllers();
        PlayDeathSound();
        Debug.Log($"{gameObject.name} has died.");
        Destroy(gameObject, 30f);
    }

    protected virtual void PlayDeathSound()
    {
        if (AudioManager.instance.deathSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, AudioManager.instance.deathSounds.Length);
            AudioManager.instance.PlaySound(AudioManager.instance.deathSounds[randomIndex], 2f);
        }
    }

    public void Kill()
    {
        if (isFrozen) Unfreeze();
        if (SelectionManager.instance.selectedUnit == GetComponent<PlayerController>()) SelectionManager.instance.SelectDefault();
        if (uc.team == Team.Player) GameController.instance.playerPopulation -= popUsage;
        else GameController.instance.enemyPopulation -= popUsage;
        uc.UnregisterForRows();
        Debug.Log($"{gameObject.name} has died instantly.");
        Destroy(gameObject);
    }

    private void DisableAllControllers()
    {
        PlayerController pc = GetComponent<PlayerController>();
        if (pc != null) pc.enabled = false;

        UnitController uc = GetComponent<UnitController>();
        if (uc != null) uc.enabled = false;

        Collider2D c2 = GetComponentInChildren<Collider2D>();
        if (c2 != null) c2.enabled = false;
    }

    void PlayRandomDieTrigger()
    {
        // Get all the parameters in the Animator
        AnimatorControllerParameter[] parameters = ua.GetAnimatorParameters();

        // List to hold the triggers that start with "Die"
        List<string> dieTriggers = new List<string>();

        // Find all parameters that are triggers and start with "Die"
        foreach (AnimatorControllerParameter parameter in parameters)
        {
            if (parameter.type == AnimatorControllerParameterType.Trigger && parameter.name.StartsWith("Die"))
            {
                dieTriggers.Add(parameter.name);
            }
        }

        // If there are any triggers found, pick a random one
        if (dieTriggers.Count > 0)
        {
            string randomDieTrigger = dieTriggers[Random.Range(0, dieTriggers.Count)];
            ua.TriggerAnimation(randomDieTrigger);
        }
    }

    public void Freeze()
    {
        ua.Disable();
        GetComponentInChildren<SpriteRenderer>().sprite = frozenSprite;
        isFrozen = true;
        Debug.Log($"{gameObject.name} has been frozen.");
    }

    public void Unfreeze()
    {
        ua.Enable();
        isFrozen = false;
        Debug.Log($"{gameObject.name} has been unfrozen.");
    }
}