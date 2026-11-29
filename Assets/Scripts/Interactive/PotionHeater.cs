using System.Collections.Generic;
using UnityEngine;

public class PotionHeater : MonoBehaviour
{
    [SerializeField] private GameObject heaterLight;
    private readonly HashSet<Collider2D> potionContacts = new HashSet<Collider2D>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Potion"))
        {
            potionContacts.Add(other);
            UpdateLight();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        OnTriggerEnter2D(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Potion"))
        {
            potionContacts.Remove(other);
            UpdateLight();
        }
    }

    private void UpdateLight()
    {
        if (heaterLight != null)
        {
            bool isHeating = potionContacts.Count > 0;
            if (heaterLight.activeSelf != isHeating)
            {
                heaterLight.SetActive(isHeating);
            }
        }
    }

    private void OnDisable()
    {
        potionContacts.Clear();
        if (Application.isPlaying && gameObject.activeInHierarchy)
        {
            UpdateLight();
        }
    }
}
