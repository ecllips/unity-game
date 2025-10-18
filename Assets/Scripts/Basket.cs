using UnityEngine;

public class Basket : MonoBehaviour
{
    public GameObject collectionEffectPrefab;
    // Метод, вызываемый при клике по корзине
     public void OnBasketActivated()
    {
        // Запускаем VFX-эффект: создаём его экземпляр на позиции корзины
        if (collectionEffectPrefab != null)
        {
            Instantiate(collectionEffectPrefab, transform.position, Quaternion.identity);
        }
    }
    void OnMouseDown()
    {
        OnBasketActivated();
        // При клике вызываем сбор грибочков в корзину
        CollectMushroomsInBasket();
    }

    void CollectMushroomsInBasket()
    {
        // Вызываем метод в MushroomManager, который очищает список грибочков
        // и, например, уничтожает их объекты
        if (MushroomManager.Instance != null)
        {
            MushroomManager.Instance.ClearMushrooms();
            Debug.Log("Грибочки собраны в корзину!");
        }
    }
}
