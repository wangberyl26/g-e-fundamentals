using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;

public class CountdownChallenge : MonoBehaviour
{
    private int  counter = 10;
    private float waitTime = 1.0f;
    private float timer = 0.0f;

    private bool alternate = true;

    GameObject sphere;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sphere = GameObject.Find("TimerSphere");
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= waitTime){
            if (counter <= 0){
                Debug.Log("TIMES UP");
                sphere.transform.localScale = new UnityEngine.Vector3(.00000001f,.00000001f,.00000001f);
            } else {
                Debug.Log("Time left: " + counter);
                if (alternate)
                {
                    sphere.transform.localScale += new UnityEngine.Vector3(.005f,.005f,.005f);
                } else
                {
                    sphere.transform.localScale -= new UnityEngine.Vector3(.005f,.005f,.005f);
                }
                alternate = !alternate;
                counter--;
            }
            timer -= waitTime;
        }
    }
    
}
