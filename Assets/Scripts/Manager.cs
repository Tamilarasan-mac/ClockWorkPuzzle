using System;
using System.Linq;
using UnityEngine;

public class Manager : MonoBehaviour
{
    public Box[] startingBoxs;
    public Box[] allBoxes;
    public float moveSpeed;
    public GameObject winobj;

    public void winCheck()
    {
        for(int i=0;i<startingBoxs.Count();i++)
        {
            Box startingBox=startingBoxs[i];
            string color=startingBox.color;
            while(startingBox.next.isStartBox==false)
            {
                startingBox=startingBox.next;
                if(!color.Equals(startingBox.color)) return;
            }
        }
        win();
    }

    private void win()
    {
        winobj.SetActive(true);
        Debug.Log("you win");
    }
    public void getTargetPosition()
    {
        foreach(Box box in allBoxes) box.isSwapped=false;
        for(int i=0;i<startingBoxs.Count();i++)
        {
            Box startingBox=startingBoxs[i];
            startingBox.getNextBoxPosition();
            while(startingBox.next.isStartBox==false)
            {
                startingBox=startingBox.next;
                startingBox.getNextBoxPosition();
            }
        }
        startmove();
    }

    public void startmove()
    {
        for(int i=0;i<startingBoxs.Count();i++)
        {
            Box startingBox=startingBoxs[i];
            startingBox.moveToTargetPosistion();
            while(startingBox.next.isStartBox==false)
            {
                startingBox=startingBox.next;
                startingBox.moveToTargetPosistion();
            }
        }
        winCheck();
    }

   public void Swapp(Box b1, Box b2)
{
    if (b1 == null || b2 == null || b1 == b2)
        return;

    // Swap start flags
    bool tempStart = b1.isStartBox;
    b1.isStartBox = b2.isStartBox;
    b2.isStartBox = tempStart;

    // Swap array references
    int index1 = Array.IndexOf(startingBoxs, b1);
    int index2 = Array.IndexOf(startingBoxs, b2);

    if (index1 >= 0)
        startingBoxs[index1] = b2;

    if (index2 >= 0)
        startingBoxs[index2] = b1;

    // Swap linked list connections
    SwapLinkedNodes(b1, b2);

    // Swap positions
    Vector2 pos1 = b1.transform.position;
    Vector2 pos2 = b2.transform.position;

    b1.moveToGivenPosition(pos2);
    b2.moveToGivenPosition(pos1);
    winCheck();
}

private void SwapLinkedNodes(Box b1, Box b2)
{
    // Adjacent: b1 -> b2
    if (b1.next == b2)
    {
        Box prev = b1.prev;
        Box next = b2.next;

        if (prev != null) prev.next = b2;
        if (next != null) next.prev = b1;

        b2.prev = prev;
        b2.next = b1;

        b1.prev = b2;
        b1.next = next;
    }
    // Adjacent: b2 -> b1
    else if (b2.next == b1)
    {
        SwapLinkedNodes(b2, b1);
    }
    // Non-adjacent
    else
    {
        Box b1Prev = b1.prev;
        Box b1Next = b1.next;

        Box b2Prev = b2.prev;
        Box b2Next = b2.next;

        if (b1Prev != null) b1Prev.next = b2;
        if (b1Next != null) b1Next.prev = b2;

        if (b2Prev != null) b2Prev.next = b1;
        if (b2Next != null) b2Next.prev = b1;

        b1.prev = b2Prev;
        b1.next = b2Next;

        b2.prev = b1Prev;
        b2.next = b1Next;
    }
}
}
