
using UnityEngine;
using UnityEngine.InputSystem;

public class wardrobeDoor : MonoBehaviour
{
    public float interactionDistance = 3f;
    public float cooldown = 2f;

    private float timer = 0f;
    private bool isOpen = false;
    private Transform player;

    public Animator doorAnimator;

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
        else
            Debug.LogError("No Player found!");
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

                isOpen = true;
                Debug.Log("Door opened");
            }
            else
            {
                doorAnimator.ResetTrigger("OpenDoor");
                doorAnimator.SetTrigger("CloseDoor");

                isOpen = false;
                Debug.Log("Door closed");
            }

            timer = 0f;
        }
    }
}
