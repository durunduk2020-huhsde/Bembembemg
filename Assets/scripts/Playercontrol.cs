using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Playercontrol : MonoBehaviour
{
    public int speed;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
     speed = 20;
    transform.Translate(new Vector3(0, 0, 1) * Time.deltaTime* speed);
}
}
