# Juego 2D en Unity

Materia: Lenguajes de Programación | Periodo: 2026-1 | Estado: Completado

## Equipo de trabajo

- [Saskia Brito](https://github.com/saskiabrito)
- [Allan Becerra](https://github.com/becerrallan)

## Capturas / Demo

![Vista principal](docs/screenshots/main.png)
![Gameplay en nivel](docs/screenshots/gameplay.png)

> [Repositorio oficial](https://github.com/saskiabrito/My-project-1)

## Funcionalidad

- [x] Movimiento 2D y físicas de entorno: Desplazamiento, salto, escaleras (`Ladder`), zonas de agua (`Water`) y cámara con seguimiento suave y límites (`CameraFollow2D`) [Commit](https://github.com/saskiabrito/My-project-1/commit/c3d16ed)
- [x] Sistema de salud, enemigos y objetos: Gestión de corazones con invulnerabilidad temporal (`Salud`), patrullaje de enemigos (`EnemyPatrol`), coleccionables (`Collectible`) y curación/daño (`ModificadorVida`) [Commit](https://github.com/saskiabrito/My-project-1/commit/109b935)
- [x] Flujo de partida y UI: Control centralizado en `GameManager` con puntaje, HUD de corazones, meta de nivel (`Meta`), audio 2D y pantallas de Victoria y Game Over [Commit](https://github.com/saskiabrito/My-project-1/commit/9762805)

## Tecnologías

`C#` | `Unity 6 (6000.6.10f1) / URP 2D / TextMeshPro` | `N/A (estado en memoria)` | `Git / GitHub`

## Ejecución

```bash
# Instrucciones paso a paso
git clone https://github.com/saskiabrito/My-project-1.git
cd My-project-1

# 1. Abrir la carpeta My-project-1 desde Unity Hub (Unity 6000.6.10f1)
# 2. Cargar la escena Assets/Scenes/SampleScene.unity
# 3. Presionar Play en el editor de Unity
```

## Métricas de Progreso

| Indicador | Valor |
| --- | --- |
| Commits totales | 5 |
| Issues/PRs fusionados | 0/0 |
| Cobertura de pruebas | N/A (pruebas manuales en editor Unity) |
| Última actualización | 2026-12-05 |

## Reflexión y Aprendizajes

- Habilidades desarrolladas: Programación orientada a componentes en C# para videojuegos 2D, manejo de colisiones y triggers (`OnTriggerEnter2D`, `OnCollisionEnter2D`), corrutinas para efectos visuales y control de animaciones.
- Qué funcionó bien: La modularización en scripts independientes (`PlayerMovement`, `Salud`, `EnemyPatrol`, `GameManager`) facilitó depurar errores de escena y ajustar físicas de escaleras y agua sin romper el resto del juego.
- Qué se podría mejorar: Desacoplar la comunicación entre `Salud`/`Collectible` y `GameManager` usando eventos de C# en lugar de llamadas directas al singleton, y añadir múltiples escenas o niveles.
- Conceptos clave aplicados de la materia: Programación orientada a objetos, programación dirigida por eventos del ciclo de vida de Unity (`Awake`, `Start`, `Update`, `FixedUpdate`) y corrutinas (`IEnumerator`).
