using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Actualiza el texto de la interfaz al tocar, agarrar y soltar el objeto.
[RequireComponent(typeof(XRGrabInteractable))]
public class InterfazAgarre : MonoBehaviour
{
    public TMP_Text texto;
    public string nombreObjeto = "Cacahuete";

    XRGrabInteractable interactuable;
    int agarres;

    void Awake()
    {
        interactuable = GetComponent<XRGrabInteractable>();
        Mostrar("sobre la mesa");
    }

    void OnEnable()
    {
        interactuable.hoverEntered.AddListener(AlTocar);
        interactuable.hoverExited.AddListener(AlDejarDeTocar);
        interactuable.selectEntered.AddListener(AlAgarrar);
        interactuable.selectExited.AddListener(AlSoltar);
    }

    void OnDisable()
    {
        interactuable.hoverEntered.RemoveListener(AlTocar);
        interactuable.hoverExited.RemoveListener(AlDejarDeTocar);
        interactuable.selectEntered.RemoveListener(AlAgarrar);
        interactuable.selectExited.RemoveListener(AlSoltar);
    }

    // Avisa de que la mano está lo bastante cerca para agarrarlo.
    void AlTocar(HoverEnterEventArgs args)
    {
        if (!interactuable.isSelected)
            Mostrar("mano encima, pulsa grip");
    }

    void AlDejarDeTocar(HoverExitEventArgs args)
    {
        if (!interactuable.isSelected && !interactuable.isHovered)
            Mostrar("mano fuera");
    }

    void AlAgarrar(SelectEnterEventArgs args)
    {
        agarres++;
        Mostrar("en la mano");
    }

    void AlSoltar(SelectExitEventArgs args) => Mostrar("soltado");

    void Mostrar(string estado)
    {
        if (texto != null)
            texto.text = $"{nombreObjeto}: {estado}\nAgarres: {agarres}";
    }
}
