using UnityEngine;

public class DoorScript : MonoBehaviour
{
    public int hasKey = 0;
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if(hasKey == 3)
            {
                //El jugador tiene las 3 llaves
                Debug.Log("Door Opens");
            }
            else
            {
                int missingKeys = 3 - hasKey;
                //El jugador no tiene las llaves
                 Debug.Log ("Missing " + missingKeys + " keys");

            }
        }
    }
}
