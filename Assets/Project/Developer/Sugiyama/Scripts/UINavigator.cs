using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UINavigator : SceneSingleton<UINavigator>
{
    [Header("UI Group")]
    [SerializeField] private List<Button> _nextStages;

    Direction4Way _prevDirection = Direction4Way.Neutral;

    [Header("Highlight Colors")]
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _selectedColor = Color.red;

    private int _currentIndex = 0;
    private int _previousIndex = -1;

    InputManager _inputManager;

    [SerializeField] private int _columnCount = 3;

    public event Action<int, int> OnIndexChanged; // (previousIndex, currentIndex)

    protected override void Awake()
    {
        base.Awake();
        _inputManager = InputManager.Ins;
        UpdateUI();
    }

    void Update()
    {
        HandleNavigation();
        HandleSubmit();
    }

    private void HandleNavigation()
    {
        Direction4Way currentDirection = _inputManager.CurrentNavigationDirection4Way;

        if (_prevDirection == Direction4Way.Neutral)
        {
            switch (currentDirection)
            {
                case Direction4Way.Right:
                    ChangeIndex(Mathf.Min(_nextStages.Count - 1, _currentIndex + 1));
                    break;
                case Direction4Way.Left:
                    ChangeIndex(Mathf.Max(0, _currentIndex - 1));
                    break;
                case Direction4Way.Down:
                    ChangeIndex(Mathf.Min(_nextStages.Count - 1, _currentIndex + _columnCount));
                    break;
                case Direction4Way.Up:
                    ChangeIndex(Mathf.Max(0, _currentIndex - _columnCount));
                    break;
            }
        }

        _prevDirection = currentDirection;
    }

    private void HandleSubmit()
    {
        if (_inputManager.IsSouthButtonDown)
        {
            if (_nextStages.Count == 0 || _currentIndex < 0 || _currentIndex >= _nextStages.Count)
            {
                Debug.LogWarning("HandleSubmit: invalid index or empty list.");
                return;
            }
            _nextStages[_currentIndex].onClick.Invoke();
        }
    }

    private void ChangeIndex(int newIndex)
    {
        if (newIndex == _currentIndex) return;

        _previousIndex = _currentIndex;
        _currentIndex = newIndex;

        OnIndexChanged?.Invoke(_previousIndex, _currentIndex);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (_nextStages.Count == 0) return;

        if (_previousIndex >= 0 && _previousIndex < _nextStages.Count)
            _nextStages[_previousIndex].image.color = _normalColor;

        if (_currentIndex >= 0 && _currentIndex < _nextStages.Count)
            _nextStages[_currentIndex].image.color = _selectedColor;
    }

    public void AddButton(Button button)
    {
        _nextStages.Add(button);
        if (_nextStages.Count == 1)
        {
            _currentIndex = 0;
            UpdateUI();
            OnIndexChanged?.Invoke(-1, 0);
        }
    }

    public void ClearButtons()
    {
        foreach (var button in _nextStages)
            Destroy(button.gameObject);

        _nextStages.Clear();
        _currentIndex = -1;
        _previousIndex = -1;
    }

    public void SetAllButtonsInteractable(bool interactable)
    {
        foreach (var button in _nextStages)
            button.interactable = interactable;
    }
}