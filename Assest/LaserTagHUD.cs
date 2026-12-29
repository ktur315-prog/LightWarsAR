using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LaserTagHUD : MonoBehaviour
{
    [Header("Optional UI references")]
    public TMP_Text ammoText;
    public TMP_Text statusText;
    public Button fireButton;

    [Header("Prototype settings")]
    public int magazineSize = 20;
    public float reloadSeconds = 1.5f;

    private int ammo;
    private bool reloading;

    private void Start()
    {
        ammo = magazineSize;
        if (fireButton != null) fireButton.onClick.AddListener(Fire);
        Refresh();
    }

    public void Fire()
    {
        if (reloading || ammo <= 0) return;
        ammo--;
        Refresh();
        // Hook up a harmless visual laser effect here in the next stage.
    }

    public void Reload()
    {
        if (!reloading) StartCoroutine(ReloadRoutine());
    }

    private System.Collections.IEnumerator ReloadRoutine()
    {
        reloading = true;
        if (statusText != null) statusText.text = "YENİLƏNİR...";
        yield return new WaitForSeconds(reloadSeconds);
        ammo = magazineSize;
        reloading = false;
        Refresh();
    }

    private void Refresh()
    {
        if (ammoText != null) ammoText.text = ammo + " / " + magazineSize;
        if (statusText != null && !reloading) statusText.text = "HAZIR";
    }
}
