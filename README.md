# Unidad 3 - Máquina de estados finita (FSM) y sistema Multi-Idle

Ampliación del proyecto trabajado en clase: https://github.com/guilnes/Muestra

Unity 6000.5.8f1, Input System, Cinemachine 3 y Animator.

## Controles

| Acción | Teclado | Control |
|---|---|---|
| Moverse | WASD | Stick izquierdo |
| Cámara | Mouse | Stick derecho |
| Saltar | Space | Botón sur |
| Correr | Left Shift | Presionar stick izquierdo |

## Qué agregué

- Los estados del jugador como clases `IState` en `Assets/Script/PlayerCharacter/State`.
- `PlayerMovement` crea los estados en `Awake()` y llama a `machine.Tick()` en `Update()`, usando el `StateMachine` visto en clase.
- En el `Enter()` y `Exit()` de cada estado se activan y desactivan los parámetros del Animator.
- En el Animator: Walking, Running, Jumping y Falling en el Base Layer, y el sub-state machine `IdleGrup` con 4 animaciones de Idle.
- Mientras el personaje está quieto cambia de Idle al azar cada 4 segundos, y sale de una vez al caminar o saltar.

## Estados

| Estado | Pasa a | Cuando |
|---|---|---|
| Idle | Walking / Jump / Falling | Hay movimiento, Space o ya no hay suelo |
| Walking | Idle / Running / Jump / Falling | Se suelta, se presiona Shift, Space o ya no hay suelo |
| Running | Idle / Walking / Jump / Falling | Se suelta, se deja Shift, Space o ya no hay suelo |
| Jump | Falling | El personaje empieza a bajar |
| Falling | Idle / Walking / Running | Toca el suelo |

## Animator

Base Layer

![Base Layer](capturas/6_animator_base.png)

IdleGrup

![IdleGrup](capturas/7_animator_idle.png)

## En el juego

| Idle | Walking | Running |
|---|---|---|
| ![Idle](capturas/1_idle.png) | ![Walking](capturas/2_walk.png) | ![Running](capturas/3_run.png) |

| Jump | Falling |
|---|---|
| ![Jump](capturas/4_jump.png) | ![Falling](capturas/5_falling.png) |
