using System.Threading;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class SpawnTimer : MonoBehaviour
{
    public float interval = 2f;
    float timer = 0f;
    int count = 0;

    void Update()
    {
       timer += Time.deltaTime;
       

    }







}
