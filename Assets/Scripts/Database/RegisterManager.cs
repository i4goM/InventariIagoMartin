using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class RegisterManager : MonoBehaviour
{
    [SerializeField] public GameObject PopUpPrefab;

    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_Text mensaje;

    public AvatarSelector avatarSelector;

    private DatabaseManager db;

    void Start()
    {
        db = new DatabaseManager();
    }

    public void Registrar()
    {
        string user = usernameInput.text;
        string pass = passwordInput.text;
        int avatarId = avatarSelector.GetSelectedAvatar();

        if (user == "" || pass == "")
        {
            PopUpPrefab.SetActive(true);
            mensaje.text = "Rellena todos los campos";
            return;
        }

        if (pass.Length < 8)
        {
            PopUpPrefab.SetActive(true);
            mensaje.text = "La contraseña debe tener mas de 8 caracteres";
            return;
        }

        bool ok = db.Registrar(user, pass, avatarId);

        if (ok)
        {
            PopUpPrefab.SetActive(true);
            mensaje.text = "Usuario creado. Redirigiendo al Login, por favor espere...";
            Invoke(nameof(IrALogin), 2f);
        }
        else
        {
            PopUpPrefab.SetActive(true);
            mensaje.text = "Este usuario ya existe.";
        }
    }

    void IrALogin()
    {
        SceneManager.LoadScene("Login");
    }
}
