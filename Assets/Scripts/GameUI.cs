using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour {
    public Text deadDeer;
    public Text money;
    public GameManager gm;
    
    void Start() { gm = GameManager.Singleton(); }

    void Update() {
        deadDeer.text = "dead deer: " + (int)Inventory.Get("deer");
        money.text = "money: $" + (int)Inventory.Get("money");
        
        
        foreach (Upgrade upgrade in gm.upgrades) {
            upgrade.priceText.text = "$" + upgrade.cost.ToString();
            upgrade.ownedCountText.text = upgrade.ownedCount.ToString();
        }
    }
}
