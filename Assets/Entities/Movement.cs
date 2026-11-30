using UnityEngine;

namespace Entities
{
    public abstract class Movement : MonoBehaviour
    {
    
        protected void Walking(Vector3 mobility, Rigidbody rb, float speed)
        {
            var targetVelocity = new Vector3(mobility.x * speed, rb.linearVelocity.y, mobility.z * speed);

            const float accelerationRate = 10f;
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, targetVelocity, accelerationRate * Time.fixedDeltaTime);
        }

        protected void Jumping(Rigidbody rb, float jumpHeight)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpHeight, rb.linearVelocity.z);
        }
    }
}
