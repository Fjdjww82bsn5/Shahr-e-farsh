using UnityEngine;
namespace ShahrEFarsh
{
    /// <summary>Compatibility wrapper; detailed procedural blockout is created by CharacterBlockoutFactory.</summary>
    public static class PejmanBlockoutVisual
    {
        public static GameObject Create(Vector3 position, Transform player) => CharacterBlockoutFactory.CreatePejman(position, player);
    }
}
