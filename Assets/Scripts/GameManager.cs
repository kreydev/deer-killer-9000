using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public enum TimeOfDay {
    Morning = 0,
        Day = 1,
    Evening = 2,
      Night = 3
}

public class GameManager : MonoBehaviour {
    // publics
    public GameObject deerPrefab;
    public int hunterBase;
    public int deerBase;
    public GameObject[] shopPanelObjects;
    public AudioSource shopPanelAudio;
    public GameObject[] nonShopPanelObjects;
    public AudioSource nonShopPanelAudio;
    public Upgrade[] upgrades;
    public Material bgMaterial;
    public Texture2D[] backgrounds;
    public TimeOfDay timeOfDay;
    public float timeOfDayTimer;

    // deer parameters
    float spawnZ = 20;
    Vector2 spawnBounds = new(-28, 28);
    float deerSpawnTimer;
    float spawnDeerEvery = 2;
    bool shopOpen;

    // hunter things
    float hunterInterval = 5;
    float hunterShootTimer;

    void TimeOfDayUpdate() {
        timeOfDayTimer += Time.deltaTime;
        if (timeOfDayTimer >= 10) { // change this to like a minute and a half later
            timeOfDayTimer = 0;
            ++timeOfDay;
            if ((int)timeOfDay == 4) timeOfDay = 0;
            bgMaterial.mainTexture = backgrounds[(int)timeOfDay];
        }
    }
    
    void Start() {
        Inventory.Init();
    }
    
    void Update() {
        TimeOfDayUpdate();
        Inventory.Tick();
    
        // deer spawning
        if (deerSpawnTimer > spawnDeerEvery) {
            // spawn a deer in a random pos at the back line
            GameObject newDeer = Instantiate(deerPrefab);
            newDeer.transform.position = new Vector3(Random.Range(spawnBounds.x, spawnBounds.y), 2.5f, spawnZ);

            // reset timer so another deer can spawn
            deerSpawnTimer = 0;
        } else {
            deerSpawnTimer += Time.deltaTime;
        }

        // hunter shooting
        if (hunterShootTimer > hunterInterval && upgrades[0].ownedCount > 0) {
            Inventory.Delta("money", (int)Mathf.Round(hunterBase + hunterBase* upgrades[0].ownedCount/2 + upgrades[2].ownedCount * 2));
            hunterShootTimer = 0;
        } else {
            hunterShootTimer += (Time.deltaTime + (Time.deltaTime * upgrades[1].ownedCount/2));
        }

        // p to toggle shop
        if (Input.GetKeyDown(KeyCode.P)) ToggleShop();
    }

    public void MouseClick() {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100)) {
            GameObject goHit = hit.collider.gameObject;
            if (goHit.tag == "deer") {
                // deer was clicked
                Inventory.Delta("deer", 1);
                Destroy(goHit);
            }
        }
    }

    public static GameManager Singleton() {
        return FindObjectOfType<GameManager>();
    }

    public void ToggleShop() {
        shopOpen = !shopOpen;
        foreach (var spo in shopPanelObjects) {
            spo.SetActive(shopOpen);
        }
        foreach (var nspo in nonShopPanelObjects) {
            nspo.SetActive(!shopOpen);
        }
        if (shopOpen) {
            shopPanelAudio.Play();
            nonShopPanelAudio.Pause();
        } else {
            nonShopPanelAudio.Play();
            shopPanelAudio.Pause();
        }
    }

    public void SellDeer() {
        Inventory.Delta("money", (int)Inventory.Get("deer") * (deerBase + upgrades[3].ownedCount));
        Inventory.Clear("deer");
    }
    
    public void BuyUpgrade(int index) {
        if ((int)Inventory.Get("money") >= upgrades[index].cost) {
            Inventory.Delta("money", -upgrades[index].cost);
            upgrades[index].ownedCount++;
            if (upgrades[index].increaseType == PriceIncrease.add)
                upgrades[index].cost += (int)Mathf.Round(upgrades[index].priceMod);
            if (upgrades[index].increaseType == PriceIncrease.multiply)
                upgrades[index].cost = (int)Mathf.Round(upgrades[index].cost * upgrades[index].priceMod);
        }
    }
}

[System.Serializable] public class Upgrade {
    public string name;
    public int cost;
    public int ownedCount;
    public float priceMod;
    public PriceIncrease increaseType;
    public TMP_Text priceText;
    public TMP_Text ownedCountText;
}

public enum PriceIncrease { add, multiply };