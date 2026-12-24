using UnityEngine;
using UnityEngine.SceneManagement;

public class SawWall : MonoBehaviour
{
    public static int deathCount = 0;

    [Header("Movement & Spin")]
    public float moveSpeed = 1.5f;
    public float spinSpeed = 300f;
    public float stopX = 12f;

    [Header("Door Trap (Run 2 only)")]
    public GameObject doorTrap;

    private bool isMoving = false;
    private bool doorTrapTriggered = false;
    private int sceneIndex;

    void Awake()
    {
        sceneIndex = SceneManager.GetActiveScene().buildIndex;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        if (doorTrap != null)
            doorTrap.SetActive(false);

        // Pehli dafa marne ke baad SawWall minimum speed se khud chal paregi
        if (deathCount >= 1)
            isMoving = true;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Agar koi aur level load ho jaye to count reset kar dein
        if (scene.buildIndex != sceneIndex)
        {
            deathCount = 0;
        }
    }

    public static void RegisterDeath()
    {
        deathCount++;
    }

    public void StartMoving()
    {
        isMoving = true;
    }

    public void TriggerDoorTrap()
    {
        // Sirf Run 2 (deathCount == 1) par Door ke paas obstacle spawn ho
        if (deathCount == 1 && !doorTrapTriggered && doorTrap != null)
        {
            doorTrapTriggered = true;
            doorTrap.SetActive(true);
        }
    }

    void Update()
    {
        // Saare child sawblades ko ghumate rahein
        foreach (Transform saw in transform)
        {
            saw.Rotate(0f, 0f, -spinSpeed * Time.deltaTime);
        }

        // Left se right move karein
        if (isMoving && transform.position.x < stopX)
        {
            transform.position += Vector3.right * moveSpeed * Time.deltaTime;
        }
    }
}