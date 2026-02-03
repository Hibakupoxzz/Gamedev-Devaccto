using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSword : MonoBehaviour
{

    public int damage = 20;
    public string weaponName = "LightSword";

    public float range = 0123.123F;

    public string[] DialogueNPC; //ARRAY

    // Start is called before the first frame update
    void Start()
    {
        if (weaponName == "LightSword")
        {
            Debug.Log("Berhasil keganti cihuy");
        }

        else
        {
            Debug.Log("Salah nama euy");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Slashing();
        }

        else if (Input.GetMouseButtonDown(1))
        {
            Parrying();
        }

        else if (Input.GetKeyDown(KeyCode.E))
        {
            Inventory();
        }
    }

    void Slashing()
    {
        Debug.Log("Slash");
    }

    void Parrying()
    {
        Debug.Log("Parry");
    }

    void Inventory()
    {
        Debug.Log("Inventory terbuka");
    }
}
