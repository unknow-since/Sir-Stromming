
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class MICROWAVE : MonoBehaviour
{
    public TMP_Text interactionText;

    public float interactionDistance = 3f;
    public float cooldown = 2f;

    private float timer = 0f;
    private bool isOpen = false;
    private Transform player;

    public Animator MICROAnimator;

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

        if (player == null || MICROAnimator == null)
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
                MICROAnimator.ResetTrigger("ISCLOSED");
                MICROAnimator.SetTrigger("ISOPEN");

                isOpen = true;
                Debug.Log("Microwave opened");
            }
            else
            {
                MICROAnimator.ResetTrigger("ISOPEN");
                MICROAnimator.SetTrigger("ISCLOSED");

                isOpen = false;
                Debug.Log("Microwave closed");
            }

            timer = 0f;
        }
    }
}
