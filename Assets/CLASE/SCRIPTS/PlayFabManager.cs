
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;


public class PlayFabManager : MonoBehaviour
{
    [SerializeField] private GameObject createAccountPanel;
    [SerializeField] private GameObject loginPanel;

    [SerializeField] private TMP_InputField registerEmail;
    [SerializeField] private TMP_InputField registerUsername;
    [SerializeField] private TMP_InputField registerPassword;

    [SerializeField] private TMP_InputField loginEmail;
    [SerializeField] private TMP_InputField loginPassword;

    [SerializeField] private Image playerAvatarImage;
    [SerializeField] private TMP_Text nicknameText;
    [SerializeField] private TMP_Text winsText;
    [SerializeField] private TMP_Text defeatsText;
    public void OpenCreateAccountPanel()
    {
        loginPanel.SetActive(false);
        createAccountPanel.SetActive(true);
    }

    public void OpenLoginPanel()
    {
        createAccountPanel.SetActive(false);
        loginPanel.SetActive(true);
    }

    /// <summary>
    /// Esta antes iba en un boton del canvas
    /// </summary>

    public void RegisterUser()
    {
        var request = new RegisterPlayFabUserRequest()
        {
            Username = registerUsername.text,
            Password = registerPassword.text,
            Email = registerEmail.text
        };

        PlayFabClientAPI.RegisterPlayFabUser(request, OnRegisterUserSuccess, OnPlayFabError);
    }

    private void OnRegisterUserSuccess(RegisterPlayFabUserResult result)
    {
        Debug.Log("Cuenta creada sin probleminis.: " + result.PlayFabId);
    }

    /// <summary>
    /// Este es el metodo que pondremos en el boton
    /// 
    /// Se ejecutara de manera asincrona
    /// </summary>
    public async void RegisterUserInPlayFab()
    {
        try
        {
            RegisterPlayFabUserResult result = await RegisterUserInPlayFabTask();

            Debug.Log("Cuenta de Genshin creada exitosamente: " + result.PlayFabId);

            ExecuteCloudScriptResult uploadResult = await UploadPlayerDataTask(registerUsername.text);

            Debug.Log("Datos iniciales guardados: " + uploadResult.FunctionResult);
        }
        catch (Exception error)
        {
            Debug.LogException(error);
        }
    }

    private async Task<RegisterPlayFabUserResult> RegisterUserInPlayFabTask()
    {
        TaskCompletionSource<RegisterPlayFabUserResult> taskResult = new TaskCompletionSource<RegisterPlayFabUserResult>();

        var request = new RegisterPlayFabUserRequest()
        {
            Username = registerUsername.text,
            Password = registerPassword.text,
            Email = registerEmail.text
        };

        PlayFabClientAPI.RegisterPlayFabUser(
            request,
            result => taskResult.SetResult(result),
            error => taskResult.SetException(new Exception(error.ErrorMessage))
        );

        return await taskResult.Task;
    }

    public async void LoginUserInPlayFab()
    {
        try
        {
            LoginResult result = await LoginUserInPlayFabTask();

            Debug.Log("Estoy dentro. " + result.PlayFabId);

            loginPanel.SetActive(false);

            await GetPlayerStatsTask();
        }
        catch (Exception error)
        {
            Debug.LogException(error);
        }
    }

