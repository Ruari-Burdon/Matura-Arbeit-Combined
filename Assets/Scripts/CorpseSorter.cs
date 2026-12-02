using UnityEngine;
// dead enemies move to layer behind living ones (stops overlap or texture fighting)
public class CorpseSorter : MonoBehaviour
{
    [SerializeField] int corpseOrderOffset = -1;

    void OnEnable()
    {
        Enemy.AnyEnemyDied += OnEnemyDied;
    }

    void OnDisable()
    {
        Enemy.AnyEnemyDied -= OnEnemyDied;
    }

    void OnEnemyDied(Enemy enemy)
    {
        foreach (SpriteRenderer sr in enemy.GetComponentsInChildren<SpriteRenderer>(true))
        {
            sr.sortingOrder += corpseOrderOffset;
        }
    }
}