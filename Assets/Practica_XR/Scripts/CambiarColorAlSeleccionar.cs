using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Cambia el color del objeto mientras está seleccionado y lo restaura al soltarlo.
[RequireComponent(typeof(XRBaseInteractable))]
public class CambiarColorAlSeleccionar : MonoBehaviour
{
    public Color colorSeleccionado = Color.yellow;

    XRBaseInteractable interactuable;
    Material material;
    Color colorOriginal;

    void Awake()
    {
        interactuable = GetComponent<XRBaseInteractable>();
        material = GetComponent<Renderer>().material;
        colorOriginal = material.color;
    }

    void OnEnable()
    {
        interactuable.selectEntered.AddListener(AlSeleccionar);
        interactuable.selectExited.AddListener(AlSoltar);
    }

    void OnDisable()
    {
        interactuable.selectEntered.RemoveListener(AlSeleccionar);
        interactuable.selectExited.RemoveListener(AlSoltar);
    }

    void AlSeleccionar(SelectEnterEventArgs args) => material.color = colorSeleccionado;

    void AlSoltar(SelectExitEventArgs args) => material.color = colorOriginal;
}