    public async Task<ExecuteCloudScriptResult> GetPlayerStatsTask()
    {
        var taskSource = new TaskCompletionSource<ExecuteCloudScriptResult>();

        var request = new ExecuteCloudScriptRequest()
        {
            FunctionName = "getPlayerStats",
            RevisionSelection = CloudScriptRevisionOption.Live
        };

        PlayFabClientAPI.ExecuteCloudScript(
            request,
            resultCallback => taskSource.SetResult(resultCallback),
            errorCallback => taskSource.SetException(new Exception(errorCallback.ErrorMessage))
        );

        ExecuteCloudScriptResult result = await taskSource.Task;
        Debug.Log("CloudScript FunctionResult: " + result.FunctionResult);

        if (result.Error != null)
        {
            Debug.LogError("CloudScript Error: " + result.Error.Message);
            return result;
        }

        var json = PlayFabSimpleJson.DeserializeObject(
            result.FunctionResult.ToString()
        ) as JsonObject;

        string nickname = Convert.ToString(json["nickname"]);

        nicknameText.text = nickname;
        winsText.text = "Wins: " + Convert.ToString(json["wins"]);
        defeatsText.text = "Defeats: " + Convert.ToString(json["defeats"]);

        string avatarUrl = Convert.ToString(json["playerAvatar"]);
        Debug.Log("Avatar recibido desde PlayFab: " + avatarUrl);

        if (!avatarUrl.StartsWith("https://"))
        {
            await UploadPlayerDataTask(nickname);
            avatarUrl = "https://i.imgur.com/toXmuST.png";
        }

        StartCoroutine(DownloadPlayerAvatar(avatarUrl));

        return result;
    }

    private async Task<LoginResult> LoginUserInPlayFabTask()
    {
        TaskCompletionSource<LoginResult> taskResult = new TaskCompletionSource<LoginResult>();

        var request = new LoginWithEmailAddressRequest()
        {
            Email = loginEmail.text,
            Password = loginPassword.text
        };

        PlayFabClientAPI.LoginWithEmailAddress(
            request,
            result => taskResult.SetResult(result),
            error => taskResult.SetException(new Exception(error.ErrorMessage))
        );

        return await taskResult.Task;
    }

    public void OnResgisterUserSuccess(RegisterPlayFabUserResult result)
    {
        Debug.Log("Registrado en el SAT.");
    }

    public void OnLogInSuccess(LoginResult result)
    {
        Debug.Log("Mi loco dele pa dentro");
    }

    private void OnPlayFabError(PlayFabError error)
    {
        Debug.Log(error);
    }

    public async Task<UpdatePlayerStatisticsResult> PostPlayerStatsTask()
    {
        var taskSource = new TaskCompletionSource<UpdatePlayerStatisticsResult>();

        UpdatePlayerStatisticsRequest request = new UpdatePlayerStatisticsRequest()
        {
            Statistics = new List<StatisticUpdate>()
            {
                new StatisticUpdate{StatisticName = "Score", Value = 25}
            }
        };

        PlayFabClientAPI.UpdatePlayerStatistics(request,
            resultCallback => taskSource.SetResult(resultCallback),
            errorCallback => taskSource.SetException(new Exception(errorCallback.ErrorMessage)));

        return await taskSource.Task;
    }

    [ContextMenu("Hola Mundo")]
    public async void HolaMundo()
    {
        try
        {
            var helloWorkTask = await CallHelloWorldTask();

            //Lo que nosotros recibimos en FunctionResult es un json
            var json = PlayFabSimpleJson.DeserializeObject(
                helloWorkTask.FunctionResult.ToString()
            ) as JsonObject;

            Debug.Log(json["messageValue"]);
        }
        catch (Exception error)
        {
            Debug.Log(error);
        }
    }

    //Hay 2 ExecuteCloudScriptResult, el que debemos usar es el de la libreria ClientModels

    public async Task<ExecuteCloudScriptResult> CallHelloWorldTask()
    {
        var taskSource = new TaskCompletionSource<ExecuteCloudScriptResult>();

        var request = new ExecuteCloudScriptRequest()
        {
            FunctionName = "helloWorld",
            RevisionSelection = CloudScriptRevisionOption.Live,

            FunctionParameter = new Dictionary<string, object>()
        {
            { "saludo", "ohayougozaimasu" },
            { "pi", 3.1416 },
            { "verdadOReto", true }
        }
        };


        PlayFabClientAPI.ExecuteCloudScript(
            request,
            resultCallback => taskSource.SetResult(resultCallback),
            errorCallback => taskSource.SetException(new Exception(errorCallback.ErrorMessage))
        );

        return await taskSource.Task;
    }

