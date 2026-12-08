using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ObjectPool : Singletone<ObjectPool>
{
    // list of pulled objects
    public List<GameObject> PrefabsForPool;

    // list of the pooled obj
    private List<GameObject> _pooledObjects = new List<GameObject>();


    public GameObject GetGameObjectFromPool(string objName){

        // foreach(GameObject gameObject in PrefabsForPool){
        //     Debug.Log("in prefabs" + gameObject.name);
        // }

        foreach(GameObject gameObject in _pooledObjects){
            Debug.Log("in pool " + gameObject.name);
        }

        // get obj from List
        var instance = _pooledObjects.Find(obj  => obj.name == objName);

        if(instance != null){
            _pooledObjects.Remove(instance);

            instance.SetActive(true);

            return instance;
        }{
            Debug.Log("did not find any in '_pooledObjects'");
        }


        var prefab = PrefabsForPool.Find(obj => obj.name == objName);

        //GameObject prefab = null;

        // foreach(GameObject gameObject in PrefabsForPool){
        //     Debug.Log(gameObject.name);
        //     if (gameObject.name.Equals(objName)){
                
        //         prefab = gameObject;
        //     }
        // }

        if(prefab!=null){
            
            var newInstance = Instantiate(prefab, transform);

            newInstance.transform.localPosition = new Vector3(50, 0, 0);

            newInstance.transform.localRotation = Quaternion.identity;

            newInstance.transform.localScale = Vector3.one;

            newInstance.name = objName;

            _pooledObjects.Add(newInstance);

            return newInstance;
        }else{
            Debug.Log("did not find any in 'prefabs for pool'");
        }

        Debug.LogWarning($"Obj pool don`t have obj with name: {objName}" );
        return null;
    }

    public void PoolObject(GameObject obj){
        obj.SetActive(false);

        if (!_pooledObjects.Contains(obj))
            _pooledObjects.Add(obj);
    }

}
