using UnityEngine;

public class ObstacleCarreRotation : MonoBehaviour
{
    public float vitesseRotation = 2.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Rotation des carrés
        transform.Rotate(0.0f, 0.0f, vitesseRotation * Time.deltaTime);
    }
}
