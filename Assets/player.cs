using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
    private float kecepatan = 0f;
    private float maxSpeed = 30f;
    private bool statGas = false;
    private Rigidbody rb;
    public GameObject preDebu;
    private int jmlDebu = 0;
    private float kecputar;

    private GameObject kiridepan;
    private GameObject kanandepan;
    private GameObject kananbelakang;
    private GameObject kiribelakang;
    private float maxsteerangle = 45f;
    // Start is called before the first frame update
    void Start()
    {
        rb = this.GetComponent<Rigidbody>();
        kiridepan = GameObject.Find("kiridepan");
        kiribelakang = GameObject.Find("kiribelakang");
        kanandepan = GameObject.Find("kanandepan");
        kananbelakang = GameObject.Find("kananbelakang");
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.W)){
            statGas = true;
        }
        if(Input.GetKeyUp(KeyCode.W)){
            statGas = false;
        }

        if(Input.GetKey(KeyCode.S)){
            statGas = true;
            kecepatan -= 0.3f;
        }
        if(Input.GetKeyUp(KeyCode.S)){
            statGas = false;
        }

        if(statGas == true){
            kecepatan += 0.1f;
        }
        kecepatan = Mathf.Clamp(kecepatan, -maxSpeed, maxSpeed);

        if(statGas== false){
        kecepatan *= 0.98f;
        }

        Debug.Log(kecepatan);
        this.transform.position += this.transform.forward * kecepatan * Time.deltaTime;
        
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        if(kecepatan >= 2f || kecepatan <= -2f){
            float maxSpeedRotate = Mathf.Clamp(kecepatan/ maxSpeed, -1f, 1f);
            this.transform.Rotate(Vector3.up * h * maxSpeedRotate);
        }
        if (kecepatan >= 2f || kecepatan <= -2f) {
            Vector3 posDebu = this.transform.Find("knalpot").position;
            Instantiate(preDebu, posDebu, Quaternion.identity);
        }

        wheelrotate();
        wheelsteer(h);
    }

    void wheelrotate(){
        kecputar = kecepatan * 20f;
        if(kecepatan >= 2f || kecepatan <= -2f){
            kiridepan.transform.Rotate(Vector3.right * kecputar * Time.deltaTime);
            kanandepan.transform.Rotate(Vector3.right * kecputar * Time.deltaTime);
            kiribelakang.transform.Rotate(Vector3.right * kecputar * Time.deltaTime);
            kananbelakang.transform.Rotate(Vector3.right * kecputar * Time.deltaTime);
        }
    }

    void wheelsteer(float h){

        float steerangle = maxsteerangle * h;
        Quaternion targetrotation = Quaternion.Euler(0f, steerangle, 0f);
        kiridepan.transform.localRotation = Quaternion.Lerp(kiridepan.transform.localRotation, targetrotation, Time.deltaTime * 5f);
        kanandepan.transform.localRotation = Quaternion.Lerp(kanandepan.transform.localRotation, targetrotation, Time.deltaTime * 5f);
        
    }

    
}
        

