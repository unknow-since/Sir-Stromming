
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class FREEZER : MonoBehaviour
{
    public TMP_Text interactionText;

    public float interactionDistance = 3f;
    public float cooldown = 2f;

    private float timer = 0f;
    private bool isOpen = false;
    private Transform player;

    public Animator FREEZERAnimator;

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

        if (player == null || FREEZERAnimator == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        if (distance <= interactionDistance &&
            Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame &&
            timer >= cooldown)
        {
            if (!isOpen)
            {
                FREEZERAnimator.ResetTrigger("ISCLOSED");
                FREEZERAnimator.SetTrigger("ISOPEN");

                isOpen = true;
                Debug.Log("Freezer opened");
            }
            else
            {
                FREEZERAnimator.ResetTrigger("ISOPEN");
                FREEZERAnimator.SetTrigger("ISCLOSED");

                isOpen = false;
                Debug.Log("Freezer closed");
            }

            timer = 0f;
        }
    }
}
