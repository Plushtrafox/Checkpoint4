using UnityEngine;

public class AuraElectricidad : MonoBehaviour
{
    // Arrastra aquí el objeto "Aura" del personaje desde el Inspector
    public GameObject aura;

    private void OnTriggerEnter(Collider other)
    {
        // Verifica si el objeto que entró tiene la etiqueta "Player"
        if (other.CompareTag("Player"))
        {
            // Activa el aura
            aura.SetActive(true);

            // Destruye el objeto del poder
            Destroy(gameObject);
        }
    }
}
