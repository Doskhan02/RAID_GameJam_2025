using System;
using System.Collections;
using UnityEngine;

public class CatapultAnimation : MonoBehaviour
{
    [Header("Catapult")]
    [SerializeField] private Transform catapultArm;
    [SerializeField] private Transform catapultBasketPosition;
    
    [Header("Swing Animation Parameters")] 
    [SerializeField] private float swingDuration = 1.0f;
    [SerializeField] private float restingAngle = 0f;
    [SerializeField] private float peakAngle = 90f;
    [SerializeField] private float preswingAngle = 5f;
    [SerializeField] private float preswingDuration = 0.2f;
    [SerializeField] private float returnToRestDuration = 1.0f;
    [SerializeField] private float beforeSwingDelay = 0.05f;
    [SerializeField] private float afterSwingDelay = 0.2f;

    [Header("Potion Flight Animation Parameters")] 
    [SerializeField] private float potionDeliveryTime = 1f;
    [SerializeField] private AnimationCurve potionDeliveryCurveY;
    [SerializeField] private float potionRotationSpeed = 0.2f;
    
    [Header("VFX")]
    [SerializeField] private ParticleSystem vfxPrefab;

    [SerializeField] private GameObject trail;
    
    private GameObject _potion;
    
    private Coroutine _catapultCoroutine;
    
    public event Action OnAnimationEnded;
    
    public event Action OnPotionDelivered;
    
    public void SetPotion(GameObject potion)
    {
        if (potion == null) Debug.LogError("[CatapultAnimation] Attempting to set null potion");
        if (catapultBasketPosition ==  null) Debug.LogError("[CatapultAnimation] Basket position is missing!");
        
        Vector3 basketPosition = catapultBasketPosition.position;
        
        _potion = Instantiate(potion, basketPosition, Quaternion.identity);

        if (trail != null) Instantiate(trail, _potion.transform);
        
        _potion.transform.SetParent(catapultBasketPosition);
    }
    
    public void StartAnimation(Vector3 targetPosition)
    {
        if (_catapultCoroutine != null) 
        {
            Debug.LogWarning("[CatapultAnimation] Attempting to start animation while its already running. Resetting");
            ResetAnimation();
        }
        
        _catapultCoroutine = StartCoroutine(AnimateCatapult(targetPosition));
    }
    
    private IEnumerator AnimateCatapult(Vector3 targetPosition)
    {
        yield return AnimateArmRotation(restingAngle,preswingAngle, preswingDuration);
        yield return new WaitForSeconds(beforeSwingDelay);
        yield return AnimateArmRotation(preswingAngle,peakAngle,swingDuration);
        StartCoroutine(AnimatePotionFlight(targetPosition));
        yield return new WaitForSeconds(afterSwingDelay);
        yield return AnimateArmRotation(peakAngle, restingAngle, returnToRestDuration);
        EndAnimation();
    }
    
    private IEnumerator AnimateArmRotation(float startingAngleX, float endingAngleX, float duration)
    {
        Quaternion startingAngle = Quaternion.Euler(startingAngleX, 0f, 0f);
        Quaternion endingAngle = Quaternion.Euler(endingAngleX, 0f, 0f);
                
        float elapsedTime = 0f;
                
        while (elapsedTime < duration)
        {
            catapultArm.localRotation = Quaternion.Slerp(startingAngle, endingAngle, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        catapultArm.localRotation = endingAngle;
    }

    private IEnumerator AnimatePotionFlight(Vector3 targetPosition)
    {
        if (catapultBasketPosition == null) yield break;
        if (_potion == null)  yield break;
        
        _potion.transform.SetParent(null, true);
        
        float elapsedTime = 0f;
        Vector3 startingPos = _potion.transform.position;
        Vector3 targetPos = Vector3.zero;
        while (elapsedTime < potionDeliveryTime)
        {
            targetPos = Vector3.Lerp(startingPos, targetPosition, elapsedTime / potionDeliveryTime);
            
            float curvedT = potionDeliveryCurveY.Evaluate(elapsedTime/potionDeliveryTime);
            targetPos.y =
                Mathf.Lerp(startingPos.y, targetPosition.y, curvedT);
            
            _potion.transform.position = targetPos;
            RotatePotion();
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        Destroy(_potion);
        
        if (vfxPrefab != null)
        {
            var vfx = Instantiate(vfxPrefab, targetPos, Quaternion.identity);
            vfx.Play();
            Destroy(vfx, vfx.totalTime);
        }
        
        OnPotionDelivered?.Invoke();
    }

    private void RotatePotion()
    {
        if(_potion == null) return;
        _potion.transform.Rotate(Vector3.back, potionRotationSpeed/Time.deltaTime);
    }
    
    private void ResetAnimation()
    {
        if (_catapultCoroutine == null) return;
        
        StopCoroutine(_catapultCoroutine);
        _catapultCoroutine = null;
        catapultArm.localRotation = Quaternion.Euler(restingAngle, 0f, 0f);
    }
    
    public void EndAnimation()
    {
        ResetAnimation();
        Debug.Log("[CatapultAnimation] Ending animation");
        OnAnimationEnded?.Invoke();
    }
}
