using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 0;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    private Rigidbody rb;
    private int count; //cant set to zero since private
    private float movementX;
    private float movementY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>(); //adds rigidbody object directly from game
        count = 0;

        SetCountText(); //needs to be called after character collects a cube
        winTextObject.SetActive(false);
    }

    void OnMove(InputValue momentValue) //is of a InputValue data type
    {
        Vector2 movementVector = momentValue.Get<Vector2>(); //gets the vector 2 data from movement value

        movementX = movementVector.x;
        movementY = movementVector.y;

    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString(); //must be coded after count function declare
        //count needs to have as value to set URL text
        if(count >= 12)
        {
            winTextObject.SetActive(true);
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("PickUp")) //called every time gameobject touches the yellow cubes
        {
           other.gameObject.SetActive(false); //deactivates game object
           count++;

           SetCountText();
        }
            
    }
    private void OnCollisionEnter(Collision collision)
    {
   if (collision.gameObject.CompareTag("Enemy"))
    {
       // Destroy the current object
       Destroy(gameObject); 
       // Update the winText to display "You Lose!"
       winTextObject.gameObject.SetActive(true);
       winTextObject.GetComponent<TextMeshProUGUI>().text = "You got caught!\nTry again?";
    }
    }
}
