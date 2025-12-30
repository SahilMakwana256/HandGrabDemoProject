using UnityEngine;

public class HandPinchButton : MonoBehaviour
{
    public OVRHand hand;
    public OVRHand.HandFinger finger = OVRHand.HandFinger.Index;

    private bool lastState = false;

    public bool GetPinchDown()
    {
        bool current = hand.GetFingerIsPinching(finger);
        bool down = !lastState && current;
        lastState = current;
        return down;
    }

    public bool GetPinchUp()
    {
        bool current = hand.GetFingerIsPinching(finger);
        bool up = lastState && !current;
        lastState = current;
        return up;
    }

    public bool GetPinch()
    {
        return hand.GetFingerIsPinching(finger);
    }
}
