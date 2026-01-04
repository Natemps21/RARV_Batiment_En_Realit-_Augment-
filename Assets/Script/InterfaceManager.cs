using UnityEngine;

public class InterfaceManager : MonoBehaviour
{
    // --- NOUVEAU : La référence vers ton menu ---
    // (Tu devras glisser 'Panel_Etages' ici dans l'Inspector)
    [Header("Glisse ici ton objet Panel_Etages")]
    public GameObject menuEtagesUI; 

    // --- NOUVEAU : Le cerveau automatique ---
    // Cette fonction tourne en boucle (60 fois par seconde)
    void Update()
    {
        // On cherche s'il y a un bâtiment vivant dans la scène
        BuildingManager batiment = FindObjectOfType<BuildingManager>();

        // CAS 1 : Un bâtiment est là, mais le menu est éteint -> ON L'ALLUME
        if (batiment != null && menuEtagesUI.activeSelf == false)
        {
            menuEtagesUI.SetActive(true);
        }
        // CAS 2 : Pas de bâtiment, mais le menu est encore là -> ON L'ÉTEINT
        else if (batiment == null && menuEtagesUI.activeSelf == true)
        {
            menuEtagesUI.SetActive(false);
        }
    }

    // --- TON ANCIEN CODE (Avec tes Debug Logs) ---

    // --- BOUTON VUE GLOBALE ---
    public void Click_VueGlobale()
    {
        Debug.Log(">>> [UI] Clic sur 'Vue Globale'");

        // On cherche le script dans la scène
        BuildingManager batiment = FindObjectOfType<BuildingManager>();

        if (batiment != null)
        {
            Debug.Log($"<color=green>[UI] SUCCÈS : Bâtiment trouvé sur l'objet '{batiment.gameObject.name}'. Envoi de l'ordre...</color>");
            batiment.AfficherToutLeBatiment();
        }
        else
        {
            Debug.LogError("<color=red>[UI] ERREUR CRITIQUE : Aucun 'BuildingManager' trouvé dans la scène ! Le bâtiment est-il bien apparu ?</color>");
        }
    }

    // --- BOUTONS ÉTAGES ---
    public void Click_ChoixEtage(int numeroEtage)
    {
        Debug.Log($">>> [UI] Clic sur bouton Etage n° {numeroEtage}");

        // On cherche le script
        BuildingManager batiment = FindObjectOfType<BuildingManager>();

        if (batiment != null)
        {
            Debug.Log($"<color=green>[UI] SUCCÈS : Bâtiment trouvé sur '{batiment.gameObject.name}'. Demande d'affichage étage {numeroEtage}.</color>");
            
            // J'ajoute une sécurité ici pour voir si le problème vient de l'autre script
            if(batiment.etages == null || batiment.etages.Count == 0)
            {
                Debug.LogError("<color=red>[UI] ATTENTION : Le BuildingManager a été trouvé, mais sa LISTE D'ÉTAGES EST VIDE ! (Vérifie le Prefab)</color>");
            }

            batiment.AfficherUniquementEtage(numeroEtage);
        }
        else
        {
            Debug.LogError("<color=red>[UI] ERREUR CRITIQUE : Aucun 'BuildingManager' trouvé ! (L'objet est peut-être détruit ou pas encore spawn)</color>");
        }
    }
}