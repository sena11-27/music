
using UnityEngine;
public class WaltzInstrumentDancer : MonoBehaviour
{
    private Transform centerPoint; 
    private float orbitSpeed, verticalSpeed, verticalAmplitude;

    public void Initialize(Transform center)
    {
        this.centerPoint = center;
        orbitSpeed = Random.Range(15f, 25f);
        verticalSpeed = Random.Range(1f, 3f);
        verticalAmplitude = Random.Range(1f, 3f);
    }

    void Update()
    {
        if (GameManager.IsPaused || centerPoint == null) return;

        transform.RotateAround(centerPoint.position, Vector3.up, orbitSpeed * Time.deltaTime);

        float yOffset = Mathf.Sin(Time.time * verticalSpeed) * verticalAmplitude;
        transform.position = new Vector3(transform.position.x, centerPoint.position.y + yOffset, transform.position.z);
    }
}