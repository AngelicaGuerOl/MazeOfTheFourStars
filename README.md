# Maze of the Four Stars 🦝⭐

## Descripción 📄
**Maze of the Four Stars** es un juego de exploración desarrollado en Unity. El objetivo principal es adentrarse en un laberinto, recolectar cuatro estrellas perdidas y entregárselas a un Mapache para completar la misión y obtener una recompensa total de **40 coins**.

### Dinámica del Juego
El jugador inicia frente a un NPC (Mapache). Al activar la misión, el tiempo corre y el jugador debe entrar al laberinto, buscar una estrella y regresarla al inicio. Este proceso se repite 4 veces.

> **Ayudas y Obstáculos:**
> * 🐭 **NPC Ratón (Oculto):** Si lo encuentras, te otorga **Turbo temporal y un Escudo** para moverte más rápido.
> * 🐶 **Perro Acompañante:** Te sigue cuando te acercas a él.
> * 🐕 **Perro Guardián:** Patrulla la zona donde se encuentra una de las estrellas, dificultando su recolección.

## Características Principales ✨
* 🌲 **Laberinto exploratorio** enfocado en la búsqueda de objetos.
* 🦝 **NPC Mapache** que gestiona el inicio y validación de la misión.
* ⚡ **Power-ups:** Turbo y escudo otorgados por el NPC Ratón oculto.
* 🐾 **IA de Perros:** Comportamientos de seguimiento y patrullaje (guardián).
* 💰 **Sistema de economía:** 10 coins por estrella (Total: 40 coins).
* 🎮 **Mecánica de entrega:** Las estrellas deben entregarse una por una.

## Controles 🎮

| Teclas | Acción |
| :---: | :--- |
| `W` `A` `S` `D` | Movimiento del jugador |

## Cómo Jugar 🕹️
1.  **Inicio:** Acércate al Mapache y presiona el botón para iniciar la misión.
2.  **Búsqueda:** Entra al laberinto y localiza la primera estrella.
3.  **Entrega:** Regresa con el Mapache para entregar la estrella y ganar tus primeros **10 coins**.
4.  **Repetición:** Repite el proceso hasta reunir las cuatro estrellas.
5.  **Estrategia:**
    * Busca al **Ratón** si necesitas velocidad extra.
    * Ten cuidado con el **Perro Guardián** que protege una de las estrellas.
6.  **Victoria:** Al entregar la cuarta estrella, la misión termina con **40 coins** acumulados.

## Tecnologías Utilizadas 🛠️
* **Engine:** Unity
* **Lenguaje:** C# (Scripts de gameplay e IA)
* **Componentes:** Sistema de UI y motor de físicas/colisiones de Unity.

## Estructura del Proyecto 📂
* `Scripts/` – Control del jugador, NPC mapache, NPC ratón, comportamiento de perros, lógica de estrellas, sistema de monedas y UI.
* `Prefabs/` – Jugador, estrellas, NPC mapache, NPC ratón, perros, objetos de misión.
* `Scenes/` – Escena principal del laberinto.
* `UI/` – Canvas de inicio, indicador de estrellas recolectadas, contador de tiempo y pantalla de finalización de misión.


## Requisitos 🛠️
* Unity 2021 o superior.
* S.O.: Windows, macOS o Linux.

## Cómo ejecutar el proyecto 🚀

1.  Clonar el repositorio:
    ```bash
    git clone https://github.com/AngelicaGuerOl/MazeOfTheFourStars.git
    ```
2.  Abrir **Unity Hub**.
3.  Dar clic en **Add** y seleccionar la carpeta del proyecto clonado.
4.  Abrir la escena principal dentro de la carpeta `Scenes`.
5.  Presionar el botón **Play**.

---

## 📹 Video demostrativo
Puedes ver cómo funciona el juego en el siguiente enlace:

👉 [Watch video on Google Drive](https://drive.google.com/file/d/1xRIey6uiKfipH9PkLM5k3Fwfd0R-krY_/view?usp=drive_link)

---

## Autor ✒️
**Developed by:** Angélica Guerrero Olvera
