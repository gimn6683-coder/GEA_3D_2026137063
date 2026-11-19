using UnityEngine;

public class LevelSystemScript : MonoBehaviour
{

    public int expPerKill = 35000; 
    public int killCount = 3;     

    [ContextMenu("레벨 계산")]
    void CalculateLevel()
    {
        int level = 1; 
        int exp = 0;   

        
        for (int i = 0; i < killCount; i++)
        {
            exp += expPerKill; 

            
            while (exp >= level * 10000)
            {
                int requiredExp = level * 10000; 
                exp -= requiredExp;            
                level++;                        

                
                Debug.Log($"레벨업! Lv {level} ({i + 1} 마리째)");
            }
        }

        
        Debug.Log($"최종 Lv {level}, 경험치 {exp} / {level * 10000}");
    }
}

    

