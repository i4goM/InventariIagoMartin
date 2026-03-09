using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    public Image icon;
    public TMP_Text cantidadText;

    private int objetoId;
    private InventoryManager manager;

    public void Setup(Sprite sprite, int cantidad, int id, InventoryManager invManager)
    {
        icon.sprite = sprite;
        cantidadText.text = cantidad.ToString();

        objetoId = id;
        manager = invManager;
    }

    public void Aumentar()
    {
        manager.ModificarCantidad(objetoId, 1);
    }

    public void Disminuir()
    {
        manager.ModificarCantidad(objetoId, -1);
    }

    public void Eliminar()
    {
        manager.EliminarObjeto(objetoId);
    }
}