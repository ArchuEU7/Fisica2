# Física – Entrega 2

Proyecto de Unity con un personaje en tercera persona que combina animación y física: locomoción, agarre a cornisas con IK, uso de una tablet, recoger objetos y ragdoll con opción de levantarse.

## Controles

| Acción | Tecla |
|---|---|
| Moverse | W A S D |
| Correr | Shift izquierdo |
| Saltar (mantener para saltar más alto) | Espacio |
| Moverse por la cornisa | A / D |
| Subir la cornisa | W o Espacio |
| Soltarse de la cornisa | S |
| Sacar / guardar la tablet | T |
| Recoger / soltar objeto | E |
| Activar ragdoll a mano (para probar) | R |
| Levantarse del ragdoll | F |
| Teletransportarse a lo alto de la torre | P |
| Volver al punto de inicio | O |

## Funcionalidades

### 1. Locomoción
`PlayerMovement.cs` mueve al personaje con un **CharacterController**, relativo a la cámara. Aplica la gravedad a mano y, en el suelo, fija `velocity.y` en -2 para mantener al personaje pegado.

El **salto es variable**: la velocidad inicial se calcula con `v = √(2·g·h)` para la altura máxima (1.5). Si sueltas Espacio antes, se recorta la subida y el salto se queda más bajo, hasta un mínimo de 0.5 con un toque. Solo se puede saltar en el suelo y desde el estado `Locomotion`. El Animator usa un **Blend Tree** (`Locomotion`) controlado por `Speed`, y los parámetros `Grounded`, `Jump` y `VerticalSpeed` para pasar a los estados de salto y caída.

### 2. Cornisas
- Cada cornisa es un trigger con la etiqueta `Ledge` y dos hijos, `Extremo_Izq` y `Extremo_Der`. `LedgeSetUp.cs` los coloca automáticamente en el borde superior del collider mientras editas.
- `LedgeClimb.cs` detecta la cornisa en el aire, coloca al personaje colgando, le deja moverse a los lados por el borde y sube con una corrutina en dos fases (subir y avanzar).
- Las manos se pegan al borde con **Animation Rigging**: un `Rig` con dos **Two Bone IK Constraint** (`IK_ManoIzquierda` e `IK_ManoDerecha`), cuyo peso sube y baja suavemente.

### 3. Tablet
`TabletController.cs` activa el Bool `Texting` del Animator al pulsar T y muestra la tablet, que va como hija de la mano derecha.

### 4. Recoger objetos
En la escena, el objeto que se puede recoger es el de **color rojo**. Para cogerlo, acércate a él y pulsa **E**.

`Recogible.cs` busca objetos de la capa `Recogible` cerca del personaje, lanza la animación `PickUp` y en el momento en que la mano toca el suelo los engancha a la mano. Volviendo a pulsar E se sueltan con física.

### 5. Ragdoll y levantarse
- El ragdoll se creó con el **Ragdoll Wizard** de Unity.
- `RagdollController.cs` apaga el Animator, el CharacterController, el movimiento y el RigBuilder y activa los Rigidbody de los huesos, pasándoles la velocidad con la que caía el personaje.
- **Ragdoll automático**: se activa solo cuando el personaje lleva más de 1 segundo seguido cayendo. No cuenta mientras está colgado de una cornisa, subiéndola o levantándose.
- La tecla R lo activa a mano para probarlo, con un impulso hacia atrás en la cadera.
- Con F el personaje se recoloca donde quedó la cadera, se orienta según la posición de la cabeza y reproduce la animación de levantarse (trigger `GetUp`).

### 6. Teletransporte
Sirve para **subir a la torre más alta de la escena y probar la caída con ragdoll** sin tener que escalar cada vez.

- `Teletransporte.cs` va en el Player. Con la tecla **P** lleva al personaje a un objeto vacío, `Destino_Torre`, colocado en lo alto de la torre, copiando su posición y rotación.
- **Cómo teletransportarse:**
  1. Desde cualquier punto de la escena, pulsa **P**. El personaje aparece al instante en lo alto de la torre.
  2. Camina hasta el borde y déjate caer.
  3. Cuando caiga al suelo en ragdoll, pulsa **F** para levantarte.
  4. Pulsa **O** para volver al punto de inicio, o **P** para subir otra vez.
- Desde arriba, el personaje se deja caer por el borde. Al pasar más de 1 s bajando, el ragdoll se activa solo (ver apartado de Ragdoll), y con **F** se levanta.
- Para mover al personaje, apaga el CharacterController un instante (si no, este pisaría la nueva posición). No hace nada mientras está en ragdoll.

### Cámara
`ThirdPersonCamera.cs` orbita alrededor del jugador con el ratón, tiene zoom, sigue al personaje con suavizado y se acerca si hay una pared en medio.

## Estructura

```
Assets/
├── Scenes/SampleScene.unity
├── Personaje/                 # Modelo de Mixamo y su Animator (AnimatorC.controller)
└── Scripts/
    ├── PlayerMovement.cs
    ├── ThirdPersonCamera.cs
    ├── LedgeClimb.cs
    ├── LedgeSetUp.cs
    ├── TabletController.cs
    ├── Recogible.cs
    ├── RagdollController.cs
    └── Teletransporte.cs
```

## Problemas conocidos

- Al activar el ragdoll, parte del cuerpo se hunde en el suelo.

## Créditos

- Personaje y animaciones: [Mixamo](https://www.mixamo.com/)
- Autor: Carlos Alejandro Archundia Alva
