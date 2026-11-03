using UnityEngine;

/// <summary>
/// Nombre de la Partida
/// Nombre d eBots para un modo de practica
/// Codigo de activacion para bomba
/// Codigo para desbloquear puertas
/// </summary>
public class GenericFunctions : MonoBehaviour
{
    public static string RandomName(int nameLength) //5
    {
        string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";// De aqui nos sacamos todos los caracteres que queremos para 
        string nombre = "";
        for(int i = 0;i<nameLength; i++)
        {
            int index = Random.Range(0,caracteres.Length);
            nombre +=caracteres[index];
        }
        return nombre;
    }
}
