using UnityEngine;

using Framework.Equipment;

namespace Framework.DeliverSystem
{
    public class Rock : Item
    {
        [SerializeField] private bool test;

        public override void Interact()
        {
            base.Interact();

            if (test)
            {
                p_holder.ForgetItem();
                Destroy(gameObject);
            }
        }

        public void SetRange(bool target)
        {
            test = target;
        }
    }
}