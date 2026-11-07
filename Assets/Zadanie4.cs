using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zadanie4 : MonoBehaviour
{
    public Gradient gradient;
    public List<GameObject> obiekty;

    // Start is called before the first frame update
    void Start()
    {

    }



    public void Square(SpriteRenderer sprite)
    {
        sprite.color = gradient.Evaluate(sprite.gameObject.transform.position.y / 30);
        
    }

    public void Cube(Transform tran)
    {
        tran.rotation = Quaternion.Euler((tran.position.x / 10) * 360, 0,0);
        
    }


    // Update is called once per frame
    void Update()
    {
        foreach (GameObject go in obiekty)
        {
            if (go.GetComponent<SpriteRenderer>())
            {
                Square(go.GetComponent<SpriteRenderer>());
            }
            else if (go.GetComponent<MeshRenderer>())
            {
                Cube(go.transform);
            }
        }
    }
}
