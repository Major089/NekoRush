using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform player;

    [Header("Префабы")]
    public GameObject[] buildingPrefabs;
    public GameObject[] planePrefabs;

    [Header("Финиши")]
    public GameObject finishPrefab;
    public GameObject highFinishPrefab;

    [Header("Настройки длины уровня")]
    public int totalBuildingsToSpawn = 22;

    [HideInInspector] public float StartZ = 0f;
    [HideInInspector] public float FinishZ = 0f;
    [HideInInspector] public float CurrentEndZ = 0f;

    [Header("Настройки генерации")]
    public float spawnDistanceAhead = 50f;
    public float destroyDistanceBehind = 30f;

    [Header("Зазоры (в метрах)")]
    public float minGap = 1.2f;
    public float maxGap = 2.5f;

    [Header("Генерация карты (Сид)")]
    public bool forceNewMapInEditor = false;

    [Header("Выравнивание и размер зданий")]
    public bool alignRoofToPlayer = false;
    public float buildingBaseY = -25f;
    public bool normalizeBuildings = true;
    public float roofWidth = 8f;
    public float roofLength = 12f;

    [Header("Высокое здание building-skyscraper-d")]
    public string tallBuildingName = "skyscraper-d";
    public float tallRoofExtraHeight = 3.8f;
    public float tallBuildingRotationY = 90f;
    public float tallBuildingGap = 1.2f;

    [Header("Финиш — ручная настройка")]
    [Tooltip("ВКЛ — генератор НЕ меняет масштаб финиша (использует твой Scale из префаба)")]
    public bool manualFinishScale = true;

    [Tooltip("Смещение крыши финиша по Y относительно обычных крыш (например -1.5, чтобы было легче запрыгнуть)")]
    public float finishRoofOffsetY = -1.5f;

    [Tooltip("Зазор перед финишем (сделай маленьким, чтобы легко перепрыгнуть)")]
    public float finishGap = 1.0f;

    private float nextSpawnZ;
    private int spawnedCount = 0;
    private bool isLevelGenerated = false;
    private GameObject lastSpawnedPrefab;
    private Queue<GameObject> activeObjects = new Queue<GameObject>();

    void Start()
    {
        if (buildingPrefabs.Length == 0 && planePrefabs.Length == 0) return;

        int seed = PlayerPrefs.GetInt("CurrentLevelSeed", 0);
        if (seed == 0 || forceNewMapInEditor)
        {
            seed = Random.Range(100000, 999999);
            PlayerPrefs.SetInt("CurrentLevelSeed", seed);
            PlayerPrefs.Save();
            forceNewMapInEditor = false;
        }
        Random.InitState(seed);

        StartZ = player.position.z;

        GameObject startPrefab = buildingPrefabs.Length > 0 ? buildingPrefabs[0] : planePrefabs[0];
        GameObject startObj = Instantiate(startPrefab, Vector3.zero, Quaternion.Euler(0, 90, 0));

        AddColliderIfMissing(startObj);
        PrepareObject(startObj, false, false); // старт как обычное здание

        Bounds startBounds = GetBounds(startObj);
        startObj.transform.position += new Vector3(
            player.position.x - startBounds.center.x,
            0f,
            player.position.z - startBounds.center.z
        );

        activeObjects.Enqueue(startObj);
        lastSpawnedPrefab = startPrefab;

        startBounds = GetBounds(startObj);
        nextSpawnZ = startBounds.max.z;

        for (int i = 0; i < 5; i++)
        {
            SpawnNextObject();
        }
    }

    void Update()
    {
        if (!isLevelGenerated && nextSpawnZ - player.position.z < spawnDistanceAhead)
        {
            SpawnNextObject();
        }

        while (activeObjects.Count > 0)
        {
            GameObject oldest = activeObjects.Peek();
            if (oldest == null) { activeObjects.Dequeue(); continue; }

            if (player.position.z - oldest.transform.position.z > destroyDistanceBehind)
            {
                Destroy(activeObjects.Dequeue());
            }
            else break;
        }
    }

    void SpawnNextObject()
    {
        if (spawnedCount >= totalBuildingsToSpawn)
        {
            SpawnFinish();
            return;
        }

        bool spawnBuilding = Random.value > 0.5f;
        GameObject[] prefabArray = spawnBuilding ? buildingPrefabs : planePrefabs;

        if (prefabArray.Length == 0) prefabArray = spawnBuilding ? planePrefabs : buildingPrefabs;
        if (prefabArray.Length == 0) return;

        GameObject chosenPrefab = null;
        int attempts = 0;
        do
        {
            chosenPrefab = prefabArray[Random.Range(0, prefabArray.Length)];
            attempts++;
        }
        while (chosenPrefab == lastSpawnedPrefab && prefabArray.Length > 1 && attempts < 20);

        lastSpawnedPrefab = chosenPrefab;
        bool isTall = IsTallPrefab(chosenPrefab);
        float rotY = isTall ? tallBuildingRotationY : 90f;

        GameObject newObj = Instantiate(chosenPrefab, Vector3.zero, Quaternion.Euler(0, rotY, 0));
        AddColliderIfMissing(newObj);
        PrepareObject(newObj, isTall, false);

        Bounds bounds = GetBounds(newObj);
        float gap = isTall ? tallBuildingGap : Random.Range(minGap, maxGap);
        float targetMinZ = nextSpawnZ + gap;
        newObj.transform.position += new Vector3(0f, 0f, targetMinZ - bounds.min.z);

        bounds = GetBounds(newObj);
        nextSpawnZ = bounds.max.z;
        activeObjects.Enqueue(newObj);

        spawnedCount++;
        CurrentEndZ = nextSpawnZ;
    }

    void SpawnFinish()
    {
        isLevelGenerated = true;

        GameObject finishToSpawn = (alignRoofToPlayer && highFinishPrefab != null)
            ? highFinishPrefab
            : finishPrefab;

        if (finishToSpawn == null) return;

        GameObject finishObj = Instantiate(finishToSpawn, Vector3.zero, Quaternion.Euler(0, 90, 0));
        AddColliderIfMissing(finishObj);
        PrepareObject(finishObj, false, true); // true = это финиш

        Bounds bounds = GetBounds(finishObj);
        float gap = finishGap;
        float targetMinZ = nextSpawnZ + gap;
        finishObj.transform.position += new Vector3(0f, 0f, targetMinZ - bounds.min.z);

        bounds = GetBounds(finishObj);
        activeObjects.Enqueue(finishObj);
        FinishZ = bounds.center.z;
    }

    bool IsTallPrefab(GameObject prefab)
    {
        if (string.IsNullOrEmpty(tallBuildingName)) return false;
        return prefab != null && prefab.name.ToLower().Contains(tallBuildingName.ToLower());
    }

    void PrepareObject(GameObject obj, bool isTall, bool isFinish)
    {
        if (isFinish && manualFinishScale)
        {
            // Не трогаем масштаб финиша — используем ручной Scale из префаба,
            // только выравниваем его крышу на нужную высоту
            AlignRoofToHeight(obj, player.position.y + finishRoofOffsetY);
        }
        else if (alignRoofToPlayer && normalizeBuildings)
        {
            bool makeTall = isTall && !isFinish;
            NormalizeBuilding(obj, makeTall, isFinish);
        }
        else if (alignRoofToPlayer)
        {
            AlignRoofToHeight(obj, player.position.y);
        }
        else
        {
            AlignToGround(obj);
        }

        Bounds bounds = GetBounds(obj);
        float xOffset = player.position.x - bounds.center.x;
        obj.transform.position += new Vector3(xOffset, 0f, 0f);
    }

    void NormalizeBuilding(GameObject obj, bool isTall, bool isFinish = false)
    {
        Bounds bounds = GetBounds(obj);
        if (bounds.size.x < 0.001f || bounds.size.y < 0.001f || bounds.size.z < 0.001f) return;

        float scaleX = roofWidth / bounds.size.x;
        float scaleZ = roofLength / bounds.size.z;

        float targetRoofY = player.position.y
                            + (isTall ? tallRoofExtraHeight : 0f)
                            + (isFinish ? finishRoofOffsetY : 0f);

        float targetHeight = targetRoofY - buildingBaseY;
        float scaleY = targetHeight / bounds.size.y;

        Vector3 ls = obj.transform.localScale;
        obj.transform.localScale = new Vector3(ls.x * scaleX, ls.y * scaleY, ls.z * scaleZ);

        bounds = GetBounds(obj);
        float yOffset = buildingBaseY - bounds.min.y;
        obj.transform.position += new Vector3(0f, yOffset, 0f);
    }

    void AlignToGround(GameObject obj)
    {
        Bounds bounds = GetBounds(obj);
        if (bounds.size == Vector3.zero) return;

        float yOffset = -bounds.min.y;
        obj.transform.position += new Vector3(0f, yOffset, 0f);
    }

    void AlignRoofToHeight(GameObject obj, float targetTopY)
    {
        Bounds bounds = GetBounds(obj);
        if (bounds.size == Vector3.zero) return;

        float yOffset = targetTopY - bounds.max.y;
        obj.transform.position += new Vector3(0f, yOffset, 0f);
    }

    Bounds GetBounds(GameObject obj)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(obj.transform.position, Vector3.zero);

        Bounds bounds = renderers[0].bounds;
        foreach (Renderer rend in renderers) bounds.Encapsulate(rend.bounds);
        return bounds;
    }

    void AddColliderIfMissing(GameObject obj)
    {
        if (obj.GetComponent<Collider>() == null) obj.AddComponent<BoxCollider>();
    }
}