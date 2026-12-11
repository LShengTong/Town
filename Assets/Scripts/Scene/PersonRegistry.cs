using System.Collections.Generic;
using Town.Characters;
using UnityEditor;
using UnityEngine;

namespace Town
{
    public sealed class PersonRegistry : MonoBehaviour
    {
        [SerializeField] private List<Character> persons = new();
        public IReadOnlyList<Character> Persons => persons;

#if UNITY_EDITOR
        [ContextMenu("Refresh Persons")]
        private void RefreshPersons()
        {
            persons.Clear();
            foreach (var person in GetComponentsInChildren<Character>(true))
            {
                persons.Add(person);
            }
        }
#endif

        private void Awake()
        {
            foreach (var person in persons)
                if (person) person.Departed += HandleDeparture;
        }

        private void Start()
        {
            foreach (var person in persons)
            {
                if (!person) continue;
                person.FarmingSpecialization = Random.Range(0.5f, 1.5f);
                person.ResearchSpecialization = Random.Range(0.5f, 1.5f);
            }
        }

        private void OnDestroy()
        {
            foreach (var person in persons)
                if (person) person.Departed -= HandleDeparture;
        }

        private void HandleDeparture(Character person)
        {
            person.Departed -= HandleDeparture;
            persons.Remove(person);
        }
    }
}
