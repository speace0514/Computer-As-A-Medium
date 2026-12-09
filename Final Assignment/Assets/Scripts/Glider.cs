using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Glider : MonoBehaviour
{

    public bool goingUp;
    public float speed;

    private GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        speed *= Random.Range(.8f, 1.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if (goingUp)
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);
        } 
        else if (goingUp == false)
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime);
        }

        if (transform.position.y >= gameManager.verticalScreenSize * 1.25f || transform.position.y <= -gameManager.verticalScreenSize * 1.25f)
        {
            if (this.gameObject.tag == "Enemy" && GameObject.Find("Player(Clone)") != null)
            {
                GameObject.Find("Player(Clone)").GetComponent<PlayerController>().LoseALife();
                gameManager.PlaySound(2);
            }
            Destroy(this.gameObject);
        }
    }
}
