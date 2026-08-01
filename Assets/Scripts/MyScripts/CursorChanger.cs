using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorChanger : MonoBehaviour
{
    
    public Texture2D cursorTextureOnButton; // O cursor que você deseja quando o cursor estiver sobre o botão.

    void Update()
    {
        //Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //RaycastHit hit;

        //// Verifica se há uma colisão com o objeto desejado.
        //if (Physics.Raycast(ray, out hit, Mathf.Infinity))
        //{
           
        //    if (hit.collider.CompareTag("Button")) // Substitua "Button" pela tag do objeto com o qual o cursor deve colidir.
        //    {
        //        Debug.Log("FOIII");
                Cursor.SetCursor(cursorTextureOnButton, Vector2.zero, CursorMode.Auto);
        //        return;
        //    }
        //}
        //else
        //{
        //    Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        //}

        // Se não houver colisão com o objeto desejado, retorne ao cursor padrão.
       
    }
}
