using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Singletone<T> : MonoBehaviour where T : MonoBehaviour
{
   private static T _instance;

   public static T Instance{
        get{
            return _instance;
        }
   }

   public void Awake(){
        _instance = (T)(object) this;
    }
}
