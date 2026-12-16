
using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    public Vector3 targetPosition;
    public Vector3 targetRotation;
    public Vector3 startPosition;
    public Vector3 startRotation;

    public float interactionDistance = 3f;

    public float cooldown = 2f;
    private float timer = 0f;

    private bool isOpen = false;

    private Transform player;

    public Animator doorAnimator;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("No Player found!");
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (player == null || doorAnimator == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        if (distance <= interactionDistance &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame &&
            timer >= cooldown)
        {
            if (!isOpen)
            {
                doorAnimator.ResetTrigger("CloseDoor");
                doorAnimator.SetTrigger("OpenDoor");

                Debug.Log("Door opened");
                isOpen = true;
            }
            else
            {
                doorAnimator.ResetTrigger("OpenDoor");
                doorAnimator.SetTrigger("CloseDoor");

                Debug.Log("Door closed");
                isOpen = false;
            }

            timer = 0f;
        }
    }
}
