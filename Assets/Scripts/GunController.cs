using UnityEngine;

public class GunController : MonoBehaviour {
    [SerializeField] Transform weaponHold;
    [SerializeField] Gun startingGun;

    Gun equippedGun;

    public float GunHeight => weaponHold.position.y;

    void Start() {
        if (startingGun != null){
            EquipGun(startingGun);
        }
    }

    public void EquipGun(Gun gunToEquip){
        if (equippedGun != null){
            Destroy(equippedGun.gameObject);
        }
        equippedGun = Instantiate (gunToEquip, weaponHold.position, weaponHold.rotation) as Gun;
        equippedGun.transform.parent = weaponHold;
    }

    public void Shoot(){
        if(equippedGun != null){
            equippedGun.Shoot();
        }
    }
}
