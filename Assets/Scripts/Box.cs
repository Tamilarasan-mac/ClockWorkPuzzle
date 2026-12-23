using System.Collections;
using NUnit.Framework;
using UnityEngine;

public class Box : MonoBehaviour
{
    public Box next,prev;
    public bool isStartBox;
    public Manager manager;
    public SwapButton swapButton;

    public string color;

    private Vector2 nextposition;

    public bool isSwapped;

    public void getNextBoxPosition()
    {
        nextposition=next.transform.position;
        if(next.swapButton!=null && next.isSwapped==false)
        {
            isSwapped=true;
            swapButton=next.swapButton;
            next.swapButton=null;
            int index=swapButton.boxes.IndexOf(next);
            swapButton.boxes[index]=this;
        }
    }

    public void moveToTargetPosistion()
    {
        StartCoroutine(move());
    }
    IEnumerator move()
    {
        while(Vector2.Distance(transform.position,nextposition)>0.1f)
        {
            transform.position=Vector2.MoveTowards(transform.position,nextposition,manager.moveSpeed*Time.deltaTime);
            yield return null;
        }
        transform.position=nextposition;
    }

    public void moveToGivenPosition(Vector2 position)
    {
        nextposition=position;
        moveToTargetPosistion();
    }
}
