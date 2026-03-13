using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn
{
    class ClassPublic
    {
        // field and property 字段、属性

        // 只可读，内部可写
        public bool IsOpen { get; protected set; }

    }

    /* c# where（泛型类型约束）
定义：在定义泛型的时候，我们可以使用 where 限制参数的范围。
使用：在使用泛型的时候，你必须尊守 where 限制参数的范围，否则编译不会通过。
     */
    public abstract class ObjectBase<TClass, TStruct, TState, TError>
        where TClass : class
        where TStruct : struct
        where TState : Enum
        where TError : Enum
    {
    }

    // 泛型类，可给派生类指定不同个 状态枚举类型。
    public abstract class ObjectBase<TState, TError>
       where TState : Enum
       where TError : Enum
    {
        protected const int ErrorState = 100;
        protected const int NoError = 0;
        protected const int NotConnectedError = 1;
        protected const int InvalidStateError = 2;

        /* 事件定义和使用
         */

        /// <summary>
        /// Occurs when the when the state changed.
        /// </summary>
        public event Action<object, TState> StateChanged;
        /// <summary>
        /// Occurs when the when the state changed.
        /// </summary>
        public event Action<object, TError> ErrorChanged;

        public TState State { get; protected set; }
        public TError Error { get; protected set; }
        protected void SetState(TState state, TError error)
        {
            // 状态变化时，才出发事件。且事件有绑定委托，才会invoke。
            var prevState = State;
            State = state;
            if (!prevState.Equals(State)) StateChanged?.Invoke(this, State);

            var prevError = Error;
            Error = error;
            if (!prevError.Equals(Error)) ErrorChanged?.Invoke(this, Error);
        }

        /// <summary>
        /// Log a message to the console
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="source">The calling method</param>
        protected void Log(string message = "", [CallerMemberName] string source = null)
        {
            Debug.WriteLine($"{ObjectName}::{source}: {message}");
        }

        /// <summary>
        /// Gets a description of this object
        /// </summary>
        protected virtual string ObjectName => GetType().Name;
    }

    // 继承公共接口，指定不同的状态类型。
    public abstract class MotionBase : ObjectBase<MotionBase.StateEnum, MotionBase.ErrorEnum>
    {
        public enum StateEnum
        {
            off = 0,
            idle = 1,
            homing = 2,
            ready = 3,
            moving = 4,
            stopping = 5,
            disabled = 6,
            error = ErrorState
        };

        public enum ErrorEnum
        {
            no_error = NoError,
            not_connected = NotConnectedError,
            invalid_state = InvalidStateError,
            homing_error,
            TBD_error,
            io_error,
            unknown_error
        };
    }
}
