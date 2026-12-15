using UnityEngine;

public class GunController: MonoBehaviour
{   
    public Transform weaponHold;
    Gun equippedGun;
    public void EquipGun(Gun gunToEquip){
        if (equippedGun != null){
            Destroy(equippedGun.gameObject);
        }
        equippedGun = Instantiate (gunToEquip);
    }
}
