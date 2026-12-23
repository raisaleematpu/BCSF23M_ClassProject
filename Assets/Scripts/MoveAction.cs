using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveAction : MonoBehaviour
{
    //[SerializeField]
    public bool shouldPlayOnStart = true;
    public float positionX;
    public float positionY;
    public float duration;
    public float delay = 0;

    Tween moveActionX, moveActionY;

    // Start is called before the first frame update
    void Start()
    {
        moveActionX = transform.DOLocalMoveX(positionX, duration).Pause();
        moveActionX.OnComplete(myCompleteFunction).SetEase(Ease.InOutElastic).SetLoops(-1, LoopType.Yoyo).SetDelay(delay);

        moveActionY = transform.DOLocalMoveY(positionY, duration).Pause();
        moveActionY.OnComplete(myCompleteFunction).SetEase(Ease.InOutElastic).SetLoops(-1, LoopType.Yoyo).SetDelay(delay);

        if (shouldPlayOnStart)
        {
            moveActionX.Play();
            moveActionY.Play();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void myCompleteFunction()
    {
        Debug.Log("Move Action completed");

        //this.transform.localPosition += new Vector3(600,
        //                                            0,
        //                                            0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("OnTriggerEnter2D");

        Debug.Log(gameObject.name + " Killed " + collision.gameObject.name);
        collision.gameObject.transform.DOKill();
        Destroy(collision.gameObject);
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
