using Unity.VisualScripting;
using UnityEngine;

public class Pisado:MonoBehaviour
{
    public GameObject caja;
    public GameObject particulas;

    void Start()
    {
       
    }

    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag=="Destructible")
        {
            Instantiate(particulas,transform.position,transform.rotation);
            Destroy(caja);
        }
    }
}



