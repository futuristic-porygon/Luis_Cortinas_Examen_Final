using PlayFab;
using PlayFab.ClientModels;
using System;
using System.Threading.Tasks;
using UnityEngine;

public class PlayFabManager : MonoBehaviour
{

    [SerializeField] private GameObject createAccountPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    /// <summary>
    /// Esta antes iba en un boton del canvas
    /// </summary>
    
    public void RegisterUser()
    {
        var request = new RegisterPlayFabUserRequest();
        {
            //Username = "alan",
            //Password = "Psasword",
            //Email ="alanrdz19@gmail.com",

        }

        PlayFabClientAPI.RegisterPlayFabUser(request, OnRegisterUserSuccess, OnPlayFabError);
    }

    private void OnRegisterUserSuccess(RegisterPlayFabUserResult result)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Este es el metodo que pondremos en el boton
    /// 
    /// Se ejecutara de manera asincrona
    /// </summary>
    public async void RegisterUserInPlayFab()
    {
        try //intento / intentar
        {
            RegisterPlayFabUserResult result = await RegisterUserInPlayFabTask();

            createAccountPanel.SetActive (false);
        }
        catch(Exception error) //atrapar
        {
            Debug.LogException(error);
        }
    }

    private async Task <RegisterPlayFabUserResult> RegisterUserInPlayFabTask()
    {
        //Necesito una  TaskCompletionSource, para poder devolver tanto result como error en una sola variable
        TaskCompletionSource<RegisterPlayFabUserResult> taskResult= new TaskCompletionSource<RegisterPlayFabUserResult> (); //TaskCompletionSource es una variable donde guardamos el resultado de una Task

        var request = new RegisterPlayFabUserRequest()
        {
            Username = "alan",
            Password = "Psasword",
            Email = "alanrdz19@gmail.com",
        };
        //                                                  Ponemos un nombre
        //                               RegisterPlayFabUserResult Bob Esponja
        //                                                Una vez obtenido el resultado, lo
        //                                                mandamos a taskResult
        PlayFabClientAPI.RegisterPlayFabUser(request, result => taskResult.SetResult(result), error => taskResult.SetException(new Exception(error.ErrorMessage)));
        //public void ResultadoCrearCuenta(RegisterPlayFabUserResult pizza) => taskResultado.SetResult(result);
        //public void OnPlayFabError2(PlayFabError error) => taskResultado.SetException(new Exception(error.ErrorMessage));

        return await taskResult.Task;

    }



    public void OnResgisterUserSuccess(RegisterPlayFabUserResult result)
    {
        //Desactivar canvas
        //Escribir el nombre de el usuario en algun lado
    }

    public void Login()
    {
        var request = new LoginWithEmailAddressRequest()
        {
            Email = "alanrdz19@gmail.com",
            Password= "Password",
        };

    }

    public void OnLogInSuccess()
    {
        //Esta baneado?
        //Si si, hago un request
    }
   private void OnPlayFabError(PlayFabError error)
    {
        Debug.Log(error);
        
    }
}
