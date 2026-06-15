using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    // Esta función detecta cuando algo entra en el "Trigger" del objeto
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Comprobamos si el objeto que tocó la manzana tiene la etiqueta "Player"
        if (collision.CompareTag("Player"))
        {
            // Opcional: Aquí podrías añadir lógica para sumar puntos
            // Debug.Log("¡Manzana recogida!");

            // Destruye el objeto que tiene este script (la manzana)
            Destroy(gameObject);
        }
    }
}