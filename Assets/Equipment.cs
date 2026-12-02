using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Equipment is character agnostic, both PC and NPC will have
public class Equipment : MonoBehaviour {

    //public Item weapon;
    //public Item helmet;
    //public Item chest;
    //public Item pants;

    //Locations
    //0: weapon
    //1: helmet
    //2: chest
    //3: leg
    public const int SlotCount = 4;

    // Can edit in inspector, this is a terrible method, need to improve
    public GameObject[] equips = new GameObject[SlotCount];
    public bool[] equipped;

	// awake is better than start because reasons
	void Awake () {
        if (equips == null || equips.Length != SlotCount)
        {
            System.Array.Resize(ref equips, SlotCount);
        }
        equipped = new bool[SlotCount];
        for(int i = 0; i < SlotCount; i++)
        {
            equipped[i] = equips[i] != null;
        }
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
