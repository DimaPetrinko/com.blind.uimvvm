#nullable enable
using System;
using Blind.Reactive;
using Cysharp.Threading.Tasks;

namespace Blind.UiMvvm.Navigation
{
	/// <summary>
	/// A stack of screens. <see cref="Open"/> pushes, <see cref="Close"/> pops, so a back button and a
	/// screen's own close button travel the same path and nested screens need no extra plumbing.
	///
	/// Both return a <see cref="UniTask{T}"/> because an opener may need to load before it is ready.
	/// The result says whether the transition happened: a request that arrives while another is still
	/// running is refused, an opener may decline to open, and neither is distinguishable from success
	/// otherwise. A caller with nothing to sequence afterwards can drop the task with <c>Forget()</c>;
	/// the transition still runs, and still runs synchronously when every opener involved is
	/// synchronous.
	///
	/// Opening a screen hides the screens beneath it, or leaves them in view, per
	/// <see cref="ScreenOpening"/>: the opener's <see cref="IScreenOpener{TScreen}.DefaultOpening"/>
	/// unless the call passes one. Closing it shows again exactly what its opening hid.
	///
	/// A screen that needs data is given it as args: <see cref="Open{TArgs}"/> hands them to the
	/// opener that creates the screen, and <see cref="Deliver{TArgs}"/> hands them to a screen that is
	/// already open. What the args mean, and how they reach the screen, is the opener's business.
	/// </summary>
	public interface IScreenService<TScreen> where TScreen : struct, Enum
	{
		/// <summary>
		/// The screen on top of the stack, or the default value when nothing is open. It changes once a
		/// transition has finished: after an open succeeds, and after a close completes or throws.
		/// </summary>
		IReadOnlyReactiveProperty<TScreen> Current { get; }

		/// <summary>True while the screen is anywhere in the stack, covered or not.</summary>
		bool IsOpen(TScreen screen);

		/// <summary>
		/// Opens the screen. <paramref name="opening"/> overrides whether it hides the screens beneath
		/// it; null keeps the opener's <see cref="IScreenOpener{TScreen}.DefaultOpening"/>.
		/// </summary>
		UniTask<bool> Open(TScreen screen, ScreenOpening? opening = null);

		/// <summary>
		/// Opens the screen with data. The opener decides whether it accepts that type.
		/// <paramref name="opening"/> works as in <see cref="Open(TScreen, ScreenOpening?)"/>.
		/// </summary>
		UniTask<bool> Open<TArgs>(TScreen screen, TArgs args, ScreenOpening? opening = null) where TArgs : class;

		/// <summary>
		/// Hands data to a screen that is already open, anywhere in the stack. Not a transition: nothing
		/// is pushed, popped or covered. False when the screen is not open or does not take that type.
		/// </summary>
		bool Deliver<TArgs>(TScreen screen, TArgs args) where TArgs : class;

		/// <summary>Pops the top screen. The bottom-most screen is never popped.</summary>
		UniTask<bool> Close();
	}
}
