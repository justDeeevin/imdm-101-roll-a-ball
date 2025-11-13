using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    float speed = 1;

    [SerializeField]
    TextMeshProUGUI countText;

    [SerializeField]
    GameObject winTextObject;

    Rigidbody rb;
    Vector3 movement;
    int count = 0;
    GameObject pickups;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        pickups = GameObject.Find("Pickups");
        if (pickups == null) Debug.LogError("Could not find Pickups object");
        UpdateCountText();
    }

    void OnMove(InputValue movementValue)
    {
        var input = movementValue.Get<Vector2>();
        movement.x = input.x;
        movement.z = input.y;
    }

    void FixedUpdate()
    {
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        var gj = other.gameObject;
        if (gj.CompareTag("Pickup"))
        {
            Destroy(gj);
            count++;
            UpdateCountText();
        }
    }

    void UpdateCountText()
    {
        countText.text = "Count: " + count.ToString();
        if (pickups.transform.childCount == 1) winTextObject.SetActive(true);
    }
}
