using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class ViewPlayerHealth : MonoBehaviour
    {
        [SerializeField] private GameObject healthPointPrefab;
        [SerializeField] private GameObject healthContainer;
        private Stack<GameObject> healthPoints = new Stack<GameObject>();

        public void SpawnHealthPont(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var obj = Instantiate(healthPointPrefab, healthContainer.transform);
                healthPoints.Push(obj);
            }
        }

        public void UpdateHealth(int health)
        {
            if (healthPoints.Count < health) 
                    return;

            for(int i = 0;i < health; i++)
            {
                var obj = healthPoints.Pop();
                obj.transform.GetChild(0).gameObject.SetActive(false);
            }
        }
    }
}