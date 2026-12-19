namespace InterfaceVsAbstract
{
    /*
     * Week 1 · Day 1 · Interface vs Abstract Class (30 min)
     *
     * Scenario (a small preview of your 20LPA wallet app):
     *   Every payment method must be able to Pay(amount).
     *   - UPI and Card payments share real logic: validate the amount, then write an audit log line.
     *   - Some things can be refunded, some can't. A Card payment can be refunded; a Cash payment can't.
     *
     * TODO 1: Finish PaymentBase (abstract class). It holds the SHARED logic:
     *         a Pay(amount) method that validates amount > 0, calls an abstract ProcessPayment(amount),
     *         then prints an audit line. (This is the Template Method pattern.)
     * TODO 2: Create UpiPayment and CardPayment that inherit PaymentBase and implement ProcessPayment.
     * TODO 3: Finish IRefundable (interface). Only CardPayment implements it.
     * TODO 4: In Main, put both payments in a List<PaymentBase>, pay 500 with each,
     *         then refund only the ones that are IRefundable (hint: the `is` pattern).
     *
     * Then answer these in NOTES below, in your own words (this becomes your Q-Bank entry):
     *   Q1. Why is PaymentBase an abstract class and not an interface?
     *   Ans: As I have something common to do that is validation for the amount, so its better to have a concrete method and processingpayment can be
     *   different for different profiders. implementing abstract class makes sure subclasses implement abstract methods.
     *   Q2. Why is IRefundable an interface and not another abstract class?
     *   ans: If PaymentBase and IRefundable both are abstract, we wont be able to extend these two. irefundable is a feature not an identity.
     *   Q3. Can a class inherit two abstract classes? Implement two interfaces? Why does that matter here?
     *   ans : no. multiple inheritance is not supported in c#, its achieved by interface. can't inherit two abstract classes as calling the base class will be confusing whose base method will be used. we can implement two interfaces. 
     *   Q4. Since C# 8, interfaces can have default method bodies. So what's still different?
     *       (think: fields/state, constructors, access modifiers)
     *   ans : interfaces can't have fields, constructors, private methods or properties all are public and abstract by default
     *   Q5. One-line rule of thumb you'd say in an interview.
     *   ans: "Use an abstract class when its an identity; use an interface when its an additional feature."
     */



    //abstract class : a class having both abstract methods and concrete methods and public properties
    public abstract class PaymentBase
    {
        // TODO 1
        public void Pay(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive.", nameof(amount));
            ProcessPayment(amount);
            Console.WriteLine($"[AUDIT] {GetType().Name} paid Rs.{amount}");
        }
        protected abstract void ProcessPayment(decimal amount);
    }

    public interface IRefundable
    {
        // TODO 3
        void Refund(decimal amount);
    }

    // TODO 2: UpiPayment, CardPayment
    public class UpiPayment : PaymentBase {
            protected override void ProcessPayment(decimal amount){
               Console.WriteLine($"UPI Payment of Rs.{amount} processed.");
           }
    }

    public class CardPayment : PaymentBase, IRefundable {
           protected override void ProcessPayment(decimal amount){
               Console.WriteLine($"Card Payment of Rs.{amount} processed.");
           }

           public void Refund(decimal amount){
               Console.WriteLine($"Refund of Rs.{amount} processed.");
           }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO 4
            var payments = new List<PaymentBase>();
            var upiPayment = new UpiPayment();
            var cardPayment = new CardPayment();
            payments.Add(upiPayment);
            payments.Add(cardPayment);

            foreach(var i in payments){
                i.Pay(100);
                if(i is IRefundable refundable) refundable.Refund(100);
            }
            
        }
    }

    /*
     * NOTES: polished interview answers (my own first answers are at the top of the file)
     *
     * Q1. Why is PaymentBase an abstract class and not an interface?
     *   PaymentBase holds shared logic (validation, audit) and forces each payment type to
     *   implement ProcessPayment, while controlling the order of steps: validate -> process -> audit.
     *   That's the Template Method pattern. Abstract classes model an "is-a" relationship.
     *
     * Q2. Why is IRefundable an interface and not another abstract class?
     *   Refundable is a capability ("can-do"), not an identity ("is-a"). Unrelated classes like
     *   Order or Subscription could be refundable too, and since C# allows only one base class,
     *   an interface is the only way to add it to any class.
     *
     * Q3. Can a class inherit two abstract classes? Implement two interfaces? Why does it matter?
     *   No: C# allows only one base class, which avoids the diamond problem (if two bases both
     *   define Pay(), which one does the subclass get?). But a class can implement many interfaces.
     *   That's why CardPayment can be both a PaymentBase and IRefundable.
     *
     * Q4. Since C# 8 interfaces can have default method bodies. What's still different?
     *   An interface still can't hold state (no instance fields) or have constructors, and a class
     *   can implement many interfaces but inherit only one class. Interfaces CAN declare properties
     *   (decimal Balance { get; }), and since C# 8 can have default, private and static members,
     *   but the implementing class provides any state.
     *   Mistake I made: said "no properties, no private methods". Wrong since C# 8 / always.
     *
     * Q5. Rule of thumb:
     *   "Abstract class for 'is-a' with shared code and state; interface for 'can-do'
     *    capabilities that any class can add."
     *
     * Other things learned today:
     *   - Base abstract/virtual member -> override. Interface member -> public, no override.
     *   - An override must keep the same access modifier as the base member.
     *   - Without override, a same-named method HIDES the base one (compiler warning CS0114).
     *   - protected abstract ProcessPayment: nobody can bypass the validation in Pay().
     *   - "x is IRefundable r" checks the type and gives a typed variable in one step.
     *   - Money is decimal, never double (double can't represent 0.1 exactly).
     *   - Real apps: ProcessPayment returns a result and logs via ILogger, not Console.
     */
}
