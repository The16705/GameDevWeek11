using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cam : MonoBehaviour
{
    [SerializeField] GameObject mobilHero;
    Vector3 offset;

    // Start is called before the first frame update
    void Start()
    {
        this.transform.rotation = mobilHero.transform.rotation;
    }

    // Update is called once per frame
   void LateUpdate()
    {
    offset = mobilHero.transform.forward * -5f;
    offset += mobilHero.transform.up * 1.5f;
    this.transform.position = mobilHero.transform.position + offset;
    this.transform.LookAt(mobilHero.transform);
    }

}
