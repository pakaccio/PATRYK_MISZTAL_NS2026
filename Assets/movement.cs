using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class movement : MonoBehaviour
{

    bool isFollowing = false;
    

    
    

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //float horizontal = Input.GetAxis("Horizontal");
        //float vertical = Input.GetAxis("Vertical");
        //transform.position = new Vector3(transform.position.x + horizontal * Time.deltaTime, transform.position.y + vertical * Time.deltaTime, transform.position.z);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            isFollowing = !isFollowing;
        }

        if (isFollowing == true)
        {
            Vector2 worldPos = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(worldPos.x, worldPos.y, transform.position.z);
        }
    
    }

    
    
   


}
