using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;
using UnityEngine.XR.Interaction.Toolkit;

public class VibrationMnager : MonoBehaviour
{
    public XRDirectInteractor Controller; //Reference to the controllers
    public float MinAmplitude,MaxAmplitude, Duration, Interval; //variables to control haptic feedback
    private Coroutine HeartBeat;
    private Coroutine DiseaseBeat;
    private Coroutine SlowBeat;
    private Coroutine RandomBeat;
    float rnumber;

    // Coroutine Reference
    // Start is called before the first frame update
    void Start()
    {
        // Get the XRDirectInteractor and attatch it to the gameobject
        Controller = GetComponent<XRDirectInteractor>();

        
    }

    //Select Enter event is called when object is grabbed if the coroutine
    //is not running it starts haptic feedback
    public void HapticRoutine(SelectEnterEventArgs start)
    {
        if (HeartBeat == null)
        {
           HeartBeat =  StartCoroutine(StartHapticsPeriod());

        }
    }

    public void HapticDisease(SelectEnterEventArgs Disease)
    {
        if (DiseaseBeat == null)
        {
           DiseaseBeat = StartCoroutine(StartArrythmiaPeriod());
        }
    }

    public void HapticsSlow(SelectEnterEventArgs Slow)
    {
        if(SlowBeat == null)
        {
            SlowBeat = StartCoroutine(SlowArrythmiaPeriod());
        }
    }

    public void RandomHaptic(SelectEnterEventArgs Rand)
    {
        if (RandomBeat == null)
        {
            RandomBeat = StartCoroutine(RandomArrayPeriod());
        }
    }

    //When the object is realeased select is called checks if the couroutine is running
    //if it is stops the couroutine and resets 
    public void StopHapticsRoutine(SelectExitEventArgs stop)
    {
        if (HeartBeat != null)
        {
            StopCoroutine(HeartBeat);
            HeartBeat = null;
        }
    }

    public void StopDiseaseRoutine(SelectExitEventArgs SDisease)
    {
        if (DiseaseBeat != null)
        {
            StopCoroutine(DiseaseBeat);
            DiseaseBeat = null;
        }
    }

    public void StopSlowRoutine(SelectExitEventArgs SSlow)
    {
        if (SlowBeat != null)
        {
            StopCoroutine(SlowBeat);
            SlowBeat = null;
        }
    }

    public void StopRandomRoutine(SelectExitEventArgs SRand)
    {
        if (RandomBeat != null)
        {
            StopCoroutine(RandomBeat);
            RandomBeat = null;
        }
    }

    private void Update()
    {
       rnumber = Random.Range(0.0f, 1.0f); //Generates a random number between 0.0 and 1 and assigns it to "rnumber"
    }

    //Couroutine for the haptic feedback pattern(HeartBeat)
    //first delays for one second and then loops to create the pattern using the interval and duration to wait before sending pattern 
    IEnumerator StartHapticsPeriod()
    {
        var delay = new WaitForSeconds(1f); 
        while (true)
        {
            Controller.SendHapticImpulse(MaxAmplitude, Duration);
            yield return new WaitForSeconds(Duration);
            yield return new WaitForSeconds(Interval);
            Controller.SendHapticImpulse(MinAmplitude, Duration);
            yield return new WaitForSeconds(Duration);
            yield return new WaitForSeconds(Interval*2);

        }
    }

    IEnumerator StartArrythmiaPeriod() // the same as all the other couroutines
    {
        var delay = new WaitForSeconds(1f);
        while (true)
        {
            Controller.SendHapticImpulse(MaxAmplitude, Duration);
            yield return new WaitForSeconds(Duration);
            yield return new WaitForSeconds(Interval);
            Controller.SendHapticImpulse(MinAmplitude, Duration);
            yield return new WaitForSeconds(Duration);
            yield return new WaitForSeconds(Interval - 0.3f);
        }
    }

    IEnumerator SlowArrythmiaPeriod()
    {
        var delay = new WaitForSeconds(1f);
        while (true)
        {
            Controller.SendHapticImpulse(MaxAmplitude, Duration);
            yield return new WaitForSeconds(Duration);
            yield return new WaitForSeconds(Interval);
            Controller.SendHapticImpulse(MinAmplitude, Duration);
            yield return new WaitForSeconds(Duration);
            yield return new WaitForSeconds(Interval + 0.6f);
        }
    }

    IEnumerator RandomArrayPeriod() // the same as all the other couroutines but this one uses "rnumber" instead of interval to generate a random interval
    {

        var delay = new WaitForSeconds(1f);
        while (true)
        {

            Controller.SendHapticImpulse(MaxAmplitude, Duration);
            yield return new WaitForSeconds(Duration);
            yield return new WaitForSeconds(rnumber);
            Controller.SendHapticImpulse(MinAmplitude, Duration);
            yield return new WaitForSeconds(Duration);
            yield return new WaitForSeconds(rnumber);
        }
    }


}
