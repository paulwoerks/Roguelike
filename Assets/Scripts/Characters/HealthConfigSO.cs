using UnityEngine;

[CreateAssetMenu(fileName = "HealthConfig", menuName = "Characters/Health/Health Config")]
public class HealthConfigSO : SO
{
	[SerializeField] private int initialHealth;

	public int InitialHealth => initialHealth;

}

