using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FitLevelCamera : MonoBehaviour
{
    public Vector2 levelSize = new Vector2(24.36f, 10f);
    private Camera view;

    private void Awake() => view = GetComponent<Camera>();

    private void LateUpdate()
    {
        view.orthographicSize = 0.5f * Mathf.Max(levelSize.y, levelSize.x / view.aspect);
    }
}
