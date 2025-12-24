using Farm.Utils;
using UnityEngine;

public class App : MonoBehaviour
{
    [SerializeField] private bool _enableFreeCamera = true;

    private void Start()
    {
        if (!_enableFreeCamera)
        {
            return;
        }

        var mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return;
        }

        if (mainCamera.GetComponent<FreeCameraController>() == null)
        {
            mainCamera.gameObject.AddComponent<FreeCameraController>();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}