
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class FRIDGE : MonoBehaviour
{
    public TMP_Text interactionText;

    public float interactionDistance = 3f;
    public float cooldown = 2f;

    private float timer = 0f;
    private bool isOpen = false;
    private Transform player;

    public Animator FRIDGEAnimator;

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

        if (player == null || FRIDGEAnimator == null)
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
                FRIDGEAnimator.ResetTrigger("ISCLOSED");
                FRIDGEAnimator.SetTrigger("ISOPEN");

                isOpen = true;
                Debug.Log("Fridge opened");
            }
            else
            {
                FRIDGEAnimator.ResetTrigger("ISOPEN");
                FRIDGEAnimator.SetTrigger("ISCLOSED");

                isOpen = false;
                Debug.Log("Fridge closed");
            }

            timer = 0f;
        }
    }
}
