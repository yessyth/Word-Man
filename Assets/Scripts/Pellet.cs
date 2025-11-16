using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Pellet : MonoBehaviour
{
    public int points = 10;

    // El método Eat ahora solo se encarga de la lógica del juego (puntaje, etc.)
    protected virtual void Eat()
    {
        GameManager.Instance.PelletEaten(this);
    }

    // OnTriggerEnter2D se encarga de la detección de colisión y el sonido.
    // Dentro de Pellet.cs

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            // CAMBIA ESTA SECCIÓN
            if (SoundManager.Instance != null)
            {
                // En lugar de PlayOneShot, llamamos a nuestra función específica.
                SoundManager.Instance.PlayWakaSound();
            }

            Eat();
        }
    }
}