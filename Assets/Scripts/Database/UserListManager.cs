using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class UserListManager : MonoBehaviour
{
    public Transform content;
    public GameObject userRowPrefab;

    private DatabaseManager db;

    void Start()
    {
        db = new DatabaseManager();
        CargarUsuarios();
    }

    public void CargarUsuarios()
    {
        foreach (Transform child in content)
            Destroy(child.gameObject);

        List<string> users = db.GetAllUsers();

        foreach (string username in users)
        {
            GameObject row = Instantiate(userRowPrefab, content);

            TMP_Text text = row.transform.Find("UsernameText").GetComponent<TMP_Text>();
            text.text = username;

            Button deleteBtn = row.transform.Find("DeleteButton").GetComponent<Button>();

            deleteBtn.onClick.AddListener(() =>
            {
                BorrarUsuario(username);
            });
        }
    }

    public void BorrarUsuario(string username)
    {
        db.DeleteUser(username);
        CargarUsuarios();
    }

    public void TogglePanel()
    {
        bool nuevoEstado = !gameObject.activeSelf;
        gameObject.SetActive(nuevoEstado);

        if (nuevoEstado)
            CargarUsuarios();
    }
}