using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Stick : MonoBehaviour
{
    private LevelManager levelManager;
    [HideInInspector]public Rigidbody2D rb;
    [HideInInspector]public Collider2D col;
    public TextMeshPro stickNumber;
    public StickType stickStype;
    private bool _isOnCircle = false;
    private void Awake()
    {
        levelManager = FindAnyObjectByType<LevelManager>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        if (stickStype == StickType.Constant)
        {
            _isOnCircle = true;
            col.enabled = true;
        }
    }
    private void Update()
    {
        if(stickNumber != null)
        {
            stickNumber.transform.rotation = Quaternion.identity;
        }
    }
    public void SetNumberOfSticks(int number)
    {
        if (stickNumber == null) return;
        stickNumber.text = number.ToString();
    }
    public void SetTextActive(bool isActive)
    {
        if (stickNumber != null)
        {
            stickNumber.gameObject.SetActive(isActive);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("MainCircle"))
        {
            rb.linearVelocity = new Vector3(0,0,0);
            gameObject.transform.SetParent(collision.gameObject.transform);
            _isOnCircle = true;
        }
        if (collision.gameObject.CompareTag("Stick"))
        {
            if (collision.gameObject.GetComponent<Stick>()._isOnCircle || _isOnCircle)
            {
                levelManager.OnStickCollision();
            }
        }
    }
}
public enum StickType
{
    Throwable,
    Constant
}
