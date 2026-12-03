using UnityEngine;

public class Potion : Item
{
    public int heal;

    public override void Use()
    {
        Debug.Log(name + heal + "회복");

    }



}
