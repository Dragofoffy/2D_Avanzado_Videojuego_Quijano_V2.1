using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Referencias del Jugador")]
    [Tooltip("Arrastra aquí al jugador principal de la escena.")]
    public PlayerLife playerLife;

    [Header("Menús e Interfaces (Canvas)")]
    [Tooltip("El menú de Game Over / Pausa que se activará (UI_GameMenu).")]
    public GameObject uiGameMenu;

    [Tooltip("Lista de objetos de la interfaz que se VAN A OCULTAR al morir o pausar (ej. HeartsContainer).")]
    public List<GameObject> objetosUIaOcultar;

    private bool juegoTerminado = false;
    private bool menuActivoPorPausa = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // El menú de Game Over/Pausa debe iniciar apagado
        if (uiGameMenu != null) uiGameMenu.SetActive(false);

        // CORRECCIÓN: Nos aseguramos de que los corazones y la interfaz del juego 
        // inicien VISIBLES (true) al empezar la partida.
        foreach (GameObject obj in objetosUIaOcultar)
        {
            if (obj != null)
            {
                obj.SetActive(true); // <--- Cambiado a true para que no se oculte al inicio
            }
        }
    }

    void Update()
    {
        // 1. COMPROBACIÓN DE MUERTE (Si el jugador muere por daño)
        if (!juegoTerminado && playerLife != null && playerLife.IsDead)
        {
            ActivarMenuMuerte();
        }

        // 2. DETECCIÓN DE LA TECLA ESCAPE (Solo si el jugador sigue vivo)
        if (Input.GetKeyDown(KeyCode.Escape) && !juegoTerminado)
        {
            if (menuActivoPorPausa)
            {
                ContinuarJuego(); // Si estaba abierto, lo cierra
            }
            else
            {
                PausarJuegoPorTecla(); // Si estaba cerrado, lo abre
            }
        }
    }

    // --- LÓGICA CUANDO EL JUGADOR MUERE ---
    private void ActivarMenuMuerte()
    {
        juegoTerminado = true;
        Time.timeScale = 1f; // Mantenemos el tiempo corriendo para ver la animación de muerte

        if (uiGameMenu != null) uiGameMenu.SetActive(true);

        // Ocultamos el HeartsContainer y demás elementos de la lista
        foreach (GameObject obj in objetosUIaOcultar)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
    }

    // --- LÓGICA DE PAUSA POR TECLA ESC ---
    private void PausarJuegoPorTecla()
    {
        menuActivoPorPausa = true;

        if (uiGameMenu != null) uiGameMenu.SetActive(true);

        // Ocultamos la interfaz de juego mientras esté el menú de pausa en pantalla
        foreach (GameObject obj in objetosUIaOcultar)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }

        Time.timeScale = 0f; // Congelamos el mundo
        Debug.Log("[GAME MANAGER] Juego Pausado con ESC.");
    }

    // --- MÉTODOS PÚBLICOS PARA LOS BOTONES DEL CANVAS ---

    // Función para el botón "Continue" y para el segundo toque de ESC
    public void ContinuarJuego()
    {
        if (juegoTerminado) return;

        menuActivoPorPausa = false;
        if (uiGameMenu != null) uiGameMenu.SetActive(false);

        // Volvemos a encender el HeartsContainer y la interfaz al regresar al juego
        foreach (GameObject obj in objetosUIaOcultar)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }

        Time.timeScale = 1f; // Despausamos el mundo
        Debug.Log("[GAME MANAGER] Juego Reanudado.");
    }

    public void ReiniciarJuego()
    {
        Debug.Log("[GAME MANAGER] Reiniciando nivel...");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrAlMenu()
    {
        Debug.Log("[GAME MANAGER] Cargando menú principal...");
        Time.timeScale = 1f;
        SceneManager.LoadScene("Scenes/Menu");
    }
}