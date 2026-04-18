using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GrapplingHook : MonoBehaviour
{
    [Header("Grappling Hook Settings")]
    public float hookLength = 380f;
    public float hookFireSpeed = 80f;
    public float hookInitialDragAccel = 20f;
    public float hookDragDecayRate = 0.9f;
    public float hookMinDragAccel = 2f;
    public LayerMask grappleableLayer;
    public LayerMask ungrappleableLayer;
    public LineRenderer lineRenderer;

    private Rigidbody2D rb;
    private Vector2 grapplePoint;
    public bool isGrappling = false;
    private DistanceJoint2D distanceJoint;
    Player player;
    AudioManager audioManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        distanceJoint = gameObject.AddComponent<DistanceJoint2D>();
        distanceJoint.enabled = false;
        distanceJoint.autoConfigureDistance = false;

        lineRenderer.enabled = false;
    }

    void Update()
    {
        HandleGrappleInput();

        if (player.isDead)
        {
            StopGrapple();
        }
    }

    void LateUpdate()
    {
        DrawGrappleLine();
    }

    void HandleGrappleInput()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = (mousePosition - rb.position).normalized;

            int blackTileLayer = LayerMask.NameToLayer("BlackTile");
            int combinedLayerMask = grappleableLayer | ungrappleableLayer & ~(1 << blackTileLayer);
            RaycastHit2D hit = Physics2D.Raycast(rb.position, direction, hookLength, combinedLayerMask);

            if (hit.collider != null)
            {
                grapplePoint = hit.point;

                if (((1 << hit.collider.gameObject.layer) & ungrappleableLayer) != 0)
                {
                    StartCoroutine(ReturnHook());
                }
                else if (((1 << hit.collider.gameObject.layer) & grappleableLayer) != 0)
                {
                    StartGrapple();
                }
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            StopGrapple();
        }
    }

    void StartGrapple()
    {
        audioManager.PlaySFX(audioManager.hookAttach);
        isGrappling = true;
        distanceJoint.enabled = true;
        distanceJoint.connectedAnchor = grapplePoint;
        distanceJoint.distance = Vector2.Distance(rb.position, grapplePoint);
        distanceJoint.autoConfigureDistance = false;

        lineRenderer.enabled = true;
        lineRenderer.positionCount = 2;

        StartCoroutine(PullTowardsGrapplePoint());
    }

    public void StopGrapple()
    {
        isGrappling = false;
        distanceJoint.enabled = false;
        lineRenderer.enabled = false;
        lineRenderer.positionCount = 0;
    }

    IEnumerator PullTowardsGrapplePoint()
    {
        float currentDragAccel = hookInitialDragAccel;

        while (isGrappling && distanceJoint.distance > 0.5f)
        {
            Vector2 direction = (grapplePoint - rb.position).normalized;

            rb.AddForce(direction * currentDragAccel, ForceMode2D.Force);

            currentDragAccel = Mathf.Max(currentDragAccel * hookDragDecayRate, hookMinDragAccel);

            distanceJoint.distance = Mathf.MoveTowards(distanceJoint.distance, 0f, hookFireSpeed * Time.deltaTime);

            if (Input.GetKey(KeyCode.A))
            {
                rb.AddForce(new Vector2(-hookFireSpeed * 1.2f, 0), ForceMode2D.Force);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                rb.AddForce(new Vector2(hookFireSpeed * 1.2f, 0), ForceMode2D.Force);
            }
            else
            {
                rb.AddForce(new Vector2(-rb.velocity.x * 2f, 0), ForceMode2D.Force);
            }

            yield return null;
        }
    }

    IEnumerator ReturnHook()
    {
        audioManager.PlaySFX(audioManager.hookNoAttach);

        lineRenderer.enabled = true;
        lineRenderer.positionCount = 2;

        float elapsedTime = 0f;
        while (elapsedTime < 0.1f)
        {
            if (lineRenderer.positionCount >= 2)
            {
                lineRenderer.SetPosition(0, transform.position);
                lineRenderer.SetPosition(1, grapplePoint);
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        lineRenderer.positionCount = 0;
        lineRenderer.enabled = false;
    }

    void DrawGrappleLine()
    {
        if (isGrappling)
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, grapplePoint);
        }
    }
}
