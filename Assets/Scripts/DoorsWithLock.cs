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

        bool locked = PickUpKey.CardsCollected < PickUpKey.RequiredCards;

        if (locked)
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

        Debug.Log(isOpen
            ? "Final Exit opened - You Win!"
            : "Final Exit closed");
    }
}
