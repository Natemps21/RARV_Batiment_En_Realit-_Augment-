using UnityEngine;
using System.Collections.Generic;

public class BuildingManager : MonoBehaviour
{
    public List<GameObject> etages; 

    public void AfficherToutLeBatiment()
    {
        Debug.Log("[BATIMENT] Ordre reçu : Afficher TOUT.");
        foreach (GameObject etage in etages)
        {
            if(etage != null) etage.SetActive(true);
        }
    }

    public void AfficherUniquementEtage(int indexEtage)
    {
        Debug.Log($"[BATIMENT] Ordre reçu : Afficher étage index {indexEtage}.");

        // Sécurité anti-crash
        if (indexEtage < 0 || indexEtage >= etages.Count)
        {
            Debug.LogError($"[BATIMENT] ERREUR : Tu demandes l'étage {indexEtage} mais la liste ne contient que {etages.Count} éléments !");
            return;
        }

        for (int i = 0; i < etages.Count; i++)
        {
            if (etages[i] != null)
            {
                if (i == indexEtage) etages[i].SetActive(true);
                else etages[i].SetActive(false);
            }
        }
    }
}