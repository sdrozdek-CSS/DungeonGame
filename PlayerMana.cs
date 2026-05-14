using UnityEngine;
using UnityEngine.UI;

public class PlayerMana : MonoBehaviour
{
    [Header("Mana")] public int maxMana = 100;
    public int currentMana;
    public int secondsUntilManaRestore;
    private int restoralSeconds = 0;

    [Header("UI")] 
    public System.Action OnManaChanged;

    void Start()
    {
        currentMana = maxMana;
        secondsUntilManaRestore = 600;
        UpdateManaBar();

    }

    void Update()
    {
        ManaRestoreUpdate();
    }

    void UpdateManaBar()
    {
        OnManaChanged?.Invoke();
    }

    public bool CastSpell(int manaCost)
    {
        if (manaCost > currentMana)
            return false;
        
        currentMana -= manaCost;
        return true;
    }
    
    // Slowly restore mana
    public void ManaRestoreUpdate()
    {
        restoralSeconds += 1;

        if (restoralSeconds >= secondsUntilManaRestore)
        {
            RestoreMana(1);
        }
    }

    private void RestoreMana(int amount)
    {
        currentMana += amount;
        currentMana = Mathf.Min(currentMana, maxMana);
        restoralSeconds = 0;

        OnManaChanged?.Invoke();
    }
}
