using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Mo cong Man1 bang chuyen dong thanh sat va hien portal sau khi mo.
public class Man1PortalDoor : MonoBehaviour
{
    public float openHeight = 7.5f;
    public float openDuration = 1.5f;
    public float enterDistance = 1.3f;
    public AudioClip openSound;

    private Transform portal;
    private Transform[] gateParts;
    private Vector3[] closedPositions;
    private bool isOpening;
    private bool isOpen;

    private void Awake()
    {
        portal = transform.Find("Blue Vortex Portal");
        if (portal != null)
            portal.gameObject.SetActive(false);

        var parts = new List<Transform>();
        foreach (Transform child in transform)
            if (child.name.StartsWith("Iron Gate"))
                parts.Add(child);

        gateParts = parts.ToArray();
        closedPositions = new Vector3[gateParts.Length];
        for (int i = 0; i < gateParts.Length; i++)
            closedPositions[i] = gateParts[i].localPosition;

        if (openSound == null)
            openSound = Resources.Load<AudioClip>("SFX/DoorOpen");
    }

    public void TryOpen()
    {
        if (isOpen || isOpening)
            return;

        StartCoroutine(Open());
    }

    private IEnumerator Open()
    {
        isOpening = true;

        PlayerCharacterAnimation arms = FindAnyObjectByType<PlayerCharacterAnimation>();
        if (arms != null)
            arms.PlayUnlock();

        if (openSound != null)
            AudioSource.PlayClipAtPoint(openSound, transform.position, 0.9f);

        float elapsed = 0f;
        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / openDuration);
            t = t * t * (3f - 2f * t);

            for (int i = 0; i < gateParts.Length; i++)
                gateParts[i].localPosition = Vector3.Lerp(closedPositions[i], closedPositions[i] + Vector3.up * openHeight, t);

            yield return null;
        }

        for (int i = 0; i < gateParts.Length; i++)
        {
            gateParts[i].localPosition = closedPositions[i] + Vector3.up * openHeight;
            foreach (Collider partCollider in gateParts[i].GetComponentsInChildren<Collider>())
                partCollider.enabled = false;
        }

        Transform seal = transform.Find("Blue Exit Seal");
        if (seal != null)
            seal.gameObject.SetActive(false);
        if (portal != null)
            portal.gameObject.SetActive(true);

        isOpen = true;
        isOpening = false;
    }

    private void Update()
    {
        if (!isOpen || portal == null)
            return;

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player == null)
            return;

        Vector3 entryPoint = portal.position - portal.up * 2.7f;
        if (Vector3.Distance(player.transform.position, entryPoint) <= enterDistance)
            SceneManager.LoadScene("Man2");
    }
}