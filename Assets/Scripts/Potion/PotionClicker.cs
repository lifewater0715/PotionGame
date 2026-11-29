using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotionClicker : MonoBehaviour
{
    [Header("선택 타겟(수정 금지)")]
    [SerializeField] private GameObject ClickTrg;
    [SerializeField] private GameObject potionTrgPos;
    [Header("포션 이동속도")]
    [SerializeField] private float DragSpeed;
    [Header("포션 이동 기울기 보정값")]
    [SerializeField] private float DragAngle;
    [SerializeField] private float maxDragAngle = 25f;
    [Header("포션 이동 움직임 정지 관측값")]
    [SerializeField] private float StopDragForce;
    [Header("포션 흔들기 판정값")]
    [SerializeField] private float ShakeDetectForce = 0.6f;
    [Header("포션 시작 위치")]
    [SerializeField] private GameObject potionStartPos;
    [Header("포션 복귀 시간")]
    [SerializeField] private float retrunSpeed;

    private PotionState potionState;
    private PotionBottleVisual bottleVisual;
    private Animator potionAnimator;
    private Coroutine returnRoutine;
    private Vector3 dragOffset;
    private readonly Dictionary<Collider2D, int> boilerContacts = new Dictionary<Collider2D, int>();
    private readonly Dictionary<Collider2D, int> candleContacts = new Dictionary<Collider2D, int>();

    private void Awake()
    {
        potionState = GetComponent<PotionState>();
        bottleVisual = GetComponent<PotionBottleVisual>();
        Transform liquid = transform.Find("Potion_Liquid");
        if (liquid != null)
        {
            potionAnimator = liquid.GetComponent<Animator>();
        }

        potionTrgPos = potionStartPos;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && Camera.main != null)
        {
            Vector3 pointer = GetPointerPosition();
            RaycastHit2D hit = Physics2D.Raycast(pointer, Vector2.zero, 1f, LayerMask.GetMask("Potion"));
            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                if (returnRoutine != null)
                {
                    StopCoroutine(returnRoutine);
                    returnRoutine = null;
                }

                ClickTrg = gameObject;
                dragOffset = transform.position - pointer;
                Cursor.visible = false;
            }
        }

        if (Input.GetMouseButton(0) && ClickTrg != null)
        {
            DragPotion();
        }

        if (Input.GetMouseButtonUp(0) && ClickTrg != null)
        {
            ClickTrg = null;
            Cursor.visible = true;
            UpdatePotionShakeState(0f);
            if (potionTrgPos != null)
            {
                Vector3 target = GetRestPosition(potionTrgPos.transform.position);
                returnRoutine = StartCoroutine(ReturnPotion(target));
            }
        }
    }

    private Vector3 GetPointerPosition()
    {
        Vector3 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        position.z = transform.position.z;
        return position;
    }

    private void DragPotion()
    {
        if (Camera.main == null)
        {
            return;
        }

        Vector3 previous = transform.position;
        Vector3 target = GetPointerPosition() + dragOffset;
        transform.position = Vector3.Lerp(previous, target, DragSpeed * Time.deltaTime);
        UpdateMovement(previous);
    }

    private void UpdateMovement(Vector3 previous)
    {
        float velocity = 0f;
        float speed = 0f;
        if (Time.deltaTime > Mathf.Epsilon)
        {
            velocity = (transform.position.x - previous.x) / Time.deltaTime;
            speed = Vector2.Distance(previous, transform.position) / Time.deltaTime;
        }

        float angle = Mathf.Clamp(-velocity * DragAngle, -maxDragAngle, maxDragAngle);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, 0f, angle), DragSpeed * Time.deltaTime);
        UpdateLiquidAnimation(velocity);
        UpdatePotionShakeState(speed);
    }

    private void UpdateLiquidAnimation(float velocity)
    {
        if (potionAnimator == null)
        {
            return;
        }

        bool moving = Mathf.Abs(velocity) > StopDragForce;
        potionAnimator.SetBool("IsMoveEnd", !moving);
        potionAnimator.SetBool("IsRight", moving && velocity > 0f);
        potionAnimator.SetBool("IsLeft", moving && velocity < 0f);
    }

    private IEnumerator ReturnPotion(Vector3 target)
    {
        Vector3 start = transform.position;
        Quaternion startRotation = transform.rotation;
        float elapsed = 0f;
        while (elapsed < retrunSpeed)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / retrunSpeed));
            Vector3 previous = transform.position;
            transform.position = Vector3.Lerp(start, target, progress);
            transform.rotation = Quaternion.Slerp(startRotation, Quaternion.identity, progress);
            float velocity = 0f;
            if (Time.deltaTime > Mathf.Epsilon)
            {
                velocity = (transform.position.x - previous.x) / Time.deltaTime;
            }

            UpdateLiquidAnimation(velocity);
            yield return null;
        }

        transform.position = target;
        transform.rotation = Quaternion.identity;
        UpdateLiquidAnimation(0f);
        UpdatePotionShakeState(0f);
        returnRoutine = null;
    }

    public Vector3 GetRestPosition(Vector3 referencePosition)
    {
        if (bottleVisual != null)
        {
            referencePosition = bottleVisual.GetRestPosition(referencePosition);
        }

        referencePosition.z = transform.position.z;
        return referencePosition;
    }

    private void UpdatePotionShakeState(float speed)
    {
        if (potionState != null)
        {
            potionState.PotionMixing(speed >= ShakeDetectForce);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Boil"))
        {
            AddContact(boilerContacts, other);
        }
        else if (other.CompareTag("Heat"))
        {
            AddContact(candleContacts, other);
        }
        else
        {
            return;
        }

        UpdateInteractionState();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Boil"))
        {
            RemoveContact(boilerContacts, other);
        }
        else if (other.CompareTag("Heat"))
        {
            RemoveContact(candleContacts, other);
        }
        else
        {
            return;
        }

        UpdateInteractionState();
    }

    private static void AddContact(Dictionary<Collider2D, int> contacts, Collider2D other)
    {
        int count;
        contacts.TryGetValue(other, out count);
        contacts[other] = count + 1;
    }

    private static void RemoveContact(Dictionary<Collider2D, int> contacts, Collider2D other)
    {
        int count;
        if (!contacts.TryGetValue(other, out count))
        {
            return;
        }

        if (count <= 1)
        {
            contacts.Remove(other);
            return;
        }

        contacts[other] = count - 1;
    }

    private void UpdateInteractionState()
    {
        potionTrgPos = potionStartPos;
        foreach (Collider2D boiler in boilerContacts.Keys)
        {
            if (boiler != null && boiler.transform.childCount > 0)
            {
                potionTrgPos = boiler.transform.GetChild(0).gameObject;
                break;
            }
        }

        if (potionState != null)
        {
            potionState.PotionHeating(boilerContacts.Count > 0);
            potionState.PotionFireing(candleContacts.Count > 0);
        }
    }

    private void OnDisable()
    {
        if (ClickTrg != null)
        {
            Cursor.visible = true;
        }

        ClickTrg = null;
        if (returnRoutine != null)
        {
            StopCoroutine(returnRoutine);
            returnRoutine = null;
        }

        boilerContacts.Clear();
        candleContacts.Clear();
        potionTrgPos = potionStartPos;
        if (potionState != null)
        {
            potionState.PotionHeating(false);
            potionState.PotionMixing(false);
            potionState.PotionFireing(false);
            potionState.PotionZooming(false);
            potionState.PotionAciding(false);
        }
    }
}
