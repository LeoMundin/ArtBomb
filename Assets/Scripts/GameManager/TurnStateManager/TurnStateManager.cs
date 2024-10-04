using UnityEngine;

public class TurnStateManager : MonoBehaviour
{

    #region Variables 

    #region States

    public TurnBaseState currentState;

    ActiveState activeState = new ActiveState();
    InactiveState inactiveState = new InactiveState();

    #endregion


    [SerializeField] private TurnManager.Entity entityType;

    private TurnManager turnManager;

    public bool isActive;

    #endregion


    void Start()
    {
        currentState = inactiveState;
        turnManager = GamaManagerSingleton.Instance.managerObject.GetComponent<TurnManager>();

    }


    void Update()
    {
        currentState.UpdateState(this);

        if(turnManager.activeEntity == entityType)
        {
            currentState = activeState;
            isActive = true;
        }
        else
        {
            currentState = inactiveState;
            isActive = false;
        }



    }
}
