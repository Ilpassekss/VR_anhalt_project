using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PanelManager : Singletone<PanelManager>
{
    private ObjectPool objPool;

    private readonly List<PanelInstanceModel> listOfInstances = new();

    [SerializeField] private bool autoRegisterActivePanel = true;

    private void Start()
    {
        objPool = ObjectPool.Instance;

        if (autoRegisterActivePanel)
            RegisterExistingActivePanel();
    }

    private void RegisterExistingActivePanel()
    {
        var activeConfigs = FindObjectsOfType<PanelConfig>(includeInactive: false)
                            .Where(c => c.gameObject.activeInHierarchy)
                            .ToList();

        if (activeConfigs.Count == 0) return;

        var top = activeConfigs.OrderBy(c => c.transform.GetSiblingIndex()).Last();

        listOfInstances.Clear();
        listOfInstances.Add(new PanelInstanceModel
        {
            PanelID = top.PanelID,
            PanelInstance = top.gameObject
        });

        Debug.Log($"[PanelManager] Registered initial panel: {top.PanelID}");
    }

    public void showPanel(string panelID, PanelShowBehaviour showBehaviour = PanelShowBehaviour.HIDE_PREVIOUS)
    {
        if (objPool == null)
            objPool = ObjectPool.Instance;

        if (objPool == null)
        {
            Debug.LogError("[PanelManager] ObjectPool instance is missing.");
            return;
        }

        GameObject panelInstance = objPool.GetGameObjectFromPool(panelID);

        if (panelInstance != null)
        {
            if (showBehaviour == PanelShowBehaviour.HIDE_PREVIOUS && getAmountPanelInQueue() > 0)
            {
                var lastPanel = getLastPanel();
                if (lastPanel != null)
                {
                    objPool.PoolObject(lastPanel.PanelInstance);
                }
            }

            listOfInstances.Add(new PanelInstanceModel
            {
                PanelID = panelID,
                PanelInstance = panelInstance
            });
        }
        else
        {
            Debug.LogWarning($"Panel with id: {panelID}, is not found");
        }
    }

    public void HideLastPanel()
    {
        if (anyPanelShowing())
        {
            var lastPanel = getLastPanel();
            listOfInstances.Remove(lastPanel);
            objPool.PoolObject(lastPanel.PanelInstance);

            if (getAmountPanelInQueue() > 0)
            {
                lastPanel = getLastPanel();
                if (lastPanel != null && !lastPanel.PanelInstance.activeInHierarchy)
                    lastPanel.PanelInstance.SetActive(true);
            }
        }
    }

    PanelInstanceModel getLastPanel(){
        return listOfInstances[listOfInstances.Count - 1];
    }


    public bool anyPanelShowing(){
        return getAmountPanelInQueue() > 0;
    }

    public int getAmountPanelInQueue(){
        return listOfInstances.Count;
    }

    public void Clear()
    {
        listOfInstances.Clear();
    }
}
