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
    private GameObject opaqueDoorVisual;

    private void Start()
    {
        if (openText != null)
            openText.SetActive(false);

        CreateOpaqueDoorVisual();
    }

    private void CreateOpaqueDoorVisual()
    {
        // The original door material can appear transparent in the newer Unity version.
        // Use a simple opaque prototype door in front of it so the exit is always clear.
        opaqueDoorVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        opaqueDoorVisual.name = "FinalExit_OpaqueVisual";
        opaqueDoorVisual.transform.position = transform.position + transform.forward * 0.15f;
        opaqueDoorVisual.transform.rotation = transform.rotation;
        opaqueDoorVisual.transform.localScale = new Vector3(3.8f, 3.3f, 0.22f);

        Collider visualCollider = opaqueDoorVisual.GetComponent<Collider>();
        if (visualCollider != null)
            Destroy(visualCollider);

        Renderer renderer = opaqueDoorVisual.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");

            if (shader != null)
            {
                Material material = new Material(shader);
                material.color = new Color(0.10f, 0.20f, 0.24f);
                renderer.material = material;
            }
        }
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

        if (opaqueDoorVisual != null)
            opaqueDoorVisual.SetActive(!isOpen);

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
