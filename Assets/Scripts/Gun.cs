using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Threading;
using Unity.PlasticSCM.Editor.WebApi;

public class Gun : MonoBehaviour
{
    public float damage = 10f;
    public float range = 100f;
    public Camera fpsCam;
    float countdown = 0f;
    public float fireRate = 0.15f;
    public int maxAmmo = 30;
    int curAmmo;
    public float reloadTime = 2f;
    bool isReloading = false;
    public Text ammoText;

    //void OnEnable()
    //{
    //    isReloading = true;
    //}
    void Start()
    {
        curAmmo = maxAmmo;
        UpdateAmmoUI();
    }
    void Shoot()
    {
        RaycastHit hit;
        curAmmo--;
        UpdateAmmoUI();
        if (Physics.Raycast(fpsCam.transform.position,
            fpsCam.transform.forward, out hit, range))
        {
            Target target = hit.collider.GetComponent<Target>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }

            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * 30f);
            }
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;
        ammoText.text = "Reloading...";
        yield return new WaitForSeconds(reloadTime);
        curAmmo = maxAmmo;
        isReloading = false;
        UpdateAmmoUI();
    }

    void UpdateAmmoUI()
    {
        if(ammoText != null)
        {
            ammoText.text = curAmmo.ToString();
        }
    }
    void Update()
    {
        if(isReloading) {return;}
        if(curAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }
        if (Input.GetButtonDown("Fire1") && countdown <= 0)
        {
            countdown = fireRate;
            Shoot();
        }
        if (countdown > 0)
        {
            countdown -= Time.deltaTime;
        }
    }
}
