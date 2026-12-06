using UnityEngine;

public class DoorsWithLock : MonoBehaviour
{
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private GameObject openText;
    [SerializeField] private GameObject keyINV;
    [SerializeField] private AudioSource doorSound;
    [SerializeField] private AudioSource lockedSound;

    private bool inReach;
    private bool isOpen;
    private bool won;

    private void Start()
    {
        if (openText != null)
            openText.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Reach"))
        {
            inReach = true;
            if (openText != null)
                openText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Reach"))
        {
            inReach = false;
            if (openText != null)
                openText.SetActive(false);
        }
    }

    private void Update()
    {
        if (!inReach || !Input.GetButtonDown("Interact"))
            return;

        if (PickUpKey.CardsCollected < PickUpKey.RequiredCards)
        {
            lockedSound?.Play();
            Debug.Log($"Final exit locked. Access Cards: {PickUpKey.CardsCollected}/{PickUpKey.RequiredCards}");
            return;
        }

        ToggleDoor();
    }

    private void ToggleDoor()
    {
        isOpen = !isOpen;

        if (doorAnimator != null)
            doorAnimator.SetBool("isOpen", isOpen);

        doorSound?.Play();

        if (isOpen)
        {
            won = true;
            Debug.Log("Final Exit opened - You Win!");
        }
    }

    private void OnGUI()
    {
        if (!won)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 34;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;

        GUI.Box(new Rect(Screen.width / 2f - 210f, 70f, 420f, 90f), "");
        GUI.Label(new Rect(Screen.width / 2f - 200f, 80f, 400f, 70f),
            "EXIT OPEN - YOU WIN", style);
    }
}
