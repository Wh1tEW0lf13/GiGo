using UnityEngine;

namespace Entities
{
    public abstract class Movement : MonoBehaviour
    {
    
        protected void Walking(Vector3 mobility, Rigidbody rb, float speed)
        {
            rb.MovePosition(rb.position + mobility * (speed * Time.fixedDeltaTime));
        }

        protected void Jumping(Rigidbody rb, float jumpHeight)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpHeight, rb.linearVelocity.z);
        }
    
    }
}
