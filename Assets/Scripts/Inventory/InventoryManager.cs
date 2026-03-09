using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public Transform content;
    public GameObject slotPrefab;

    public Sprite iconoDinero;
    public Sprite iconoLibro;
    public Sprite iconoPastilla;

    private DatabaseManager db;
    private int userId;

    void Start()
    {
        db = new DatabaseManager();
        userId = db.GetUserId(SessionManager.Instance.username);
        CargarInventario();
    }

    public void AddItem(int objetoId)
    {
        db.AddItem(userId, objetoId);
        CargarInventario();
    }

    public void VaciarInventario()
    {
        db.ClearInventario(userId);
        CargarInventario();
    }

    public void ModificarCantidad(int objetoId, int cambio)
    {
        var items = db.GetInventario(userId);

        foreach (var item in items)
        {
            if (item.objetoId == objetoId)
            {
                int nuevaCantidad = item.cantidad + cambio;

                if (nuevaCantidad <= 0)
                {
                    db.DeleteItem(userId, objetoId);
                }
                else
                {
                    db.UpdateItemCantidad(userId, objetoId, nuevaCantidad);
                }

                break;
            }
        }

        CargarInventario();
    }

    public void EliminarObjeto(int objetoId)
    {
        db.DeleteItem(userId, objetoId);
        CargarInventario();
    }

    void CargarInventario()
    {
        if (content == null || slotPrefab == null) return;

        foreach (Transform child in content)
            Destroy(child.gameObject);

        List<InventoryItem> items = db.GetInventario(userId);
        if (items == null) return;

        foreach (InventoryItem item in items)
        {
            GameObject nuevo = Instantiate(slotPrefab, content);
            InventorySlotUI slotUI = nuevo.GetComponent<InventorySlotUI>();

            if (slotUI != null)
            {
                // Pilla el sprite correcto según el ID o nombre
                Sprite spriteAUsar = null;
                if (item.objetoId == 1) spriteAUsar = iconoDinero;
                else if (item.objetoId == 2) spriteAUsar = iconoPastilla;
                else if (item.objetoId == 3) spriteAUsar = iconoLibro;

                slotUI.Setup(spriteAUsar, item.cantidad, item.objetoId, this);
            }
        }
    }
}