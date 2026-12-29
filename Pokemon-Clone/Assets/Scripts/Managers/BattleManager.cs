using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance;

    private PlayerBase p;
    private CreatureBase player, enemy;
    private Battle_UI battleUI;

    // player input
    private PlayerInputHandler inputManager;
    private bool _prompt;
    private int _switchIndex=1;

    private bool endBattle = false;

    private void Awake()
    {
        //Singleton pattern - make sure only 1 Battle Manager is present at a time
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // called at the start of battle (when the battle scene loads)
    private void Start()
    {
        // get the player
        p = GameObject.FindWithTag("Player").GetComponent<PlayerBase>();

        //Get the battleUI
        battleUI = FindObjectOfType<Battle_UI>(); 

        // player input
        inputManager = p.GetComponentInChildren<PlayerInputHandler>();

        // get the player and enemy creatures
        player = GameObject.FindWithTag("CaughtPokemon").GetComponent<CreatureBase>();
        enemy = GameObject.FindWithTag("WildPokemon").GetComponent<CreatureBase>();

        // set battle positions
        p.transform.position = new Vector3(-5f, 0, -5f);
        player.transform.position = new Vector3(-3, 0, -3);
        enemy.transform.position = new Vector3(6, 0, 2);

        // start battle (transition state)
        player.IsBattling = true;
        enemy.IsBattling = true;

        UpdateUI($"A wild {enemy.Creature.Name} appeared!");
        UpdateUI($"Go {player.Creature.Name}!");


        Debug.Log(player.Creature.Name + ": " + player.Creature.CurrentHealth + "/" + player.Creature.MaxHealth
            + " | " + enemy.Creature.Name + ": " + enemy.Creature.CurrentHealth + "/" + enemy.Creature.MaxHealth);

        // player always goes first (for now)
        player.IsTurn = true;
    }

    // battle ends (player or enemy faints, or run)
    public void End()
    {
        if (endBattle == true) return;

        endBattle = true;
        StartCoroutine(EndCoroutine());
    }

    //Start the coroutine to end the battle. Made this into a coroutine so that we can do things like wait for certain actions
    //To complete before ending the battle.
    private IEnumerator EndCoroutine()
    {
        yield return WaitForUIQueueCompletion();

        // Move this enemy to the scene to destroy it
        // (Currently enemies are always active in the overworld)
        SceneManager.MoveGameObjectToScene(enemy.gameObject, SceneManager.GetActiveScene());

        // Back to idle state
        player.IsBattling = false;

        // Return to overworld
        GameManager.Instance.EventSender.ExitBattleEventSend();
    }

    private IEnumerator WaitForUIQueueCompletion()
    {
        yield return new WaitUntil(() => battleUI.GetUIQueueCount() == 0);


    }
    // pass the turn to the opponent
    public void PassTurn(CreatureBase passer)
    {
        Debug.Log(player.Creature.Name + ": " + player.Creature.CurrentHealth + "/" + player.Creature.MaxHealth
            + " | " + enemy.Creature.Name + ": " + enemy.Creature.CurrentHealth + "/" + enemy.Creature.MaxHealth);

        if (passer.gameObject.CompareTag("CaughtPokemon"))
        {
            // now enemy's turn
            player.IsTurn = false;
            enemy.IsTurn = true;
        }
        else if (passer.gameObject.CompareTag("WildPokemon"))
        {
            // now player's turn
            enemy.IsTurn = false;
            player.IsTurn = true;
        }
    }

    // player's turn
    public void PlayerTurn(CreatureBase attacker)
    {
        if (endBattle == true) return;

        // battle prompt
        if (!_prompt)
        {
            UpdateUI($"What will {attacker.Creature.Name} do? \n" +
                $"F: Fight | P: Switch | C: Catch | R: Run", -1);
        
            _prompt = true;
        }

        if (IsWaitingForUI()) return;

        if (inputManager.PressedFightThisFrame())
        {
            // Fight
            Attack(attacker);
            _prompt = false;
        }

        if (inputManager.PressedSwitchThisFrame())
        {
            // Switch
            CreatureInstance creature = p.GetCreature(_switchIndex);
            if (creature != null)
            {
                // spawn partner creature
                p.SpawnCreature(creature, new Vector3(-3, 0, -3));
                player = GameObject.FindWithTag("CaughtPokemon").GetComponent<CreatureBase>();
                player.Creature = creature;
                player.IsBattling = true;

                UpdateUI($"Go {player.Creature.Name}!");

                Debug.Log(player.Creature.Name + ": " + player.Creature.CurrentHealth + "/" + player.Creature.MaxHealth
                    + " | " + enemy.Creature.Name + ": " + enemy.Creature.CurrentHealth + "/" + enemy.Creature.MaxHealth);

                player.IsTurn = true;
                _switchIndex = _switchIndex == 1 ? 0 : 1;

                Debug.Log(player.StateMachine.CurrentState);
            }
            else
            {
                Debug.Log("No available creatures in party!");
            }
            _prompt = false;
        }

        if (inputManager.PressedCatchThisFrame())
        {
            UpdateUI($"Player used a Pokeball! \n *wobble* \n *wobble*");

            // Catch
            if (Random.Range(0, 2) == 0)
            {
                // Success
                Caught();
            }
            else
            {
                UpdateUI($"Aww! It appeared to be caught!");

                // Pass turn
                PassTurn(attacker);
            }
            _prompt = false;
        }

        if (inputManager.PressedRunThisFrame())
        {
            // Run
            if (Random.Range(0, 2) == 0)
            {
                UpdateUI($"Got away safely!");

                // End Battle
                End();
            }
            else
            {
                UpdateUI($"Couldn't get away!");

                // Pass turn
                PassTurn(attacker);
            }
            _prompt = false;
        }
    }

    // attack the opponent
    public void Attack(CreatureBase attacker)
    {
        if (endBattle == true) return;
        if (IsWaitingForUI()) return;

        CreatureBase receiver = null;

        if (attacker.gameObject.CompareTag("CaughtPokemon"))
        {
            receiver = enemy;
        }
        else if (attacker.gameObject.CompareTag("WildPokemon"))
        {
            receiver = player;
        }

        UpdateUI($"{attacker.Creature.Name} attacks");


        // Deal damage based on strength (atk) stat
        int amount = attacker.Creature.Strength;

        receiver.Creature.Damage(amount);

        if (receiver.Creature.CurrentHealth > 0)
        {
            // Pass turn
            PassTurn(attacker);
        }
        else
        {
            Debug.Log(attacker.Creature.Name + " defeated " + receiver.Creature.Name + "!");
            
            if (attacker.CompareTag("CaughtPokemon"))
            {
                // End Battle
                End();
            }
            else if (attacker.CompareTag("WildPokemon"))
            {
                // Game over
                UpdateUI($"Game Over");
                Debug.Log("game over");

                // End Battle
                End();
                //#if UNITY_EDITOR
                //// Exits Play Mode in the Unity Editor
                //UnityEditor.EditorApplication.isPlaying = false;
                //#else
                //    // Closes the built application
                //    Application.Quit();
                //#endif
            }
        }
    }

    // catch the opponent
    public void Caught()
    {
        UpdateUI($"Gotcha! {enemy.Creature.Name} was caught!");
        Debug.Log("Gotcha! " + enemy.Creature.Name + " was caught!");

        // Add to party
        p.AddCreature(enemy.Creature.CreatureData);

        // End Battle
        End();
    }

    private void UpdateUI(string newText, float timeOnScreen = 1.5f)
    {
        GameManager.Instance.EventSender.OnUpdateBattleTextEventSend(newText, timeOnScreen);
    }

    //Checks to see if the UI text is done updating before moving on with the turn.
    //Player should only be able to act if given permission to
    private bool IsWaitingForUI()
    {
        return battleUI.GetUIQueueCount() > 0 && battleUI.GetUIQueue()[0].timeOnScreen != -1;
    }
}
