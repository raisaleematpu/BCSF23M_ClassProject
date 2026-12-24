using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameObject prefabObject;
    public Transform prefabObjectsParent;

    void Awake()
    {
        Debug.Log("On Awake");

        float value = PlayerPrefs.GetFloat("playerSpeed", 10);
        PlayerPrefs.SetFloat("playerSpeed", value);

        //gameObject
        //transform

        GameObject gameObject = GameObject.Instantiate(prefabObject, prefabObjectsParent);
        gameObject.name = "BSCS";
        MoveAction moveObjectScript = gameObject.GetComponent<MoveAction>();

        //moveObjectScript.pos

        Debug.Log(this.transform.localPosition);
        Debug.Log(this.transform.localRotation.eulerAngles);
        Debug.Log(this.transform.localScale);

        //this.transform.chi
    }

    void OnEnable()
    {
        Debug.Log("On OnEnable");
    }

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("On Start");
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("On Update");
    }

    void OnDisable()
    {
        Debug.Log("OnDisable");
    }

    void OnDestroy()
    {
        Debug.Log("OnDestroy");
    }

    void OnTime()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("OnCollisionEnter2D");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("OnTriggerEnter2D");
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        Debug.Log("OnTriggerStay2D");
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("OnTriggerExit2D");
    }
}