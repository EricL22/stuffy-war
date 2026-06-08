using UnityEngine;
using Unity.VectorGraphics;

public class UpgradeButton : MonoBehaviour
{
    public string objName; // The unit type or attack this button upgrades
    public string statName; // "Health", "Damage", "Speed", etc.
    public float upgradeValue; // Amount to increase the stat
    public int maxUpgrades;
    public AudioClip audioClip;
    public RectTransform parentTransform;
    public GameObject healthUnitPrefab; // Access health ratio for health upgrades sizing

    int currentUpgrades;
    Vector2 originalSize;

    private void Start()
    {
        switch (statName)
        {
            case "Income":
                currentUpgrades = PlayerData.instance.incomeBonus / (int)upgradeValue;
                break;
            case "Capacity":
                currentUpgrades = PlayerData.instance.energyCapBonus / (int)upgradeValue;
                break;
            case "Rate":
                currentUpgrades = PlayerData.instance.energyRateBonus / (int)upgradeValue;
                break;
            default:
                currentUpgrades = (int)(PlayerData.instance.GetStatUpgrade(objName, statName) / upgradeValue);
                break;
        }
        
        if (statName == "Health" && parentTransform != null)
        {
            originalSize = parentTransform.sizeDelta;
            parentTransform.sizeDelta *= 1f
                + upgradeValue / healthUnitPrefab.GetComponent<IDamageable>().GetHealth() * currentUpgrades;
        }
        SetBrightness();
    }

    public void ApplyUpgrade()
    {
        if (PlayerData.instance.upgradePoints > 0 && currentUpgrades < maxUpgrades)
        {
            PlayerData.instance.upgradePoints--;
            currentUpgrades++;
            AudioManager.instance.PlaySound(audioClip);

            switch (statName)
            {
                case "Income":
                    PlayerData.instance.incomeBonus += (int)upgradeValue;
                    break;
                case "Capacity":
                    PlayerData.instance.energyCapBonus += (int)upgradeValue;
                    break;
                case "Rate":
                    PlayerData.instance.energyRateBonus += (int)upgradeValue;
                    break;
                case "Health":
                    if (parentTransform != null)
                        parentTransform.sizeDelta = originalSize
                            * (1f + upgradeValue / healthUnitPrefab.GetComponent<IDamageable>().GetHealth() * currentUpgrades);
                    goto default;
                default:
                    PlayerData.instance.UpgradeStat(objName, statName, upgradeValue);
                    break;
            }

            SetBrightness();
        }
    }

    void SetBrightness()
    {
        // Decrease brightness of the button (currentUpgrades == maxUpgrades black)
        float brightnessFactor = 1f - ((float) currentUpgrades / maxUpgrades);
        SVGImage svgImage = GetComponent<SVGImage>();

        // Get the current color of the SVGImage
        Color currentColor = svgImage.color;

        // Adjust the brightness by multiplying the RGB values by the brightness factor
        Color adjustedColor = new Color(
            currentColor.r * brightnessFactor,
            currentColor.g * brightnessFactor,
            currentColor.b * brightnessFactor,
            currentColor.a // Preserve the alpha value
        );

        // Set the adjusted color back to the SVGImage
        svgImage.color = adjustedColor;
    }
}
