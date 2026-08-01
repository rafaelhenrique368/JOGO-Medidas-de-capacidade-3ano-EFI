using System;
using UnityEngine;

public class API_Start : MonoBehaviour
{
    public string address;
    public string newAddress;
    public string token2;
    public float tamanho2;
    public string aulaId;
    public string conteudoID;
    public string access_token;
    
    public static API_Start instance;

    private void Start()
    {
        string url = Application.absoluteURL;
        // Parse the URL

       // Uri uri = new(url);

        // Extract values from the query parameters
        address = GetSubstringBetween(url, "api_address=", "&user");
        aulaId = GetSubstringBetween(url, "aula_id=", "&cont");
        token2 = GetSubstringBetween(url, "user_token=", "&origen");
        conteudoID = GetSubstringBetween(url, "conteudo_id=", "&api");
        newAddress = Uri.UnescapeDataString(address);
        newAddress += "game/response"; 

        PlayerPrefs.SetString("adress", address);
        PlayerPrefs.SetString("aulaId", aulaId);
        PlayerPrefs.SetString("tonken2", token2);
        PlayerPrefs.SetString("conteudoID", conteudoID);
        PlayerPrefs.SetString("newAddress", newAddress);


        // Further processing if needed
        Debug.Log("Address: " + address);
        Debug.Log("AulaId: " + aulaId);
        Debug.Log("Token2: " + token2);
        Debug.Log("ConteudoID: " + conteudoID);
        Debug.Log("Decoded Address: " + newAddress);

    }
    private string GetSubstringBetween(string source, string startMarker, string endMarker)
    {
        int startIndex = source.IndexOf(startMarker);
        int endIndex = source.IndexOf(endMarker, startIndex + startMarker.Length);

        if (startIndex != -1 && endIndex != -1)
        {
            return source.Substring(startIndex + startMarker.Length, endIndex - startIndex - startMarker.Length);
        }

        return null; // Adjust accordingly if you want to handle cases where markers are not found
    }
}

