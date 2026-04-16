using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CALCULOS : MonoBehaviour
{
    public float num1;
    public float num2;
    float resultado;
    
    // Start is called before the first frame update
    void Start()
    {
        resultado = num1 + num2;
        Debug.Log(resultado);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
