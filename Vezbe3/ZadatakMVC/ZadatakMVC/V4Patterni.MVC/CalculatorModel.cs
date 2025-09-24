using System;
using System.Collections.Generic;
using System.Text;

namespace V4Patterni.MVC
{
	public class CalculatorModel
	{
		private List<IObserver> observers = new List<IObserver>();
		private Stack<Command> undoStack = new Stack<Command>();
		private Stack<Command> redoStack = new Stack<Command>();
		private int value = 0;

		public void RegisterObserver(IObserver observer)
		{
			observers.Add(observer);
		}

		public void UnregisterObserver(IObserver observer)
		{
			observers.Remove(observer);
		}

		public void NotifyObservers()
		{
			foreach(IObserver observer in observers)
            {
				observer.Update(value);
            }
		}

		public void ExecuteCommand(Command command)
		{
			command.Execute();
			undoStack.Push(command);
		}

		public void Undo()
        {
			if(undoStack.Count > 0)
            {
				Command command = undoStack.Pop();
				command.Undo();
				redoStack.Push(command);
            }
        }

		public void Redo()
		{
			if (redoStack.Count > 0)
			{
				Command command = redoStack.Pop();
				command.Execute();
				undoStack.Push(command);
			}
		}

		public int GetValue()
		{
			return value;
		}

		public void SetValue(int newValue)
		{
			value = newValue;
			NotifyObservers();
		}
	}
}
