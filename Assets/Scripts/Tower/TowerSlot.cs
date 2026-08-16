using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TowerSlot : MonoBehaviour, IPointerClickHandler
{
    public static System.Action<TowerSlot> onSlotClicked;

    private bool isOccupied = false;

    // Detect click for UI Canvas elements & Physics2DRaycaster
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"[TowerSlot] OnPointerClick triggered on: {gameObject.name}");
        OnSlotClick();
    }

    // New Input System 2D Raycast Click Detection
    private void Update()
    {
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            // Ignore if clicking on UI elements (like buttons or shop panel)
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            if (Camera.main == null) return;

            Vector2 screenPos = Pointer.current.position.ReadValue();
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(screenPos);
            Collider2D myCollider = GetComponent<Collider2D>();

            // myCollider.OverlapPoint checks if mouse is inside THIS slot's collider, ignoring enemies/towers!
            if (myCollider != null && myCollider.OverlapPoint(mouseWorldPos))
            {
                Debug.Log($"[TowerSlot] Direct 2D Click detected on: {gameObject.name}");
                OnSlotClick();
            }
        }
    }

    // Also callable manually from UI Button OnClick in Inspector
    public void OnSlotClick()
    {
        if (!isOccupied)
        {
            Debug.Log($"[TowerSlot] Invoking onSlotClicked event for: {gameObject.name}");
            onSlotClicked?.Invoke(this);
        }
    }

    // Place tower at this slot position
    public void PlaceTower(GameObject towerPrefab)
    {
        // transform.position is the exact position of THIS slot!
        Instantiate(towerPrefab, transform.position, Quaternion.identity);
        isOccupied = true;
        gameObject.SetActive(false);//hide slot after tower placed
    }
}


