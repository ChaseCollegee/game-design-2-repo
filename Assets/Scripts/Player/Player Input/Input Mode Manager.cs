using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class InputModeManager : MonoBehaviour
{
    public string currentMap = "";
    public InputModeManagerSO inputModeManagerSO;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private string baseMap = "Player";

    [SerializeField] private List<Claim> _claims = new();

    void Awake()
    {
        if (playerInput == null)
            playerInput = GetComponent<PlayerInput>();
    }

    void OnEnable()
    {
        inputModeManagerSO.OnAcquireMap += Acquire;
        inputModeManagerSO.OnReleaseMap += ReleaseInternal;
    }

    void OnDisable()
    {
        inputModeManagerSO.OnAcquireMap -= Acquire;
        inputModeManagerSO.OnReleaseMap -= ReleaseInternal;
    }

    void Start()
    {
        Acquire(baseMap);
    }

    [System.Serializable]
    public class Claim
    {
        [SerializeField] internal string Map;
        [SerializeField] internal InputModeManager Owner;

        public void Release()
        {
            Owner?.ReleaseInternal(this);
            Debug.Log("Released map: " + Map);
            Owner = null;
        }
    }

    public Claim Acquire(string map)
    {
        Debug.Log("Acquired map: " + map);
        var claim = new Claim { Map = map, Owner = this };
        _claims.Add(claim);
        Apply();

        // CRUDE FIX FOR LOCKING CURSOR WHENEVER IT SWITCHES BACK TO PLAYER
        if (map == baseMap)
        {
        }

        return claim;
    }

    public void ReleaseInternal(Claim claim)
    {
        if (_claims.Remove(claim)) Apply();
        
        // CRUDE FIX FOR LOCKING CURSOR WHENEVER IT SWITCHES BACK TO PLAYER
        // if (currentMap == baseMap)
        // {
        //     Debug.Log("Current map = " + currentMap);
        //     Cursor.lockState = CursorLockMode.Locked;
        // }
    }

    private void Apply()
    {
        currentMap = _claims.Count > 0 ? _claims[^1].Map : baseMap;
        var target = _claims.Count > 0 ? _claims[^1].Map : baseMap;
        if (playerInput.currentActionMap?.name != target)
            playerInput.SwitchCurrentActionMap(target);
        Debug.Log("Current map = " + currentMap);
    } 

    #region old
    // public InputModeManagerSO inputModeManagerSO;
    // [SerializeField] private PlayerInput playerInput;
    // private readonly Stack<string> _stack = new();

    // private void Awake() => _stack.Push("Player");

    // void OnEnable()
    // {
    //     inputModeManagerSO.OnMapPushed += Push;
    //     inputModeManagerSO.OnMapPopped += Pop;
    // }

    // void OnDisable()
    // {
    //     inputModeManagerSO.OnMapPushed -= Push;
    //     inputModeManagerSO.OnMapPopped -= Pop;
    // }

    // public void Push(string map)
    // {
    //     _stack.Push(map);
    //     playerInput.SwitchCurrentActionMap(map);
    // }

    // public void Pop()
    // {
    //     if (_stack.Count <= 1) return;
    //     _stack.Pop();
    //     playerInput.SwitchCurrentActionMap(_stack.Peek());
    // }
    #endregion
}
