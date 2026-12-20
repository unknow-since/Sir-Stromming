
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Cabinet : MonoBehaviour
{
    public TMP_Text interactionText;

    public float interactionDistance = 3f;
    public float cooldown = 2f;

    private float timer = 0f;
    private bool isOpen = false;
    private Transform player;

    public Animator cabinetAnimator;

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

        if (player == null || cabinetAnimator == null)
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
                cabinetAnimator.ResetTrigger("CloseCabinet");
                cabinetAnimator.SetTrigger("OpenCabinet");

                isOpen = true;
                Debug.Log("Cabinet opened");
            }
            else
            {
                cabinetAnimator.ResetTrigger("OpenCabinet");
                cabinetAnimator.SetTrigger("CloseCabinet");

                isOpen = false;
                Debug.Log("Cabinet closed");
            }

            timer = 0f;
        }
    }
}
