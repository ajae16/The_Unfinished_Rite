using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerSaveData {
    public string activePlayerPrefab;

    public int maxHealth;
    public int attackDamage;
    public float moveSpeed;
    public float jumpForce;
    public float climbSpeed;
    public float maxGas;
    public float gasDrainRate;

    public int goldCoins;
    public int silverCoins;
    public int copperCoins;

    public float positionX;
    public float positionY;
    public float positionZ;

    public List<string> saveScenes = new List<string>();

    public int saveSlotIndex;
    public string checkpointName;

    public List<string> itemIDs = new List<string>();
    public List<int> itemCounts = new List<int>();

    public int maxHealthUpgrades;
    public int maxGasUpgrades;
    public int attackDamageUpgrades;
    public int gasDrainRateUpgrades;
}
