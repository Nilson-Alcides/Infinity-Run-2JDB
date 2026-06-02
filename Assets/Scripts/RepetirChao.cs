using UnityEngine;

public class RepetirChao : MonoBehaviour
{
    private GameController _gameController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // Associando o _gameController ao objeto GameController
        _gameController = FindAnyObjectByType(typeof(GameController)) as GameController;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        MoveChao();
    }

    void MoveChao()
    {
        // Translate => Move obejeto para os lados 
        transform.Translate(Vector2.left * _gameController._chaoVelocidade * Time.deltaTime);
    }
}
