using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class build : MonoBehaviour
{
    // Central build/upgrade manager; tracks money and UI
    public Turdata turret1;
    public Turdata turret2;
    public Turdata turret3;
    public Turdata turret4;

    public Turdata selected;
    public int money = 1000;
    public TextMeshProUGUI mtext; 
    public TextMeshProUGUI waveText; 
    public int killReward = 50; 
    private Animator anim;
    public static build Instance{get; private set;} = null; // Singleton instance
    public upgread upgrade; 
    private mapcube upgradecube; 
    private void Awake()
    {
        Instance = this;
        if (mtext != null)
        {
            anim = mtext.GetComponent<Animator>();
            mtext.text = "$ " + money.ToString();
        }
        else
        {
            Debug.LogWarning("build: mtext Not bound; the currency text will not be updated.");
        }
    }
    public bool En(int need){
        // Try to spend money; returns true if successful
        if(money>=need){
            money-=need;
            mtext.text = "$ " + money.ToString();
            return true;
        }
        else{
            nomoney();
        }
        return false;

    }
    public void nomoney(){
       
        anim.SetTrigger("nomoney");
    }
    public void add(int add){
        // Increase money and update UI
        money+=add;
        mtext.text = "$ " + money.ToString();
    }
    public void SetWave(int current, int total){
        // Update wave UI display
        if(waveText!=null){
            waveText.text = "Wave " + current.ToString() + "/" + total.ToString();
        }
    }
    public void onturret1click(bool isclick)
    {
        if (isclick)
        {
            selected = turret1;
        }
        else if (selected == turret1)
        {
            selected = null;
        }
        
    }
    public void onturret2click(bool isclick)
    {
        if (isclick)
        {
            selected = turret2;
        }
        else if (selected == turret2)
        {
            selected = null;
        }
    }
    public void onturret3click(bool isclick)
    {
        if (isclick)
        {
            selected = turret3;
        }
        else if (selected == turret3)
        {
            selected = null;
        }
    }
    public void onturret4click(bool isclick)
    {
        if (isclick)
        {
            selected = turret4;
        }
        else if (selected == turret4)
        {
            selected = null;
        }
    }
    public void showupgrad(mapcube map ,Vector3 position){
        // Show upgrade panel at cube position
        upgrade.show(position);
        upgradecube = map;
    }
    public void hideupgrad(){
        // Hide upgrade panel
        upgrade.hide();
    }

    public void upgradeclick(){
        // Attempt to upgrade current cube and refresh UI state
        if(upgradecube!=null){
            upgradecube.TryUpgrade();
            
            var t = upgradecube.GetTurretComponent();
            var data = upgradecube.GetTurdata();
            if(upgrade!=null){
                upgrade.refreshupgrade(t, data);
            }
        }
    }
    public void desclick(){
        // Demolish turret on current cube and close panel
        if(upgradecube!=null){
            upgradecube.RemoveTurret();
            hideupgrad();
            upgradecube = null;
        }
    }
}
