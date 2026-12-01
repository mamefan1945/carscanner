package android.support.v4.media;

import android.content.Context;
import android.media.browse.MediaBrowser;
import android.os.Bundle;
import android.os.IBinder;
import android.os.Messenger;
import android.os.Process;
import android.os.RemoteException;
import android.support.v4.media.session.IMediaSession;
import android.support.v4.media.session.MediaSessionCompat;
import android.util.Log;
import androidx.media.MediaBrowserProtocol;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends MediaBrowser.ConnectionCallback {
    public final /* synthetic */ MediaBrowserCompat.ConnectionCallback a;

    public a(MediaBrowserCompat.ConnectionCallback connectionCallback) {
        this.a = connectionCallback;
    }

    @Override // android.media.browse.MediaBrowser.ConnectionCallback
    public final void onConnected() {
        MediaBrowserCompat.ConnectionCallback connectionCallback = this.a;
        k kVar = connectionCallback.b;
        if (kVar != null) {
            try {
                Bundle extras = kVar.mBrowserFwk.getExtras();
                if (extras != null) {
                    kVar.mServiceVersion = extras.getInt(MediaBrowserProtocol.EXTRA_SERVICE_VERSION, 0);
                    IBinder binder = extras.getBinder(MediaBrowserProtocol.EXTRA_MESSENGER_BINDER);
                    if (binder != null) {
                        kVar.mServiceBinderWrapper = new MediaBrowserCompat.ServiceBinderWrapper(binder, kVar.mRootHints);
                        Messenger messenger = new Messenger(kVar.mHandler);
                        kVar.mCallbacksMessenger = messenger;
                        MediaBrowserCompat.CallbackHandler callbackHandler = kVar.mHandler;
                        callbackHandler.getClass();
                        callbackHandler.b = new WeakReference(messenger);
                        try {
                            MediaBrowserCompat.ServiceBinderWrapper serviceBinderWrapper = kVar.mServiceBinderWrapper;
                            Context context = kVar.a;
                            Messenger messenger2 = kVar.mCallbacksMessenger;
                            serviceBinderWrapper.getClass();
                            Bundle bundle = new Bundle();
                            bundle.putString(MediaBrowserProtocol.DATA_PACKAGE_NAME, context.getPackageName());
                            bundle.putInt(MediaBrowserProtocol.DATA_CALLING_PID, Process.myPid());
                            bundle.putBundle(MediaBrowserProtocol.DATA_ROOT_HINTS, serviceBinderWrapper.b);
                            serviceBinderWrapper.a(6, bundle, messenger2);
                        } catch (RemoteException unused) {
                            Log.i("MediaBrowserCompat", "Remote error registering client messenger.");
                        }
                    }
                    IMediaSession iMediaSessionAsInterface = IMediaSession.Stub.asInterface(extras.getBinder(MediaBrowserProtocol.EXTRA_SESSION_BINDER));
                    if (iMediaSessionAsInterface != null) {
                        kVar.c = MediaSessionCompat.Token.fromToken(kVar.mBrowserFwk.getSessionToken(), iMediaSessionAsInterface);
                    }
                }
            } catch (IllegalStateException e) {
                Log.e("MediaBrowserCompat", "Unexpected IllegalStateException", e);
            }
        }
        connectionCallback.onConnected();
    }

    @Override // android.media.browse.MediaBrowser.ConnectionCallback
    public final void onConnectionFailed() {
        this.a.onConnectionFailed();
    }

    @Override // android.media.browse.MediaBrowser.ConnectionCallback
    public final void onConnectionSuspended() {
        MediaBrowserCompat.ConnectionCallback connectionCallback = this.a;
        k kVar = connectionCallback.b;
        if (kVar != null) {
            kVar.mServiceBinderWrapper = null;
            kVar.mCallbacksMessenger = null;
            kVar.c = null;
            MediaBrowserCompat.CallbackHandler callbackHandler = kVar.mHandler;
            callbackHandler.getClass();
            callbackHandler.b = new WeakReference(null);
        }
        connectionCallback.onConnectionSuspended();
    }
}
