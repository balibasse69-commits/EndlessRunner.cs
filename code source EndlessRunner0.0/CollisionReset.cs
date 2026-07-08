using UnityEngine;

public class CollisionReset : MonoBehaviour
{
    [SerializeField] GameObject theCamera;
    [SerializeField] GameObject playerCube;
    [SerializeField] GameObject charAnim;
    [SerializeField] AudioSource crashFX;

    void OnTriggerEnter(Collider other)
    {
        theCamera.GetComponent<CamFollow>().enabled = false;
        playerCube.GetComponent<PlayerMove>().enabled = false;
        charAnim.GetComponent<Animator>().Play("Falling Back Death");
        crashFX.Play();
    }
}
