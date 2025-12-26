using Ui;
using UnityEngine;
using System.Collections.Generic;
using ResourceSystem;
using ResourceSystem.Data;
using static UnityEngine.Rendering.DebugUI;

namespace Core
{
    public class Bootstrapper : MonoBehaviour
    {
        [SerializeField] private Game game;
        [SerializeField] private TimerController timerController;
        [SerializeField] private GameOverController gameOverController;
        [SerializeField] private List<ResourceButton> resourceButtons;
        private List<Resource> _resources;

        private void Awake()
        {
            if (Game.Instance == null)
            {
                var instance = Instantiate(game, gameObject.transform);
                instance.Init(timerController, gameOverController);
            }

            ResourceDataService.Init();
            ResourceViewService.Init();

            _resources = new List<Resource>
            {
                new Resource(ResourceType.PLUTONIUM),
                new Resource(ResourceType.RADIUM),
                new Resource(ResourceType.NEPTUNIUM),
                new Resource(ResourceType.URANIUM),
            };

            for (int i = 0; i < resourceButtons.Count; i++)
            {
                if (i >= _resources.Count)
                {
                    resourceButtons[i].Init(_resources[i - _resources.Count]);
                }

                resourceButtons[i].Init(_resources[i]);
            }
        }
    }
}