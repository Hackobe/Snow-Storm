using UnityEngine;

public class FootstepSound : MonoBehaviour
{
public AudioSource footstepSource;

private Vector3 lastPosition;

void Start()
{
lastPosition = transform.position;
}

void Update()
{
float distance = Vector3.Distance(transform.position, lastPosition);

if (distance > 0.001f)
{
if (!footstepSource.isPlaying)
{
footstepSource.Play();
}
}
else
{
footstepSource.Stop();
}

lastPosition = transform.position;
}
}