using UnityEngine;
using System.Collections;

public class PlayAgain : MonoBehaviour {

	// respond on collisions
	void OnCollisionEnter(Collision newCollision)
	{
		// only do stuff if hit by a projectile
		if (newCollision.gameObject.tag == "Projectile") {
			// if game was beatable, go to next level; otherwise restart
			if (GameManager.gm != null && GameManager.gm.canBeatLevel)
				GameManager.gm.NextLevel();
			else if (GameManager.gm != null)
				GameManager.gm.RestartGame();
		}
	}
}
