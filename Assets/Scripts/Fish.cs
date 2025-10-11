using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class Fish : MonoBehaviour
{


    [SerializeField]
    Transform[] possibleTargets; //array of spots the spider can idle between

    [SerializeField]
    float lerpTimeMax; //appr. how long we want a lerp to last

    [SerializeField]
    AnimationCurve idleWalkCurve; //anim curve to add easing to the lerp

    [SerializeField]
    float hungerStep; //max time we want to wait to deincrement hunger

    Transform target = null; //current spot we're moving towards
    Vector3 startPos = Vector3.zero; //current spot we're moving from

    //count of current lerp progress
    float lerpTime;

    [SerializeField]
    float speed;

    bool changeDir = true;

    [SerializeField]
    GameObject corpsePrefab;

    [SerializeField]
    GameObject eggPrefab;

    [SerializeField]
    GameObject wastePrefab;

    //enum is like a custom variable type
    //we're using it to make states for our spider's behavior
    enum FishStates
    {
        eating,
        laying,
        dying,
        idling
    }

    //current state
    FishStates state = FishStates.idling;

    //timer that'll count down for hunger
    float hungerTime;
    //hunger stat
    float hungerVal = 20f;

    //list for food currently in the scene
    List<GameObject> allFood = new List<GameObject>();

    //holds which game object the spider has touched
    GameObject touchingObj;

    float reproductionTimer = 0f;
    float finish = 25f;

    void Start()
    {
        hungerTime = hungerStep; //reset our hunger timer
    }

    void Update()
    {
        //hungerText.text = hungerVal.ToString();
        //switch statement for our statement
        //cleaner way of checking the same condition
        if (hungerVal < 0) {
            GameObject [] waste = GameObject.FindGameObjectsWithTag("shrimp");
            GameObject [] shrimpCorpse = GameObject.FindGameObjectsWithTag("dead");
            GameObject[] objectsWithTag = waste.Concat(shrimpCorpse).ToArray();
            if (objectsWithTag.Length == 0) {
                allFood = null;
                state = FishStates.dying;
            }
        }
        if (hungerVal > 0) {
             hungerVal -= 1f * Time.deltaTime;
        }

        reproductionTimer += Time.deltaTime;
        switch (state)
        {
            case FishStates.idling: //if we're in the idle state
                RunIdle(); //run idle code
                break;
            case FishStates.eating: //if we're in the eating state
                RunEat(); //run eating code
                break;
            case FishStates.laying:
                Laying();
                break;
            case FishStates.dying:
                Die();
                break;
            default:
                break;
        }
    }

    void Laying() {
        Instantiate(eggPrefab,transform.position,Quaternion.identity);
        state = FishStates.idling;
    }

    void Die() {
        Instantiate(corpsePrefab,transform.position,Quaternion.identity);
        Destroy(gameObject);
    }

    void RunIdle()
    {
        StepNeeds();

        if (hungerVal <= 0) {
            GameObject [] waste = GameObject.FindGameObjectsWithTag("shrimp");
            GameObject [] shrimpCorpse = GameObject.FindGameObjectsWithTag("dead");
            GameObject[] objectsWithTag = waste.Concat(shrimpCorpse).ToArray();
            if (objectsWithTag.Length == 0) {
                state = FishStates.dying;
            }
            if (possibleTargets.Length < objectsWithTag.Length) {
                for (int i = 0; i < possibleTargets.Length; i++)
                {
                    possibleTargets[i] = objectsWithTag[i].transform;
                }
            }
            else {
                for (int i = 0; i < objectsWithTag.Length; i++)
                {
                    possibleTargets[i] = objectsWithTag[i].transform;
                }
            }

            if (target == null)
            { //if we do not have a target to move to
                int newTarget = Random.Range(0, possibleTargets.Length);
                if (possibleTargets[newTarget] != null) {
                    target = possibleTargets[newTarget];
                    startPos = transform.position;
                    lerpTime = 0;
                } 
            }
            else
            { 
                state = FishStates.eating;
            } 
        }
        else {
            startPos = transform.position;
            transform.position = IdleMove();
        }
    }

    void RunEat() {
        GameObject [] waste = GameObject.FindGameObjectsWithTag("shrimp");
        GameObject [] shrimpCorpse = GameObject.FindGameObjectsWithTag("dead");
        GameObject[] objectsWithTag = waste.Concat(shrimpCorpse).ToArray();
        if (objectsWithTag.Length == 0) {
            state = FishStates.dying;
        }
        transform.position = Move(); //move to food
        startPos = transform.position;
        changeDir = true;

        if(touchingObj != null){ //if we're touching a game object
            if(touchingObj.tag == "shrimp" || touchingObj.tag == "dead" ){  //and that object is tagged as food
                Debug.Log("collision!");
                hungerVal = 20; //reset our hunger
                Destroy(touchingObj); //destroy that food
                touchingObj = null; //empty our food tracking variable
                target = null; //empty our movement target
                int chance = Random.Range(0,2);
                if (chance == 0) { //50% chance to release waste
                     Instantiate(wastePrefab, transform.position,Quaternion.identity); //release waste after eating
                }
                state = FishStates.idling; //switch the state to idle
            }
        }
        else {
            state = FishStates.idling;
        }
        
    }

    void StepNeeds(){
        hungerTime -= Time.deltaTime; //deincrement the hunger timer
        if(hungerTime <= 0){ //if the hunger timer gets to 0
            hungerVal--; //decrease our hunger stat
            hungerTime = hungerStep; //reset the hunger timer
        }
    }

    Vector3 Move(){
        if (target == null) {
            state = FishStates.idling;
        }
        lerpTime += Time.deltaTime; //increase progress by delta time (time b/t frames)
        float percent = idleWalkCurve.Evaluate(lerpTime/lerpTimeMax); //from progress on curve
        Vector3 newPos = Vector3.LerpUnclamped(startPos, target.position, percent); //find current lerped position
        Vector3 randDir = new Vector3(1, 0);
        if (newPos.x > startPos.x) { //going in positive direction
            randDir = new Vector3(-1, 0);
        }
        randDir.Normalize();
        transform.right = randDir;
        return newPos; //return the new position
    }

    void OnTriggerEnter2D(Collider2D col){
        if(col != null) touchingObj = col.gameObject; 
        if (reproductionTimer > finish && hungerVal > 0 && col.gameObject.CompareTag("nest")) {
            reproductionTimer = 0;
            state = FishStates.laying;
        }
        //if we touch something, set the var to whatever that thing is
    }

    void OnTriggerExit2D(Collider2D col){
        if(col != null) { //if we stop touching something 
            if(col.gameObject == touchingObj) touchingObj = null; //AND that thing is being tracked, clear the touching tracking var
        }
    }

    float randX = 0.0f;
    float randY = 0.0f;
    Vector3 IdleMove()
    {
        if (lerpTime >= 2.0) {
                changeDir = true;
                lerpTime = 0;
        }

        if (changeDir) {
            
            randX = Random.Range(-1, 1);
            randY = Random.Range(-1, 1);
            randX = randX + Random.Range(-5, 5);
            randX = randX * 4;
            randY = randY + Random.Range(-1, 2);
            randY = randY * 2;

            //directional stuff
            Vector3 randDir = new Vector3(1, 0);
            if (randX > startPos.x) { //going in positive direction
                randDir = new Vector3(-1, 0);
            }
            randDir.Normalize();
            transform.right = randDir;
            
            changeDir = false; //proceed to actual movement:
        }
        if (!changeDir) {
            lerpTime += Time.deltaTime; //increase progress by delta time (time b/t frames)
            float percent = idleWalkCurve.Evaluate(lerpTime/lerpTimeMax); 
            Vector3 refPos = new Vector3(randX, randY, 0f); 
            Vector3 newPos = Vector3.LerpUnclamped(startPos, refPos, percent);
            return newPos; //return the new position
        }
        return startPos;
       
    }
}
