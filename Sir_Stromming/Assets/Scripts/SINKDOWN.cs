
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class SINKDOWN : MonoBehaviour
{
    public TMP_Text interactionText;

    public float interactionDistance = 3f;
    public float cooldown = 2f;

    private float timer = 0f;
    private bool isOpen = false;
    private Transform player;

    public Animator SINKCAnimator;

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

        if (player == null || SINKCAnimator == null)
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
                SINKCAnimator.ResetTrigger("ISCLOSED");
                SINKCAnimator.SetTrigger("ISOPEN");

                isOpen = true;
                Debug.Log("Curtains opened");
            }
            else
            {
                SINKCAnimator.ResetTrigger("ISOPEN");
                SINKCAnimator.SetTrigger("ISCLOSED");

                isOpen = false;
                Debug.Log("Curtains closed");
            }

            timer = 0f;
        }
    }
}
