# Práctica: XR Interaction Toolkit y Meta XR

Proyecto de Unity 6000.6.5f1 (URP) con XR Interaction Toolkit 3.6.1, OpenXR y Meta XR SDK, probado con el Meta XR Simulator.

## Cómo abrirlo

1. Clona el repositorio.
2. En Unity Hub: **Add project from disk** y elige la carpeta clonada.
3. Abre [`SampleScene`](Assets/Scenes/SampleScene.unity), activa el Meta XR Simulator y pulsa **Play**.

## Enunciado

Agregar en la escena un cubo, una esfera y un objeto de la Asset Store sobre un plano, cada uno a una distancia diferente. El cubo y la esfera se seleccionan con un Ray Interactor y cambian de color. El objeto de la Asset Store se agarra con un Direct Interactor y actualiza la interfaz.

## Cómo se hizo

- Se eliminó la Main Camera y se añadió el **XR Origin (XR Rig)** de los Starter Assets.
- Cada objeto interactuable tiene `Collider`, `Rigidbody` y `XR Grab Interactable`.
- Las capas de interacción `Rayo` y `Directo` separan qué interactor puede coger cada objeto.

| Objeto | Distancia aproximada | Interactor | Respuesta |
|---|---|---|---|
| Cacahuete (sobre una mesa) | 0,5 m | Direct Interactor | Actualiza la interfaz |
| Esfera | 3 m | Ray Interactor | Cambia de color |
| Cubo | 6 m | Ray Interactor | Cambia de color |

| Script | Función |
|---|---|
| [`CambiarColorAlSeleccionar.cs`](Assets/Practica_XR/Scripts/CambiarColorAlSeleccionar.cs) | Cambia el color al seleccionar y lo restaura al soltar. |
| [`InterfazAgarre.cs`](Assets/Practica_XR/Scripts/InterfazAgarre.cs) | Muestra el estado del cacahuete y cuenta los agarres. |

## Controles del simulador

| Acción | Tecla |
|---|---|
| Moverse | W A S D |
| Subir / bajar | R / F |
| Agarrar (grip) | 4 |

## Demo

### Cubo y esfera con Ray Interactor

<img width="819" height="559" alt="xr-meta_1" src="https://github.com/user-attachments/assets/e9fa37d5-9f48-4cc6-90e6-9982757729bf" />

### Cacahuete con Direct Interactor

<img width="819" height="559" alt="xr-meta_2" src="https://github.com/user-attachments/assets/87fa0de2-028c-41d9-9688-e37b69f09569" />

## Recursos de terceros

El cacahuete es del paquete *Low Poly Fruits* de la Unity Asset Store y pertenece a su autor.
