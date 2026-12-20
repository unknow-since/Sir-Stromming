
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Ovendoor : MonoBehaviour
{
    public TMP_Text interactionText;

    public float interactionDistance = 3f;
    public float cooldown = 2f;

    private float timer = 0f;
    private bool isOpen = false;
    private Transform player;

    public Animator ovenAnimator;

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

        if (player == null || ovenAnimator == null)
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
                ovenAnimator.ResetTrigger("CloseOven");
                ovenAnimator.SetTrigger("OpenOven");

                isOpen = true;
                Debug.Log("Oven opened");
            }
            else
            {
                ovenAnimator.ResetTrigger("OpenOven");
                ovenAnimator.SetTrigger("CloseOven");

                isOpen = false;
                Debug.Log("Oven closed");
            }

            timer = 0f;
        }
    }
}
