using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StateMachine
{
    public static class StateMachine
    {
        public  delegate void ActionState();

        public static ActionState _currentState;

        public static void Run()
        {
            _currentState?.Invoke();
        }

    }
}
