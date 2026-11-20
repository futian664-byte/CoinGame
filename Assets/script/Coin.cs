using UnityEngine;

public class Coin : MonoBehaviour
{
    public static int score = 0;
    public static int total = 0;
    public AudioClip sound;
    void Start()
    {
        total++;
    }

    void Update()
    {
        transform.Rotate(0f, 0f, 90f * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMove>() != null)
        {
            score++;

            if (sound != null)
            {
                GameObject g = new GameObject("CoinSound");
                AudioSource a = g.AddComponent<AudioSource>();
                a.clip = sound;
                a.spatialBlend = 0f;   // 0にすると距離に関係なく同じ音になる
                a.Play();
                Destroy(g, sound.length);
            }

            Destroy(gameObject);
        }
    }
}