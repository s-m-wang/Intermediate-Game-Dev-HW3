using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Shrimp : MonoBehaviour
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
    enum ShrimpStates
    {
        eating,
        laying,
        dying,
        idling
    }

    //current state
    ShrimpStates state = ShrimpStates.idling;

    //timer that'll count down for hunger
    float hungerTime;
    //hunger stat
    float hungerVal = 10;

    //list for food currently in the scene
    List<GameObject> allFood = new List<GameObject>();

    //holds which game object the spider has touched
    GameObject touchingObj;

    float reproductionTimer = 0f;
    float finish = 15f;

    void Start()
    {
        FindAllFood(); //find all food objs in the scene
        hungerTime = hungerStep; //reset our hunger timer
    }

    void Update()
    {
        //hungerText.text = hungerVal.ToString();
        //switch statement for our statement
        //cleaner way of checking the same condition
        if (hungerVal > 0) {
             hungerVal -= 1f * Time.deltaTime;
        }

        reproductionTimer += Time.deltaTime;
        if (reproductionTimer > finish && hungerVal > 0) {
            reproductionTimer = 0;
            state = ShrimpStates.laying;
        }

        if (hungerVal <= 0) {
            GameObject[] objectsWithTag = GameObject.FindGameObjectsWithTag("food");
            if (objectsWithTag.Length == 0) {
                state = ShrimpStates.dying;
            }
        }
        //dies if there's too much waste in tank:
        GameObject[] waste = GameObject.FindGameObjectsWithTag("waste");
        if (waste.Length > 150) {
            state = ShrimpStates.dying;
        }

        switch (state)
        {
            case ShrimpStates.idling: //if we're in the idle state
                RunIdle(); //run idle code
                break;
            case ShrimpStates.eating: //if we're in the eating state
                RunEat(); //run eating code
                break;
            case ShrimpStates.laying:
                Laying();
                break;
            case ShrimpStates.dying:
                Die();
                break;
            default:
                break;
        }
    }

    void Laying() {
        //Instantiate(eggPrefab,transform.position,Quaternion.identity);
        Instantiate(eggPrefab,transform.position,Quaternion.identity);
        state = ShrimpStates.idling;
    }

    void Die() {
        Instantiate(corpsePrefab,transform.position,Quaternion.identity);
        Destroy(gameObject);
    }

    void RunIdle()
    {
        StepNeeds();

        if (hungerVal <= 0) {

            GameObject[] objectsWithTag = GameObject.FindGameObjectsWithTag("food");
            if (objectsWithTag.Length == 0) {
                state = ShrimpStates.dying;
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
                state = ShrimpStates.eating;
            } 
        }
        else {
            startPos = transform.position;
            transform.position = IdleMove();
        }
    }

    void RunEat() {
        GameObject[] objectsWithTag = GameObject.FindGameObjectsWithTag("food");
        if (objectsWithTag.Length == 0) {
            state = ShrimpStates.dying;
        }
        transform.position = Move(); //move to food
        startPos = transform.position;
        changeDir = true;

        if(touchingObj != null){ //if we're touching a game object
            if(touchingObj.tag == "food"){  //and that object is tagged as food
                allFood.Remove(touchingObj); //remove that food from the food list
                hungerVal = 10; //reset our hunger
                Destroy(touchingObj); //destroy that food
                touchingObj = null; //empty our food tracking variable
                target = null; //empty our movement target
                int chance = Random.Range(0,3);
                if (chance == 0) { //50% chance to release waste
                     Instantiate(wastePrefab, transform.position,Quaternion.identity); //release waste after eating
                }
                state = ShrimpStates.idling; //switch the state to idle
            }
        }
        else {
            state = ShrimpStates.idling;
        }
        
    }

    void StepNeeds(){
        hungerTime -= Time.deltaTime; //deincrement the hunger timer
        if(hungerTime <= 0){ //if the hunger timer gets to 0
            hungerVal--; //decrease our hunger stat
            hungerTime = hungerStep; //reset the hunger timer
        }
    }

    void FindAllFood(){
        allFood.AddRange(GameObject.FindGameObjectsWithTag("food")); //find all objs tagged food and put them in a list
    }


    Vector3 Move(){
        if (target == null) {
            state = ShrimpStates.idling;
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
        if(col != null) touchingObj = col.gameObject; //if we touch something, set the var to whatever that thing is
    }

    void OnTriggerExit2D(Collider2D col){
        if(col != null) { //if we stop touching something 
            if(col.gameObject == touchingObj) touchingObj = null; //AND that thing is being tracked, clear the touching tracking var
        }
    }

    void FindNewDir()
    {
        float randX = Random.Range(-1, 1);
        float randY = Random.Range(-1, 1);
        Vector3 randDir = new Vector3(randX, randY);
        randDir.Normalize();
        transform.up = randDir;
        GetComponent<SpriteRenderer>().flipY = true;
    }

    float randX = 0.0f;
    float randY = 0.0f;
    Vector3 IdleMove()
    {
        if (lerpTime >= 1.0) {
                changeDir = true;
                lerpTime = 0;
        }

        if (changeDir) {
            
            randX = Random.Range(-1, 1);
            randY = Random.Range(-1, 1);
            randX = randX + Random.Range(-5, 5);
            randX = randX * 5;
            randY = randY + Random.Range(-1, 2);
            randY = randY * 5;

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
