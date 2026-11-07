using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private float extendSpeed = .4F;
    private bool on = true;
    private int minScale = 0;
    private float maxScale = 0;
    private float interpolation = 0;
    private float curScale = 0;
    private float x;
    private float z;
    public GameObject blade;

    public AudioSource humming;

    public AudioSource ignition;

    public AudioSource retraction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        x = transform.localScale.x;
        z = transform.localScale.z;

        maxScale = transform.localScale.y;
        curScale = maxScale;

        interpolation = maxScale / extendSpeed;

        retraction.pitch = -1f;
        retraction.timeSamples = retraction.clip.samples - 1;

        on = true;
        blade.SetActive(true);
        humming.Play();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (extendSpeed > 0)
            {
                retraction.Play();
            }
            extendSpeed = on ? -Mathf.Abs(extendSpeed) : Mathf.Abs(extendSpeed);
        }

        curScale += extendSpeed * Time.deltaTime;
        curScale = Mathf.Clamp(curScale, minScale, maxScale);
        transform.localScale = new Vector3(x, curScale, z);

        on = curScale > minScale;

        if (!on && blade.activeSelf)
        {
            blade.SetActive(false);

            if (humming.isPlaying)
            {
                humming.Stop();
            }
        }

        if (on && !blade.activeSelf)
        {
            blade.SetActive(true);
            ignition.Play();
            if (!humming.isPlaying)
            {
                humming.Play();
            }
        }
    }
}
