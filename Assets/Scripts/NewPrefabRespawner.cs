//using UnityEngine;
//using System.Collections;
//using Opsive.Shared.Camera;
//using Opsive.UltimateCharacterController.Camera;
//using Opsive.UltimateCharacterController.Traits;

//public class ForceAttributeRespawner : MonoBehaviour
//{
//    [Header("Setup")]
//    public GameObject playerPrefab;
//    public Transform respawnPoint;
//    public GameObject initialPlayer;

//    [Header("Settings")]
//    public float deathDelay = 1.0f;

//    private GameObject m_CurrentPlayer;
//    private Attribute m_HealthAttribute;
//    private bool m_IsProcessingDeath = false;

//    private void Start()
//    {
//        if (initialPlayer != null)
//        {
//            SetupPlayer(initialPlayer);
//        }
//    }

//    private void SetupPlayer(GameObject player)
//    {
//        m_CurrentPlayer = player;
//        m_IsProcessingDeath = false;

//        var attributeManager = player.GetComponent<AttributeManager>();
//        if (attributeManager != null)
//        {
//            foreach (var attr in attributeManager.Attributes)
//            {
//                if (attr.Name.ToLower().Trim() == "health")
//                {
//                    m_HealthAttribute = attr;
//                    break;
//                }
//            }

//            if (m_HealthAttribute != null)
//            {
//                Debug.Log("<color=green>SUCCESS:</color> Monitoring Health on " + player.name + ". Current Health: " + m_HealthAttribute.Value);
//            }
//            else
//            {
//                Debug.LogError("Health Attribute not found!");
//            }
//        }
//    }

//    private void Update()
//    {
//        // If we don't have a player or attribute, or we are already respawning, do nothing
//        if (m_CurrentPlayer == null || m_HealthAttribute == null || m_IsProcessingDeath)
//            return;

//        // CHECK EVERY FRAME: Is health at or below zero?
//        if (m_HealthAttribute.Value <= 0.01f) // 0.01 to catch precision errors
//        {
//            m_IsProcessingDeath = true;
//            Debug.Log("<color=red>HEALTH REACHED ZERO!</color> Starting 1s delay...");
//            StartCoroutine(HandleRespawn());
//        }
//    }

//    private IEnumerator HandleRespawn()
//    {
//        // 1. Wait for your delay
//        yield return new WaitForSeconds(deathDelay);

//        Debug.Log("Destroying old player...");
//        if (m_CurrentPlayer != null)
//        {
//            Destroy(m_CurrentPlayer);
//        }

//        // 2. Wait a split second for Unity to clear the memory
//        yield return new WaitForSeconds(0.1f);

//        // 3. Spawn new prefab
//        if (playerPrefab != null && respawnPoint != null)
//        {
//            GameObject newPlayer = Instantiate(playerPrefab, respawnPoint.position, respawnPoint.rotation);
//            Debug.Log("<color=cyan>NEW PREFAB SPAWNED!</color>");

//            // 4. Attach Camera
//            UpdateCamera(newPlayer);

//            // 5. Start monitoring the new player
//            SetupPlayer(newPlayer);
//        }
//        else
//        {
//            Debug.LogError("Player Prefab or Respawn Point is missing in Inspector!");
//        }
//    }

//    private void UpdateCamera(GameObject target)
//    {
//        var cameraGo = CameraUtility.FindCamera(null);
//        if (cameraGo != null)
//        {
//            var controller = cameraGo.GetComponent<CameraController>();
//            if (controller != null)
//            {
//                controller.Character = target;
//                Debug.Log("Camera attached to new player.");
//            }
//        }
//    }
//}


using UnityEngine;
using System.Collections;
using UnityEngine.Events; // Required for UnityEvents
using Opsive.Shared.Events;
using Opsive.Shared.Camera;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Character;

public class NewPrefabRespawner : MonoBehaviour
{
    public static NewPrefabRespawner Instance;

    [Header("Prefabs & Locations")]
    public GameObject playerPrefab;
    public Transform respawnPoint;

    [Header("Settings")]
    public float deathDelay = 1.0f;
    public GameObject initialPlayer;

    [Header("Custom Events")]
    [Tooltip("Fires immediately when the player dies.")]
    public UnityEvent OnDeathEvent;

    [Tooltip("Fires immediately after the new player is spawned.")]
    public UnityEvent<GameObject> OnRespawnEvent; // Passes the new player object

    private GameObject m_CurrentPlayer;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        if (initialPlayer != null)
        {
            m_CurrentPlayer = initialPlayer;
            RegisterEvents(m_CurrentPlayer);
        }
    }

    private void RegisterEvents(GameObject player)
    {
        EventHandler.RegisterEvent<Vector3, Vector3, GameObject>(player, "OnDeath", OnPlayerDeath);
    }

    private void UnregisterEvents(GameObject player)
    {
        EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>(player, "OnDeath", OnPlayerDeath);
    }

    private void OnPlayerDeath(Vector3 position, Vector3 force, GameObject attacker)
    {
        Debug.Log("Player died.");

        // --- TRIGGER THE PUBLIC EVENT ---
        if (OnDeathEvent != null)
        {
            OnDeathEvent.Invoke();
        }

        StartCoroutine(ExecuteRespawn());
    }

    private IEnumerator ExecuteRespawn()
    {
        yield return new WaitForSeconds(deathDelay);

        if (m_CurrentPlayer != null)
        {
            UnregisterEvents(m_CurrentPlayer);
            Destroy(m_CurrentPlayer);
        }

        m_CurrentPlayer = Instantiate(playerPrefab, respawnPoint.position, respawnPoint.rotation);

        UpdateCamera(m_CurrentPlayer);
        RegisterEvents(m_CurrentPlayer);

        // --- TRIGGER THE RESPOND EVENT ---
        if (OnRespawnEvent != null)
        {
            OnRespawnEvent.Invoke(m_CurrentPlayer);
        }

        Debug.Log("Player Respawned.");
    }

    private void UpdateCamera(GameObject newPlayer)
    {
        var cameraGameObject = CameraUtility.FindCamera(null);
        if (cameraGameObject != null)
        {
            var cameraController = cameraGameObject.GetComponent<CameraController>();
            if (cameraController != null)
            {
                cameraController.Character = newPlayer;
            }
        }
    }
}