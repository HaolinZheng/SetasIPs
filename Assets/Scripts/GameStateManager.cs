using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using System;


public class GameStateManager : NetworkBehaviour
{
    // Singleton para acceder globalmente al gestor de estado del juego
    public static GameStateManager instance;


    // Estados posibles del juego
    public enum State { Menu, Game, Win, Lose }
    private State gameState; // Estado actual del juego
    private int connectedPlayers; // Número de jugadores conectados


    // Evento que notifica los cambios de estado del juego
    [Header("Events")]
    public static Action<State> onGameStateChanged;


    public void Awake()
    {
        // Configura el singleton o destruye si ya existe una instancia
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }


    // Configuración inicial cuando el objeto se "activa" en la red
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        // Suscribirse al evento del servidor
        NetworkManager.OnServerStarted += NetworkManager_OnServerStarted;
    }


    private void NetworkManager_OnServerStarted()
    {
        // Lógica que ocurre cuando el servidor comienza
        if (!IsServer) return;


        connectedPlayers++; // Cuenta el servidor como el primer jugador
       
        // Suscribir al evento de conexión de clientes
        NetworkManager.Singleton.OnClientConnectedCallback += Singleton_OnClientConnectedCallback;
    }
    
 private void Singleton_OnClientConnectedCallback(ulong clientId)
    {
		if (clientId == NetworkManager.ServerClientId)
            return;
        // Lógica cuando un cliente se conecta al servidor
        connectedPlayers++; // Incrementa la cuenta de jugadores conectados
       
        // Si hay al menos dos jugadores conectados
        if (connectedPlayers >= 2)
            StartGame(); // Inicia el juego
    }



    private void StartGame()
    {
        // Llama al método cliente para cambiar el estado del juego
        StartGameClientRpc();
    }


    [ClientRpc]
    private void StartGameClientRpc()
    {
        // Cambia el estado del juego y notifica a los suscriptores
        gameState = State.Game;
       
        // Dispara el evento si hay suscriptores
        onGameStateChanged?.Invoke(gameState);
    }


    void Start()
    {
        // Inicializa el estado del juego en el menú al iniciar
        gameState = State.Menu;
    }


    void Update()
    {
    }

    public override void OnDestroy() {
        base.OnDestroy();
        NetworkManager.OnServerStarted -= NetworkManager_OnServerStarted;
        NetworkManager.Singleton.OnClientConnectedCallback -= Singleton_OnClientConnectedCallback;
    }

     public void SetGameState(State st) {
        gameState = st;
        onGameStateChanged?.Invoke(st);
    }
}
