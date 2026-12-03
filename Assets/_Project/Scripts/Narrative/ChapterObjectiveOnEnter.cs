using UnityEngine;

namespace MUUKIA
{
    /// <summary>Activa el objetivo ScriptableObject de la escena al comenzar su recorrido.</summary>
    public sealed class ChapterObjectiveOnEnter : MonoBehaviour
    {
        [SerializeField] private ObjectiveDefinitionSO objective;

        public void Configure(ObjectiveDefinitionSO value) => objective = value;

        private void Start()
        {
            if (objective != null) ObjectiveSystem.EnsureInstance().ActivateObjective(objective, setAsPrimary: true);
        }
    }
}
