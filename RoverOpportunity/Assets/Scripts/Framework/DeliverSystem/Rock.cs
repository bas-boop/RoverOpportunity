using Framework.Equipment;
using Framework.Event;

namespace Framework.DeliverSystem
{
    public sealed class Rock : Item
    {
        private bool _isInRange;

        public override void Interact()
        {
            base.Interact();

            if (!_isInRange)
                return;
            
            p_holder.ForgetItem();
            EventObserver.InvokeEvent(ObserverEventType.ROCK_DELIVERED);
            Destroy(gameObject);
        }

        public void SetRange(bool target) => _isInRange = target;
    }
}