    //Para guardar los datos en PlayFab usando CloudScript
    [ContextMenu("Upload Player Data")]
    public async void UploadPlayerData()
    {
        try
        {
            var uploadPlayerDataTask = await UploadPlayerDataTask();

            Debug.Log(uploadPlayerDataTask.FunctionResult);
        }
        catch (Exception error)
        {
            Debug.Log(error);
        }
    }

    public Task<ExecuteCloudScriptResult> UploadPlayerDataTask()
    {
        return UploadPlayerDataTask("Porygon");
    }

    public async Task<ExecuteCloudScriptResult> UploadPlayerDataTask(string username)
    {
        var taskSource = new TaskCompletionSource<ExecuteCloudScriptResult>();

        var request = new ExecuteCloudScriptRequest()
        {
            FunctionName = "uploadPlayerData",
            RevisionSelection = CloudScriptRevisionOption.Live,

            FunctionParameter = new Dictionary<string, object>()
        {
            { "username", username },
            { "playerURL", "https://miweb.com/player" },
            { "playerAvatar", "https://i.imgur.com/toXmuST.png" }
        }
        };

        PlayFabClientAPI.ExecuteCloudScript(
            request,
            resultCallback => taskSource.SetResult(resultCallback),
            errorCallback => taskSource.SetException(new Exception(errorCallback.ErrorMessage))
        );

        return await taskSource.Task;
    }

    private IEnumerator DownloadPlayerAvatar(string avatarUrl)
    {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(avatarUrl))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Texture2D texture = DownloadHandlerTexture.GetContent(request);
                Sprite avatarSprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );

                playerAvatarImage.sprite = avatarSprite;
            }
            else
            {
                Debug.LogError("Error al descargar el avatar: " + request.error);
                Debug.LogError("Response Code: " + request.responseCode);
                Debug.LogError("URL: " + request.url);
                Debug.LogError("Response: " + request.downloadHandler.text);
            }
        }
    }
    public async void RecordMatchResult(bool won)
    {
        Debug.Log("RecordMatchResult ejecutado. Resultado: " + (won ? "Win" : "Defeat"));
        try
        {
            var taskSource = new TaskCompletionSource<ExecuteCloudScriptResult>();

            var request = new ExecuteCloudScriptRequest()
            {
                FunctionName = "recordMatchResult",
                RevisionSelection = CloudScriptRevisionOption.Live,
                FunctionParameter = new Dictionary<string, object>()
            {
                { "result", won ? "Win" : "Defeat" }
            }
            };

            PlayFabClientAPI.ExecuteCloudScript(
                request,
                resultCallback => taskSource.SetResult(resultCallback),
                errorCallback => taskSource.SetException(new Exception(errorCallback.ErrorMessage))
            );

            ExecuteCloudScriptResult result = await taskSource.Task;
            Debug.Log("Respuesta recibida de CloudScript: " + result.FunctionResult);

            if (result.Error != null)
            {
                Debug.LogError("CloudScript Error: " + result.Error.Message);
                return;
            }

            var json = PlayFabSimpleJson.DeserializeObject(
                result.FunctionResult.ToString()
            ) as JsonObject;

            if (!Convert.ToBoolean(json["success"]))
            {
                Debug.LogError("No se pudo registrar el resultado.");
                return;
            }

            winsText.text = "Wins: " + Convert.ToString(json["wins"]);
            defeatsText.text = "Defeats: " + Convert.ToString(json["defeats"]);
            Debug.Log("Estadísticas actualizadas. Wins: " + json["wins"] + " Defeats: " + json["defeats"]);

            Debug.Log("Resultado registrado correctamente en PlayFab.");
        }
        catch (Exception error)
        {
            Debug.LogException(error);
        }
    }
}




