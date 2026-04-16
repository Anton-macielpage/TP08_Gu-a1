using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    int num = 1;
    float dec = 0.002f;
    string pal = "Hola mundo";
    bool tru = true;

    // Start is called before the first frame update
    void Start()
    {
       Debug.Log(num);
       Debug.Log(dec);
       Debug.Log(pal);
       Debug.Log(tru);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
