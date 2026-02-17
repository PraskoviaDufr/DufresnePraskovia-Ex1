using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Valeurs réduites pour que ce ne soit pas trop rapide
    public float vitesseMin = 0.5f; 
    public float vitesseMax = 1.5f;
    
    private float vitesseActuelle;
    public float vitesseScale = 0.5f; // Pulsation 
    public float vitesseRotation = 50.0f; // Rotation

    private float decalagePulse;
    private float directionY;

    void Start()
    {
        // Initialisation de la position X aléatoire (évite les zones de départ/fin)
        float xAleatoire = Random.Range(-6.5f, 6.5f); 
        
        // Détermination de la direction (1 = monte, -1 = descend)
        if (Random.Range(0, 2) == 0) {
            directionY = -1.0f;
        } else {
            directionY = 1.0f;
        }

        // Apparition hors écran
        if (directionY == -1.0f) {
            transform.position = new Vector2(xAleatoire, 7.0f);
        } else {
            transform.position = new Vector2(xAleatoire, -7.0f);
        }

        // Attribution d'une vitesse aléatoire pour la variabilité
        vitesseActuelle = Random.Range(vitesseMin, vitesseMax);

        // Rotation initiale aléatoire et décalage des obstacles
        transform.eulerAngles = new Vector3(0, 0, Random.Range(0f, 360f));
        decalagePulse = Random.Range(0f, 10f);
    }

    void Update()
    {
        // Déplacement vertical des obstacles
        transform.position += new Vector3(0, directionY * vitesseActuelle * Time.deltaTime, 0);

        // Rotation autour de l'axe Z
        transform.Rotate(Vector3.forward * vitesseRotation * Time.deltaTime);

        // Pulse des obstacles
        float pulse = 2.5f + Mathf.Sin((Time.time + decalagePulse) * vitesseScale) * 0.5f;
        transform.localScale = new Vector2(pulse, pulse);

        // Reset de la position des obstacles
        if (transform.position.y < -7.5f || transform.position.y > 7.5f)
        {
            float xAleatoire = Random.Range(-6.5f, 6.5f);
            
            // Replacement vers le côté opposé
            if (directionY == -1.0f) {
                transform.position = new Vector2(xAleatoire, 7.5f);
            } else {
                transform.position = new Vector2(xAleatoire, -7.5f);
            }
            
            // Nouvelle vitesse pour le prochain passage
            vitesseActuelle = Random.Range(vitesseMin, vitesseMax);
        }
    }
}