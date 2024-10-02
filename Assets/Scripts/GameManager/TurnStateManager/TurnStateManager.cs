using UnityEngine;

public class TurnStateManager : MonoBehaviour
{

    #region Variables 

    #region States

    private TurnBaseState currentState;

    private InactiveState inactiveState = new InactiveState();
    private ActiveState activeState = new ActiveState();

    #endregion


    [SerializeField] private TurnManager.Entity entityType;

    public GameObject gameManager; // Make singleton
    private TurnManager turnManager;


    #endregion


    void Awake()
    {

        turnManager = gameManager.GetComponent<TurnManager>();

    }

    void Update()
    {

        if(turnManager.activeEntity == entityType)
        {
            currentState = activeState;
        }
        else
        {
            currentState = inactiveState;
        }


        currentState.UpdateState(this);

    }
}
