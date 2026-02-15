using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ApplePicker : MonoBehaviour
{
    [Header("Inscribed")]
    public GameObject basketPrefab;
    public int numBaskets = 4;
    public float basketBottomY = -14f;
    public float basketSpacingY = 2f;
    public List<GameObject> basketList;
    // Start is called before the first frame update
    void Start()
    {
        basketList = new List<GameObject>();
        for (int i = 0; i < numBaskets; i++)
        {
            GameObject tBasketGO = Instantiate<GameObject>(basketPrefab);
            Vector3 pos = Vector3.zero;
            pos.y = basketBottomY + (i * basketSpacingY);
            tBasketGO.transform.position = pos;
            basketList.Add(tBasketGO);
        }

    }

    public void AppleMissed()
    {
        GameObject[] appleArray = GameObject.FindGameObjectsWithTag("Apple");
        foreach (GameObject tGO in appleArray)
        {
            Destroy(tGO);
        }

        int basketIndex = basketList.Count - 1;
        GameObject tBasketGO = basketList[basketIndex];
        basketList.RemoveAt(basketIndex);
        Destroy(tBasketGO);

        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null && gm.isGameOver)
        {
            return;
        }

        if (basketList == null || basketList.Count == 0)
        {
            if (gm != null && !gm.isGameOver)
            {
                gm.GameOver();
            }
            
            return;
        }

        if (gm != null)
        {
            gm.currentRound++;

            if (gm.currentRound > gm.maxRounds)
            {
                gm.currentRound = gm.maxRounds;
            }

            gm.UpdateRoundText();
        }

        if (basketList.Count == 0 && gm != null)
        {
            gm.GameOver();
            return;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
