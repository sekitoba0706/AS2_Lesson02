using UnityEngine;

public class Prayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Up()
    {

    }

    public void OnMove(InputValue value)
    {

    }
    public void OnAttack(InputValue value)
    {
        Dobug.Log(&"攻撃アクション"{ { value.Get<float>() } } ");
    }

    Vector3 move




public class PlayerMovement : MonoBehaviour
{
Vector3 move = new Vector3   #座標＋移動量＝制限値
            value.Gat<Vector2>().x,
            value.Gat<Vector2>().y,
            0 );
            if (transform.postion.x + value.Get <Vector2>().X


            if
}
    {
        public float speed = 10f;
        public float lifeTime = 3f;

        void Start()
        {
            Destroy(gameObject, lifeTime);
        }

        void Update()
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
    }
    
public GameObject LookAxis;
public GameObject gyroAxis;
private Vector3 look

void update()
{

LookAngles .x += inputVelocity, y;
LookAngles .y += inputVelocity, x;

LookAngles.x = Mathf. Clape(LookAngles. x, -15 ,15);
LookAngles.y = Mathf. Clape(LookAngles. y, -15 ,15);

LookAxis. transform. eulerAngles = LookAngles;
}

LookAngles.x += inputMoveLookAngles .x += inputVelocity, y;
LookAngles.y += inputMoveLookAngles .y += inputVelocity, x;

