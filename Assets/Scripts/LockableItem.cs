using UnityEngine;

public class LockableItem : MonoBehaviour
{
    public GameObject tiedToObject;    // item from which to get the min level data

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (tiedToObject == null || PlayerData.instance.currentLevel < tiedToObject.GetComponent<Unit>().minLevel)
            gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
