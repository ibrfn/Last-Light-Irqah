using UnityEngine;

public class PickUpKey : MonoBehaviour
{
    public static int CardsCollected { get; private set; }
    public const int RequiredCards = 3;

    [SerializeField] private GameObject keyOB;
    [SerializeField] private GameObject invOB;
    [SerializeField] private GameObject pickUpText;
    [SerializeField] private AudioSource keySound;

    private static readonly Vector3[] CardPositions =
    {
        new Vector3(-1.65f, 1.05f, -14f),
        new Vector3(1.65f, 1.05f, -26f),
        new Vector3(-1.65f, 1.05f, -38f)
    };

    private static bool extraCardsSpawned;
    private static PickUpKey hudOwner;

    private bool inReach;
    private bool collected;
    private Transform cardVisual;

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
        {
            hudOwner = this;
            transform.position = CardPositions[0];
        }

        CreateCardVisual();

        if (!extraCardsSpawned)
        {
            extraCardsSpawned = true;
            SpawnExtraCard(CardPositions[1]);
            SpawnExtraCard(CardPositions[2]);
        }
    }

    private void CreateCardVisual()
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        GameObject existing = transform.Find("CardVisual")?.gameObject;
        if (existing != null)
        {
            cardVisual = existing.transform;
            foreach (Renderer r in existing.GetComponentsInChildren<Renderer>())
                r.enabled = true;
            return;
        }

        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visual.name = "CardVisual";
        visual.transform.SetParent(transform, false);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(0.38f, 0.045f, 0.24f);
        cardVisual = visual.transform;

        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null)
            Object.Destroy(visualCollider);

        Renderer renderer = visual.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material mat = new Material(shader);
                mat.color = new Color(0.05f, 0.65f, 1f);
                renderer.material = mat;
            }
        }

        GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beacon.name = "Beacon";
        beacon.transform.SetParent(transform, false);
        beacon.transform.localPosition = new Vector3(0f, -0.75f, 0f);
        beacon.transform.localScale = new Vector3(0.035f, 0.55f, 0.035f);

        Collider beaconCollider = beacon.GetComponent<Collider>();
        if (beaconCollider != null)
            Object.Destroy(beaconCollider);

        Renderer beaconRenderer = beacon.GetComponent<Renderer>();
        if (beaconRenderer != null && renderer != null)
            beaconRenderer.material = renderer.material;

        GameObject lightObject = new GameObject("CardLight");
        lightObject.transform.SetParent(transform, false);
        lightObject.transform.localPosition = Vector3.zero;

        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = 3.2f;
        light.intensity = 1.6f;
        light.color = new Color(0.05f, 0.65f, 1f);
    }

    private void SpawnExtraCard(Vector3 worldPosition)
    {
        GameObject clone = Instantiate(gameObject, worldPosition, transform.rotation);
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
        if (!collected && cardVisual != null)
        {
            cardVisual.Rotate(0f, 70f * Time.deltaTime, 0f, Space.World);
            cardVisual.localPosition = new Vector3(0f, Mathf.Sin(Time.time * 2f) * 0.12f, 0f);
        }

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

        foreach (Light l in GetComponentsInChildren<Light>())
            l.enabled = false;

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

        GUI.Label(new Rect(20, 20, 300, 40),
            $"Access Cards: {CardsCollected}/{RequiredCards}", style);

        GUIStyle hint = new GUIStyle(GUI.skin.label);
        hint.fontSize = 16;
        hint.normal.textColor = new Color(0.4f, 0.85f, 1f);

        GUI.Label(new Rect(20, 52, 420, 30),
            "Blue beacons mark the access cards", hint);
    }
}
