using UnityEngine;

public class InheritPractice : MonoBehaviour
{
 
    [ContextMenu("상속 실습")]
    
     public void UseItems()
    {
        Potion a = new Potion();
        a.name = "빨간 물약";

        a.heal = 30;

        a.Use();
    }




}
