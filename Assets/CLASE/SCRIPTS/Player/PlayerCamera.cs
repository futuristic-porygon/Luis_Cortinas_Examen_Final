using UnityEngine;
using Fusion;
using Fusion.Addons.SimpleKCC;
public class PlayerCamera : NetworkBehaviour
{
    [SerializeField] private SimpleKCC kcc;
    [SerializeField] private Camera cameraJugador;
    [SerializeField] private Transform cameraAndWeaponContainer;
    [SerializeField] private float minAngleY = -80f;
    [SerializeField] private float maxAngleY = 80f;
    [SerializeField] private GameObject playerVisualModel;

    [Networked] private float verticalRotation { get; set; }
    [Networked] private float horizontalRotation { get; set; }

    public override void Spawned()
    {
        bool isLocal = Object.HasInputAuthority;
        float spawnYaw = transform.eulerAngles.y;

        if (Object.HasStateAuthority)
        {
            horizontalRotation = spawnYaw;
            verticalRotation = 0f;

            if (kcc != null)
            {
                kcc.SetLookRotation(verticalRotation, horizontalRotation);
            }
        }

        if (isLocal && InputManager.Instance != null)
        {
            InputManager.Instance.SetRotation(spawnYaw, 0f);
            InputManager.Instance.SetCanLook(true);
        }

        if (cameraJugador != null)
        {
            cameraJugador.enabled = isLocal;
            AudioListener listener = cameraJugador.GetComponent<AudioListener>();
            if (listener != null) listener.enabled = isLocal;

            CameraController cameraController = cameraJugador.GetComponent<CameraController>();
            if (cameraController != null) cameraController.enabled = isLocal;
        }

        //Esta parte oculta al modelo del jugador, pero no el de los demas
        if (playerVisualModel != null)
        {
            if (isLocal)
            {
               SetLayerRecursively(playerVisualModel, LayerMask.NameToLayer("InvisibleToSelf"));
            }
            else
            {
                SetLayerRecursively(playerVisualModel, LayerMask.NameToLayer("Default"));
            }
        }
    }
    public override void Despawned(NetworkRunner runner, bool wasSubsequent)
    {
        if (Object.HasInputAuthority && InputManager.Instance != null)
        {
            InputManager.Instance.SetCanLook(false);
        }
    }

    private void SetLayerRecursively(GameObject obj, int newLayer)
    {
        if (obj == null) return;

        obj.layer = newLayer;

        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, newLayer);
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority) return;

        if (GetInput(out NetworkInfoData input))
        {
            horizontalRotation = input.mouseDeltaX;
            verticalRotation = Mathf.Clamp(input.mouseDeltaY, minAngleY, maxAngleY);

            if (kcc != null)
            {
                kcc.SetLookRotation(verticalRotation, horizontalRotation);
            }

        }
    }

    public override void Render()
    {
        if (Object.HasInputAuthority || cameraAndWeaponContainer == null) return;

        cameraAndWeaponContainer.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    public float ReadNetworkVerticalRotation()
    {
        if (Object == null || !Object.IsValid) return 0f;

        return verticalRotation;
    }

    public float ReadNetworkHorizontalRotation()
    {
        if (Object == null || !Object.IsValid) return 0f;

        return horizontalRotation;
    }
}
