using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillCookie : MonoBehaviour
{

    public GameObject textBox;

    public void ClickCookieButton()
    {
        CookieButMORE.CookieCount -= 1;
        CookieButMORE.MooneyCount += 2;

    }

    

   
}
