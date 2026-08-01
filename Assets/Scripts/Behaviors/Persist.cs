using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Persist : MonoBehaviour
{
    public void Awake()
    {
        if (this == null)
        {
            
            DontDestroyOnLoad(this.gameObject); // Marca o objeto atual para não ser destruído entre cenas
        }
        else
        {
            Destroy(this.gameObject); // Destroi objetos duplicados
        }
    }
}
