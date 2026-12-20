using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;




public class BowScript : MonoBehaviour
{
    [SerializeField] private GameObject Bow;
    [SerializeField] private bool fired = false;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private bool equipped = false;
    [SerializeField] private bool RangeBow = false;
    [SerializeField] private GameObject HandPos;
    [SerializeField] public Animator BowAnimator;
    public InventoryManager inventoryManager;
    [SerializeField] private ItemScript bowItem;
    [SerializeField] public ItemScript CurrentSelect;
    [SerializeField] private AudioClip bowDraw;
    [SerializeField] private AudioClip bowFire;

    public Transform firePointTransform;
    public GameObject player;


    public void BowAttackPressed()
    {


        BowAnimator.SetTrigger("shoot");
        Debug.Log("Attack button pressed");
        

    }



    public void getFirePoint()
    {
         

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        RangeBow = true;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        RangeBow = false;
    }
    public void PickupBow(InputAction.CallbackContext ctx)
    {

    }


    public void ArrowFire()
    {
        if (!fired)

        {
            Vector2 fireDirection = (Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - firePointTransform.position);

            GameObject projectile = Instantiate(projectilePrefab, firePointTransform.position, Quaternion.identity);
            if (projectile != null)
            {
                float lookRotation = Mathf.Atan2(fireDirection.y, fireDirection.x) * Mathf.Rad2Deg;
                projectile.transform.rotation = Quaternion.Euler(0f, 0f, lookRotation);
                projectile.GetComponent<Rigidbody2D>().AddForce(fireDirection.normalized * projectileSpeed, ForceMode2D.Impulse);
                fired = true;
                StartCoroutine(Cooldown());

            }

            Debug.Log("Bow fired a projectile");

        }


    }
    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(1f);
        fired = false;

    }

    public void PlayBowSound()
    {

        AudioSource.PlayClipAtPoint(bowDraw, transform.position);
    }

    public void PlayShootBow()
    {
        AudioSource.PlayClipAtPoint(bowFire, transform.position);
    }
}
