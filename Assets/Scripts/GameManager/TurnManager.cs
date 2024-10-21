using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{

    #region Variables

    [SerializeField] private Entity[] _entityTypesInScene;
    [SerializeField] private Text _currentEntityUIElement;
    [SerializeField] private int _turnIndex;

    public enum Entity
    {
        Player,
        Enemy,
    }
    public Entity _activeEntity = 0;

    // Stores type of entity and number of turns for each entity type
    private Dictionary<Entity,int> turnSlots = new Dictionary<Entity,int>();

    private int numTurnsForActiveEntityType;


    #endregion

    private void Awake()
    {

        if (_entityTypesInScene == null)
        {
            Debug.LogError(string.Format("There are no entities in the scene, please fill the array with values"));
        }
        else
        {
            // Fills the Dictionary with as many slots as their are entity types in the scene
            foreach (var entity in _entityTypesInScene)
            {
                turnSlots.Add(entity, 0);
            }
        }
    }

    private void Update()
    {


        // Updates UI
        _currentEntityUIElement.text = _activeEntity.ToString();

    }

    private void ProgressTurnSlot()
    {
        // passes the turn order to the next entity slot
        _turnIndex++;


        if (_turnIndex >= _entityTypesInScene.Length) _turnIndex = 0;

        // Sets the active entity to the current turn slot entity
        _activeEntity = turnSlots.ElementAt(_turnIndex).Key;

        // sets the number of turns to the the value of that entity type
        numTurnsForActiveEntityType = turnSlots[_activeEntity];
    }

    public void IncrementEntityTypeTurns(Entity entitySlot)
    {

        if (turnSlots == null)
        {
            Debug.LogError(string.Format("Turn slots are empty ensure that 'Entity Types In Scene' is not empty"));
        }

        // for each of the slots in the turn order
        turnSlots[entitySlot] += 1;

    }

    public void OnProgressTurnOrder()
    {

        // if the entity typed passed has more than 0 turns left
        if (numTurnsForActiveEntityType > 0)
        {
            // Dectement the number of 
            numTurnsForActiveEntityType--;
        }
        else 
        {
            // if there are no more active turns left, pass the active slot to the next entity type
            ProgressTurnSlot();
        }

    }

    
}
