using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class InputHandler : MonoBehaviour
{
    private GameState _state;

    private Vector2 _screenPos;
    private Vector3 _worldPos;
    private Collider2D _hit;
    private Candy _hitCandy;

    private Candy _selected;

    //  EVENTS 

    private void OnEnable()
    {
        GameEvents.OnLevelLoaded += OnLevelLoaded;
        GameEvents.OnGameStateChanged += OnGameStateChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnLevelLoaded -= OnLevelLoaded;
        GameEvents.OnGameStateChanged -= OnGameStateChanged;
    }

    private void OnDestroy()
    {
        EnhancedTouchSupport.Disable();
    }

    //  INIT 

    private void OnLevelLoaded(LevelData level)
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnGameStateChanged(GameState state)
    {
        _state = state;
    }

    //  UPDATE 

    private void Update()
    {
        if (_state != GameState.Idle) return;

        // TOUCH
        if (Touchscreen.current != null && Touch.activeTouches.Count > 0)
        {
            var touch = Touch.activeTouches[0];

            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                _screenPos = touch.screenPosition;
                ProcessInput();
            }
        }
        // MOUSE
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            _screenPos = Mouse.current.position.ReadValue();
            ProcessInput();
        }
    }

    //  INPUT 

    private void ProcessInput()
    {
        _worldPos = Camera.main.ScreenToWorldPoint(_screenPos);
        _worldPos.z = 0f;

        _hit = Physics2D.OverlapPoint(new Vector2(_worldPos.x, _worldPos.y));
        if (_hit == null) return;

        if (!_hit.TryGetComponent(out _hitCandy)) return;

        HandleCandyClick(_hitCandy);
    }

    private void HandleCandyClick(Candy candy)
    {
        if (_selected == null)
        {
            _selected = candy;
            Highlight(_selected, true);
        }
        else if (_selected == candy)
        {
            Highlight(_selected, false);
            _selected = null;
        }
        else
        {
            Highlight(_selected, false);
            GameEvents.SwapRequested(_selected.GridPos, candy.GridPos);

            _selected = null;
        }
    }

    private void Highlight(Candy candy, bool on)
    {
        if (on)
            candy.transform.localScale = Vector3.one * (candy.NormalScale * 1.15f);
        else
            candy.transform.localScale = Vector3.one * candy.NormalScale;
    }
}