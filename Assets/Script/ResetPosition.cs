using UnityEngine;

public class ResetPosition : MonoBehaviour
{
    private Vector2 startPosition;

    void Start()
    {
        // Guardamos la posición original al iniciar el juego
        startPosition = transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si el jugador toca la piedra
        if (collision.CompareTag("Player"))
        {
            // Movemos la piedra de vuelta a su posición original
            transform.position = startPosition;
        }
    }
}