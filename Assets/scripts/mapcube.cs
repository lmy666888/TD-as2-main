using UnityEngine;
using UnityEngine.EventSystems;

public class mapcube : MonoBehaviour
{
  // Current turret instance placed on this cube
  private GameObject tur;
    public GameObject buildanim;

    private Turdata selectedTurret;

    private Turdata builtData; 
    private Color ori;
    private void Start(){
        ori = GetComponent<MeshRenderer>().material.color;
    }
  private void OnMouseDown()
  {
    if(EventSystem.current.IsPointerOverGameObject())
    {
        return;
    }
    if (build.Instance == null)
    {
        return;
    }
    
    if (tur != null)
    {
      // Toggle upgrade panel when clicking a cube with turret
        if (build.Instance.upgrade != null && build.Instance.upgrade.IsShowing )
        {
            build.Instance.hideupgrad();
            return;
        }
    
        build.Instance.showupgrad(this,transform.position);
        turret t = tur.GetComponent<turret>();
        if (build.Instance.upgrade != null && t != null)
        {
            build.Instance.upgrade.refreshupgrade(t, builtData);
        }
        return;
    }
    Turdata selected = build.Instance.selected;
   
    if (selected == null || selected.turPrefab == null)
    {
        return;
    }
    if (build.Instance.En(selected.cost))
    {
        selectedTurret = selected;
        
        BuildTurret();
    }
  }
  private void OnMouseEnter()
  {
    if(tur!=null && EventSystem.current.IsPointerOverGameObject()){
        return;
    }
    GetComponent<MeshRenderer>().material.color = Color.green;
  }
  private void OnMouseExit()
  {
    GetComponent<MeshRenderer>().material.color = ori;
   
  }
  private void BuildTurret()
  {
   
    if (selectedTurret == null || selectedTurret.turPrefab == null)
    {
        return;
    }
    tur = Instantiate(selectedTurret.turPrefab, transform.position, Quaternion.identity);
    // Record the Turdata used for building on this cube
    builtData = selectedTurret;
   
    if (buildanim != null)
    {
        GameObject animinstance = Instantiate(buildanim, transform.position, Quaternion.identity);
        Destroy(animinstance, 3f);
    }
    
    selectedTurret = null;
    build.Instance.selected = null;
  }


  public turret GetTurretComponent(){
    if(tur==null) return null;
    return tur.GetComponent<turret>();
  }

  public Turdata GetTurdata(){
    return builtData;
  }
 
  public void TryUpgrade(){
    if(tur==null || builtData==null) return;
    var t = GetTurretComponent();
    if(t==null) return;
   
    GameObject nextPrefab = null;
    int cost = 0;
    int nextLevel = t.level;
    if(t.level == 1){
      nextPrefab = builtData.UpPrefab1;
      cost = builtData.costUp1;
      nextLevel = 2;
    }else if(t.level == 2){
      nextPrefab = builtData.UpPrefab2;
      cost = builtData.costUp2;
      nextLevel = 3;
    }else{
      return; 
    }
    if(nextPrefab == null){
      return; 
    }
    
    if(!build.Instance.En(cost)){
      return;
    }
    
    // Swap current turret with the upgrade prefab, preserving rotation
    var rot = tur.transform.rotation;
    Destroy(tur);
    tur = Instantiate(nextPrefab, transform.position, rot);
    var nt = GetTurretComponent();
    if(nt!=null){
      nt.level = nextLevel;
    }
  
    if (buildanim != null)
    {
        GameObject animinstance = Instantiate(buildanim, transform.position, Quaternion.identity);
        Destroy(animinstance, 3f);
    }
  }
  
  public void RemoveTurret(){
    if(tur==null) return;
    
    if (buildanim != null)
    {
        GameObject animinstance = Instantiate(buildanim, transform.position, Quaternion.identity);
        Destroy(animinstance, 3f);
    }
    // Remove turret and clear stored build data
    Destroy(tur);
    tur = null;
    builtData = null;
  }
 
}
