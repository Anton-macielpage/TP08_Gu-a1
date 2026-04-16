using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculosPersonalizados : MonoBehaviour
{
     public float num1;
    public float num2;
    float resultadosuma;
    float resultadoresta;
    float resultadopor;
    float resultadodiv;
    // Start is called before the first frame update
    void Start()
    {
         resultadosuma = num1 + num2;
         resultadoresta = num1 - num2;
         resultadopor = num1 * num2;
         resultadodiv = num1 / num2;
         Debug.Log("el resultado de la suma es" + resultadosuma + ", el resultado de la resta es" + resultadoresta + ", el resultado de la multiplicacion es" + resultadopor + ", el resultado de la division es" + resultadodiv + ",entre" + num1 + ", y" + num2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
