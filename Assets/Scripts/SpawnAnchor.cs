using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpawnAnchor : MonoBehaviour, IPointerDownHandler, IEditable, IDragHandler
{
    public event Action OnEditableDragged;

    [SerializeField] PlayerData _playerData;
    [SerializeField] LevelData _levelData;
    [SerializeField] float _rotationSpeed = 100f;

    TransformOrbiter _orbiter;

    public bool HasOrbiter() => true;

    public EditableData Data
    {
        get
        {
            CacheReferences();
            IEditable[] targets = _orbiter?.TargetsEditable;
            return new EditableData
            {
                type = AstroType.None,
                body = new EditableBodyData { rotationSpeed = _rotationSpeed },
                orbit = default,
                orbiter = new EditableOrbiterData
                {
                    speed = _orbiter?.Speed ?? 0f,
                    radius = _orbiter?.Radius ?? 0f,
                    eccentricity = _orbiter?.Eccentricity ?? 0f,
                    targets = targets ?? Array.Empty<IEditable>()
                }
            };
        }
    }

    void Awake()
    {
        CacheReferences();
    }

    void OnEnable()
    {
        CacheReferences();
        ApplyOrbitPathPresence();
    }

    void OnValidate()
    {
        CacheReferences();
        ApplyOrbitPathPresence();
    }

    void Update()
    {
        float deltaDegrees = _rotationSpeed * Time.deltaTime;
        transform.Rotate(Vector3.up, deltaDegrees, Space.World);
        transform.Rotate(Vector3.right, deltaDegrees, Space.World);
    }

    void CacheReferences()
    {
        if (_orbiter == null)
            _orbiter = GetComponent<TransformOrbiter>();
    }

    void ApplyOrbitPathPresence()
    {
        Transform pathTransform = transform.Find("Orbit Path");
        if (pathTransform == null)
            return;

        bool active = GetComponent<TransformOrbiter>() != null;
        if (pathTransform.gameObject.activeSelf != active)
            pathTransform.gameObject.SetActive(active);
    }

    public void Selected()
    {
    }

    public void Deselected()
    {
    }

    public void Deactivate()
    {
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_levelData.IsInEditMode || eventData.button != PointerEventData.InputButton.Left) return;

        Vector3 desiredPosition = _playerData.CursorWorld;
        desiredPosition.y = 0;
        transform.position = desiredPosition;

        OnEditableDragged?.Invoke();
        CacheReferences();
        _orbiter?.SyncToTargets();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        IEditable.RaiseEditableClicked(this);
    }

    public void UpdateBodyRadius(float radius)
    {
    }

    public void UpdateBodyRotationSpeed(float rotationSpeed)
    {
        _rotationSpeed = rotationSpeed;
    }

    public void UpdateExplorationMinimumTime(float minimumTime)
    {
    }

    public void UpdateOrbitRadius(float radius)
    {
    }

    public void UpdateOrbitGravity(float gravity)
    {
    }

    public void UpdateOrbiterSpeed(float speed)
    {
        CacheReferences();
        if (_orbiter == null) return;
        _orbiter.SetSpeed(speed);
    }

    public void UpdateOrbiterRadius(float radius)
    {
        CacheReferences();
        if (_orbiter == null) return;
        _orbiter.SetRadius(radius);
    }

    public void UpdateOrbiterEccentricity(float eccentricity)
    {
        CacheReferences();
        if (_orbiter == null) return;
        _orbiter.SetEccentricity(eccentricity);
    }

    public void UpdateOrbiterTargets(IEditable[] targets)
    {
        CacheReferences();
        if (_orbiter == null) return;
        _orbiter.SetTargets(targets);
    }
}
