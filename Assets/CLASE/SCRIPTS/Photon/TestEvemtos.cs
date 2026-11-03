using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TestEvemtos : MonoBehaviour
{
    public static event Action eventoDePrueba;

    private Action Metodo;
    public PhotonManager photonM;

    private void Awake()
    {
        photonM = FindObjectOfType<PhotonManager>();
    }

    //Esto se manda a llamar cuando se prende el script
    private void OnEnable()
    {
        eventoDePrueba+= Metodo1; //Al hecho de agregar un metodo a un evento se le conoce como suscripcion
        eventoDePrueba += photonM.Metodo2;
    }

    // Este se manda a llamar cuando se apaga el script
    private void OnDisable()
    {
        eventoDePrueba -= Metodo1;
    }

    private void Start()
    {
        Metodo = Metodo1; //Lo que esta pasando no es que mi accion triggerea el Metodo1, sino que copia su comportamiento
        Metodo1();
    }

    private void Update()
    {
        if (InputManager.Instance.IsShootPressed())
        {
            eventoDePrueba?.Invoke();
        }
   
    }
    private void Metodo1()
    {
        Debug.Log("HolaMundo!");
       //eventoDePrueba -= photon.Metodo2;
    }

}