using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerInput), typeof(CharacterMovement2D))]
public class MainCharacterInput : MonoBehaviour
{
    private const string BattleSceneName = "BattleScene";

    [SerializeField] private GameObject menu;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private CharacterMovement2D movement;

    private SpriteRenderer spriteRenderer;
    private InputActionMap playerMap;

    private void Awake()
    {
        if (playerInput == null)
            playerInput = GetComponent<PlayerInput>();

        if (movement == null)
            movement = GetComponent<CharacterMovement2D>();

        spriteRenderer = GetComponent<SpriteRenderer>();
        playerMap = playerInput.actions.FindActionMap("Player", throwIfNotFound: true);
    }

    private void OnEnable()
    {
        playerMap.actionTriggered += HandleAction;
        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplySceneState(SceneManager.GetActiveScene());
    }

    private void OnDisable()
    {
        if (playerMap != null)
            playerMap.actionTriggered -= HandleAction;

        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (movement != null)
            movement.SetMoveDirection(Vector2.zero);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplySceneState(scene);
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == BattleSceneName)
            return;

        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Camera camera = Camera.main;
        if (camera == null)
            return;

        Ray ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray);
        if (hit.collider == null)
            return;

        EnterOnBattle battleTrigger = hit.collider.GetComponentInParent<EnterOnBattle>();
        if (battleTrigger != null)
            battleTrigger.TriggerBattle();
    }

    private void ApplySceneState(Scene scene)
    {
        bool isBattleScene = scene.name == BattleSceneName;

        if (playerInput != null)
            playerInput.enabled = !isBattleScene;

        if (spriteRenderer != null)
            spriteRenderer.enabled = !isBattleScene;

        if (isBattleScene && movement != null)
            movement.SetMoveDirection(Vector2.zero);
    }

    private void HandleAction(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Move" when context.performed || context.canceled:
                movement.SetMoveDirection(context.ReadValue<Vector2>());
                break;

            case "OpenMenu" when context.performed:
                if (menu != null)
                    menu.SetActive(!menu.activeSelf);
                break;

            case "TestBattle" when context.performed:
                SceneManager.LoadScene("BattleScene");
                break;
        }
    }

}
