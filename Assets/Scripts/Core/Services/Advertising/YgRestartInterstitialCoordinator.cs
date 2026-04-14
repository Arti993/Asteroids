using System;
using System.Reflection;
using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Services.Advertising
{
    public sealed class YgRestartInterstitialCoordinator : IRestartInterstitialCoordinator
    {
        private const string Yg2TypeName = "YG.YG2, Assembly-CSharp";
        private const string ShowInterstitialMethodName = "InterstitialAdvShow";
        private const string IsSdkEnabledPropertyName = "isSDKEnabled";
        private const string CloseInterstitialEventName = "onCloseInterAdv";
        private const string ErrorInterstitialEventName = "onErrorInterAdv";
        private static readonly TimeSpan InterstitialTimeout = TimeSpan.FromSeconds(3);

        private readonly Type _yg2Type;
        private readonly MethodInfo _showInterstitialMethod;
        private readonly PropertyInfo _isSdkEnabledProperty;
        private readonly EventInfo _closeInterstitialEvent;
        private readonly EventInfo _errorInterstitialEvent;

        public YgRestartInterstitialCoordinator()
        {
            _yg2Type = Type.GetType(Yg2TypeName);
            _showInterstitialMethod = _yg2Type?.GetMethod(ShowInterstitialMethodName, BindingFlags.Public | BindingFlags.Static);
            _isSdkEnabledProperty = _yg2Type?.GetProperty(IsSdkEnabledPropertyName, BindingFlags.Public | BindingFlags.Static);
            _closeInterstitialEvent = _yg2Type?.GetEvent(CloseInterstitialEventName, BindingFlags.Public | BindingFlags.Static);
            _errorInterstitialEvent = _yg2Type?.GetEvent(ErrorInterstitialEventName, BindingFlags.Public | BindingFlags.Static);
        }

        public async UniTask ShowBeforeRestartIfApplicableAsync()
        {
            if (_yg2Type == null || _showInterstitialMethod == null || !IsSdkEnabled())
            {
                return;
            }

            if (_closeInterstitialEvent == null && _errorInterstitialEvent == null)
            {
                _showInterstitialMethod.Invoke(null, null);
                return;
            }

            UniTaskCompletionSource<bool> closeOrErrorCompletion = new UniTaskCompletionSource<bool>();
            Action interstitialFinishedHandler = () => closeOrErrorCompletion.TrySetResult(true);
            Delegate closeDelegate = null;
            Delegate errorDelegate = null;

            try
            {
                if (_closeInterstitialEvent != null)
                {
                    closeDelegate = Delegate.CreateDelegate(_closeInterstitialEvent.EventHandlerType, interstitialFinishedHandler.Target, interstitialFinishedHandler.Method);
                    _closeInterstitialEvent.AddEventHandler(null, closeDelegate);
                }

                if (_errorInterstitialEvent != null)
                {
                    errorDelegate = Delegate.CreateDelegate(_errorInterstitialEvent.EventHandlerType, interstitialFinishedHandler.Target, interstitialFinishedHandler.Method);
                    _errorInterstitialEvent.AddEventHandler(null, errorDelegate);
                }

                _showInterstitialMethod.Invoke(null, null);
                await UniTask.WhenAny(closeOrErrorCompletion.Task, UniTask.Delay(InterstitialTimeout));
            }
            finally
            {
                if (_closeInterstitialEvent != null && closeDelegate != null)
                {
                    _closeInterstitialEvent.RemoveEventHandler(null, closeDelegate);
                }

                if (_errorInterstitialEvent != null && errorDelegate != null)
                {
                    _errorInterstitialEvent.RemoveEventHandler(null, errorDelegate);
                }
            }
        }

        private bool IsSdkEnabled()
        {
            if (_isSdkEnabledProperty == null)
            {
                return false;
            }

            object rawValue = _isSdkEnabledProperty.GetValue(null);
            return rawValue is bool isSdkEnabled && isSdkEnabled;
        }
    }
}
