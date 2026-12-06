using UnityEngine;

public class PickUpKey : MonoBehaviour
{
    public static int CardsCollected { get; private set; }
    public const int RequiredCards = 3;

    [SerializeField] private GameObject keyOB;
    [SerializeField] private GameObject invOB;
    [SerializeField] private GameObject pickUpText;
    [SerializeField] private AudioSource keySound;

    private static bool extraCardsSpawned;
    private static PickUpKey hudOwner;

    private bool inReach;
    private bool collected;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ResetProgress()
    {
        CardsCollected = 0;
        extraCardsSpawned = false;
        hudOwner = null;
    }

    private void Start()
    {
        gameObject.name = "AccessCard";
        pickUpText?.SetActive(false);

        if (hudOwner == null)
            hudOwner = this;

        if (!extraCardsSpawned)
        {
            extraCardsSpawned = true;

            SpawnExtraCard(new Vector3(2.5f, 0f, 0f));
            SpawnExtraCard(new Vector3(0f, 0f, 2.5f));
        }
    }

    private void SpawnExtraCard(Vector3 offset)
    {
        GameObject clone = Instantiate(gameObject, transform.position + offset, transform.rotation);
        clone.name = "AccessCard";
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!collected && other.CompareTag("Reach"))
        {
            inReach = true;
            pickUpText?.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Reach"))
        {
            inReach = false;
            pickUpText?.SetActive(false);
        }
    }

    private void Update()
    {
        if (!collected && inReach && Input.GetButtonDown("Interact"))
            CollectCard();
    }

    private void CollectCard()
    {
        collected = true;
        inReach = false;

        CardsCollected = Mathf.Min(CardsCollected + 1, RequiredCards);

        keySound?.Play();
        invOB?.SetActive(true);
        pickUpText?.SetActive(false);

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.enabled = false;

        Debug.Log($"Access Card collected: {CardsCollected}/{RequiredCards}");

        if (this != hudOwner)
            gameObject.SetActive(false);
    }

    private void OnGUI()
    {
        if (this != hudOwner)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 22;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(20, 20, 260, 40),
            $"Access Cards: {CardsCollected}/{RequiredCards}", style);
    }
}
