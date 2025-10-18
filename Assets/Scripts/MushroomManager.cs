using System.Collections.Generic;
using UnityEngine;

public class MushroomManager : MonoBehaviour
{
    public static MushroomManager Instance;
    private List<MushroomFollower> mushrooms = new List<MushroomFollower>();
    public int maxMushrooms = 7; // Максимальное число грибочков в цепочке
    public int mr = 0;
    private Transform player;

    void Awake()
    {
        Instance = this;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Plazer");
        if (playerObj != null)
            player = playerObj.transform;
        else
            Debug.LogError("Не найден объект с тегом 'Plazer'!");
    }

    public void AddMushroom(Transform mushroomTransform, float followSpeed, float followDistance)
    {
        if (mushrooms.Count >= maxMushrooms)
        {
            Debug.Log("Достигнут лимит грибочков.");
            return;
        }

        MushroomFollower follower = mushroomTransform.gameObject.AddComponent<MushroomFollower>();
        int chainIndex = mushrooms.Count + 1;
        follower.Initialize(player, followSpeed, followDistance, chainIndex);

        mr =+1;
        mushrooms.Add(follower);

        // Обновляем UI-счётчик
        GameManager.Instance.UpdateMushroomCount(mushrooms.Count);

        Debug.Log(mushroomTransform.name + " добавлен в цепочку, индекс: " + chainIndex);
    }

    public void ClearMushrooms()
    {
        foreach (MushroomFollower mush in mushrooms)
        {
            if (mush != null)
                Destroy(mush.gameObject);
        }
        mushrooms.Clear();

        // Обновляем UI-счётчик
        GameManager.Instance.UpdateMushroomCount(0);
    }
}
