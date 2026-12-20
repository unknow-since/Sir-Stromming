
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class DrawerTop : MonoBehaviour
{
    public TMP_Text interactionText;

    public float interactionDistance = 3f;
    public float cooldown = 2f;

    private float timer = 0f;
    private bool isOpen = false;
    private Transform player;

    public Animator drawerAnimator;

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

        if (player == null || drawerAnimator == null)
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
                drawerAnimator.ResetTrigger("CloseDrawer");
                drawerAnimator.SetTrigger("OpenDrawer");

                isOpen = true;
                Debug.Log("Drawer opened");
            }
            else
            {
                drawerAnimator.ResetTrigger("OpenDrawer");
                drawerAnimator.SetTrigger("CloseDrawer");

                isOpen = false;
                Debug.Log("Drawer closed");
            }

            timer = 0f;
        }
    }
}
