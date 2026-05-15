using ScorchCat;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ScaredyCats
{
    /// <summary>
    /// Central manager responsible for handling player-related systems such as:
    /// - Input
    /// - Inventory
    /// - Party management
    /// - Save/load data
    ///
    /// This object persists between scene loads and acts as a global access point
    /// for player state throughout the game.
    /// </summary>
    public class PlayerManager : MonoBehaviour
    {
        #region Inspector Fields

        [Header("Debug")]
        [Tooltip("Starts the player in the overworld scene for testing purposes.")]
        public bool startingInOverWorld = false;

        [Header("Overworld")]
        public PlayerOverworldManager playerOverWorldManager;
        public GameObject playerOverWorldManagerGameObject;

        #endregion

        #region Singleton

        /// <summary>
        /// Global singleton instance of the PlayerManager.
        /// </summary>
        public static PlayerManager Instance { get; private set; }

        #endregion

        #region Private References

        private PlayerInputManager inputManager;
        private PlayerInventoryManager inventoryManager;
        private PlayerPartyManager partyManager;

        #endregion

        #region Unity Callbacks

        private void Awake()
        {
            // Ensure this object persists across scene changes.
            DontDestroyOnLoad(gameObject);

            // Enforce singleton pattern.
            // Only one PlayerManager should ever exist.
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            // Cache component references.
            inputManager = GetComponent<PlayerInputManager>();
            inventoryManager = GetComponent<PlayerInventoryManager>();
            partyManager = GetComponentInChildren<PlayerPartyManager>();
        }

        private void Start()
        {
            // Provide global references to other core systems.
            PlayerCamera.Instance.playerManager = this;
            PlayerInputManager.Instance.playerManager = this;
            WorldSaveGameManager.Instance.playerManager = this;
        }

        #endregion

        #region Game Setup

        /// <summary>
        /// Initializes a brand-new game by creating default character data.
        /// </summary>
        public void SetupNewGame()
        {
            partyManager.LoadNewGameCharacterData();
        }

        #endregion

        #region Save / Load

        /// <summary>
        /// Saves current player-related data into the provided save structure.
        /// </summary>
        /// <param name="playerSaveData">Reference to the save data object.</param>
        public void SaveGameDataToCurrentPlayerData(ref PlayerSaveData playerSaveData)
        {
            // Save all character and party information.
            partyManager.GetAllCharacterSaveData(ref playerSaveData);

            // Save current scene information.
            Scene activeScene = SceneManager.GetActiveScene();

            playerSaveData.sceneIndex = activeScene.buildIndex;
            playerSaveData.sceneName = activeScene.name;
        }

        /// <summary>
        /// Loads player-related data from the provided save structure.
        /// </summary>
        /// <param name="currentPlayerData">Reference to the loaded save data.</param>
        public void LoadGameDataFromCurrentPlayerData(ref PlayerSaveData currentPlayerData)
        {
            partyManager.LoadCharacterSaveData(currentPlayerData.characters);
        }

        #endregion

        #region Party Accessors

        /// <summary>
        /// Returns the current active party lineup.
        /// </summary>
        public List<AllyCharacterData> GetCurrentPartyLineUp()
        {
            return partyManager.partyLineUp;
        }

        /// <summary>
        /// Gets a party member manager by character name.
        /// </summary>
        /// <param name="characterName">The name of the character.</param>
        public PlayerPartyMemberManager GetPartyMemberByName(string characterName)
        {
            return partyManager.GetPartyMemberByName(characterName);
        }

        /// <summary>
        /// Returns whether the player's party has been fully loaded.
        /// </summary>
        public bool GetPartyLoaded()
        {
            return partyManager.partyLoaded;
        }

        /// <summary>
        /// Returns all party member manager instances.
        /// </summary>
        public List<PlayerPartyMemberManager> GetPartyMemberManagers()
        {
            return partyManager.partyMemberManagers;
        }

        #endregion

        #region Inventory

        /// <summary>
        /// Adds multiple items to the player's inventory.
        /// </summary>
        /// <param name="items">Items to add.</param>
        public void AddToInventory(List<Item> items)
        {
            foreach (Item item in items)
            {
                inventoryManager.AddItemToInventory(item);
            }
        }

        /// <summary>
        /// Removes multiple items from the player's inventory.
        /// </summary>
        /// <param name="items">Items to remove.</param>
        public void RemoveFromInventory(List<Item> items)
        {
            foreach (Item item in items)
            {
                inventoryManager.RemoveItemFromInventory(item);
            }
        }

        #endregion
    }
}