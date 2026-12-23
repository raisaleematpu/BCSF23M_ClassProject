using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveObject : MonoBehaviour
{
    Tween moveAction;

    // Start is called before the first frame update
    void Start()
    {
        moveAction = transform.DOLocalMoveX(600, 2).Pause().From();
        moveAction.OnComplete(myCompleteFunction).SetEase(Ease.InBounce).SetLoops(0, LoopType.Yoyo).SetDelay(2);
        //transform.DORestart();
        //DOTween.Play(this.gameObject);
        moveAction.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (moveAction.IsPlaying())
        {
            Debug.Log("Move Action Playing");
        }
    }

    void myCompleteFunction()
    {
        Debug.Log("Move Action completed"); 

        this.transform.localPosition += new Vector3(600,
                                                    0,
                                                    0);
    }
}