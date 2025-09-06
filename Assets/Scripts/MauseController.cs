using UnityEngine;

public class MauseController : MonoBehaviour
{
   
    

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButtonDown(0))
        {   
            //mausepozisyonunu alip pixsel seklinde verilen konum versyonunu oyun dunyasindaki versyuonuna dondurulmesine yarar.
            Debug.Log(Camera.main.ScreenToWorldPoint(Input.mousePosition));
        }
















        //if (Input.GetMouseButtonDown(0))
        //{
        //    // 0 mausenin sol tusu
        //    //1 mausenin sag tusu
        //    // 2 mausenin orta scroll
        //    Debug.Log("sol Tus tiklandi");
        //}
    }
}
