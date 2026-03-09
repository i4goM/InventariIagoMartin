using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    [SerializeField] public GameObject PopUpPrefab;

    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_Text mensaje;

    private DatabaseManager db;

    void Start()
    {
        db = new DatabaseManager();
    }

    public void Login()
    {
        string user = usernameInput.text;
        string pass = passwordInput.text;

        if (user == "" || pass == "")
        {
            PopUpPrefab.SetActive(true);
            mensaje.text = "Rellena todos los campos";
            return;
        }

        bool ok = db.Login(user, pass);

        if (ok)
        {
            SessionManager.Instance.username = user;
            SessionManager.Instance.avatarId = db.GetAvatarId(user);
            PopUpPrefab.SetActive(true);
            mensaje.text = "Login correcto. Redirigiendo a la pagina principal, por favor espere...";
            Invoke(nameof(IrAlIndex), 2f);
        }
        else
        {
            PopUpPrefab.SetActive(true);
            mensaje.text = "Usuario o contraseña incorrectos";
        }
    }

    public void IrARegistro()
    {
        SceneManager.LoadScene("SignUp");
    }
    
    public void IrAlIndex()
    {
        SceneManager.LoadScene("Index");
    }
}
