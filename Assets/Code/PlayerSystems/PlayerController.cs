using System;
using System.Collections.Generic;
using Code;
using Code.PlayerSystems;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [SerializeField] private ConfigMove move;
    [SerializeField] private WightMove wight;

    private StatFloat _speedMove;

    private Rigidbody2D _rb;
    private Vector2 movement;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.freezeRotation = true;

        _speedMove = new(move.speedMove, move.modeSpeedMove);
        
        wight.Start(); 
    }


    private void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        movement = new Vector2(moveX, moveY).normalized;
        HandleRotationInput();
        
        wight.Update();
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = movement * _speedMove.Value;
    }
    
    private void HandleRotationInput()
    {
        Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, movement);
        transform.rotation = targetRotation;
    }
}


[Serializable]
public class ModeAdd : IModeStat<float>
{
    [SerializeField] private float add;
    public float GetNewDataOption(float old) => old + add;
}

[Serializable]
public class StatFloat
{
    [SerializeField] private float value;
    private ParamList<float> _speedMoveLEf;

    public float Value => value;

    public StatFloat(float value) => (this.value, _speedMoveLEf) = (value, new());

    public StatFloat(float value, List<IModeStat<float>> speed)
    {
        _speedMoveLEf = new ParamList<float>(speed);
        this.value = _speedMoveLEf.Use(value);
        if (speed.Count <= 0)
            this.value = value;
    }

    public void AddSpeedMove(IModeStat<float> speedMove)
    {
        _speedMoveLEf.Add(speedMove);
        value = _speedMoveLEf.Use(value);
    }
}