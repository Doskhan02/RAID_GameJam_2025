using Unity.VisualScripting;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private bool _isInitialized = false;
    [SerializeField] private ProjectileConfiguration[]  configurations;
    
    [System.Serializable]
    public class ProjectileConfiguration
    {
        public ProjectileType type;
        public float projectileSpeed;
        public float projectileDamage;
    }
    
    private ProjectileConfiguration _selectedConfiguration;
    private Transform _target;
    private float _baseDamage;
    

    public void Initialize(Transform target, ProjectileType projectileType, float baseDamage)
    {
        foreach (var configuration in configurations)
        {
            if (configuration.type == projectileType)
            {
                _selectedConfiguration = configuration;
            }
        }
        _target = target;
        _baseDamage = baseDamage;
        _isInitialized =  true;
    }

    private void Update()
    {
        if (!_isInitialized) return;
        Vector3 direction = _target.position - transform.position;
        direction.Normalize();
        transform.position += direction * _selectedConfiguration.projectileSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Сначала проверяем, есть ли у объекта компонент Character
        Character character = other.GetComponent<Character>();

        if (character != null && character.LifeComponent != null) // Проверяем, что это Character и его LifeComponent инициализирован
        {
            ILifeComponent lifeComponent = character.LifeComponent; // Получаем ссылку через поле

            // 5. Применяем switch
            switch (_selectedConfiguration.type)
            {
                case ProjectileType.FireShot:
                    lifeComponent.SetDamage(_baseDamage + _selectedConfiguration.projectileDamage, DamageType.Fire);
                    Destroy(gameObject);
                    break;
                case ProjectileType.IceShot:
                    lifeComponent.SetDamage(_baseDamage + _selectedConfiguration.projectileDamage, DamageType.Ice);
                    Destroy(gameObject);
                    break;
                case ProjectileType.WaterBall:
                    lifeComponent.SetDamage(_baseDamage + _selectedConfiguration.projectileDamage, DamageType.Water);
                    Destroy(gameObject);
                    break;
                case ProjectileType.Physical:
                    lifeComponent.SetDamage(_baseDamage + _selectedConfiguration.projectileDamage, DamageType.Physical);
                    Destroy(gameObject);
                    break;
            }
        }
        else
        {
            Debug.Log("NoLifeComponent");
        }
    }
}

public enum ProjectileType
{
    None,
    FireShot,
    IceShot,
    WaterBall,
    Physical,
    
}
