package android.support.v4.media.session;

import android.content.Context;
import android.media.session.MediaController;
import android.media.session.MediaSession;
import android.os.Bundle;
import android.os.RemoteException;
import android.util.Log;
import java.lang.ref.WeakReference;
import java.util.ArrayList;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class h implements f {
    public final Object a = new Object();
    public final ArrayList b = new ArrayList();
    public final HashMap c = new HashMap();
    public final MediaSessionCompat.Token d;
    protected final MediaController mControllerFwk;
    protected Bundle mSessionInfo;

    public h(Context context, MediaSessionCompat.Token token) {
        this.d = token;
        MediaController mediaController = new MediaController(context, (MediaSession.Token) token.getToken());
        this.mControllerFwk = mediaController;
        if (token.getExtraBinder() == null) {
            MediaControllerCompat$MediaControllerImplApi21$ExtraBinderRequestResultReceiver mediaControllerCompat$MediaControllerImplApi21$ExtraBinderRequestResultReceiver = new MediaControllerCompat$MediaControllerImplApi21$ExtraBinderRequestResultReceiver(null);
            mediaControllerCompat$MediaControllerImplApi21$ExtraBinderRequestResultReceiver.a = new WeakReference(this);
            mediaController.sendCommand(MediaControllerCompat.COMMAND_GET_EXTRA_BINDER, null, mediaControllerCompat$MediaControllerImplApi21$ExtraBinderRequestResultReceiver);
        }
    }

    public final void a() {
        MediaSessionCompat.Token token = this.d;
        if (token.getExtraBinder() == null) {
            return;
        }
        ArrayList arrayList = this.b;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            MediaControllerCompat.Callback callback = (MediaControllerCompat.Callback) obj;
            g gVar = new g(callback);
            this.c.put(callback, gVar);
            callback.c = gVar;
            try {
                token.getExtraBinder().registerCallbackListener(gVar);
                callback.a(13, null, null);
            } catch (RemoteException e) {
                Log.e("MediaControllerCompat", "Dead object in registerCallback.", e);
            }
        }
        arrayList.clear();
    }

    public final void b(MediaControllerCompat.Callback callback) {
        this.mControllerFwk.unregisterCallback(callback.a);
        synchronized (this.a) {
            if (this.d.getExtraBinder() != null) {
                try {
                    g gVar = (g) this.c.remove(callback);
                    if (gVar != null) {
                        callback.c = null;
                        this.d.getExtraBinder().unregisterCallbackListener(gVar);
                    }
                } catch (RemoteException e) {
                    Log.e("MediaControllerCompat", "Dead object in unregisterCallback.", e);
                }
            } else {
                this.b.remove(callback);
            }
        }
    }

    @Override // android.support.v4.media.session.f
    public Bundle getSessionInfo() {
        if (this.mSessionInfo != null) {
            return new Bundle(this.mSessionInfo);
        }
        MediaSessionCompat.Token token = this.d;
        if (token.getExtraBinder() != null) {
            try {
                this.mSessionInfo = token.getExtraBinder().getSessionInfo();
            } catch (RemoteException e) {
                Log.e("MediaControllerCompat", "Dead object in getSessionInfo.", e);
                this.mSessionInfo = Bundle.EMPTY;
            }
        }
        Bundle bundleUnparcelWithClassLoader = MediaSessionCompat.unparcelWithClassLoader(this.mSessionInfo);
        this.mSessionInfo = bundleUnparcelWithClassLoader;
        return bundleUnparcelWithClassLoader == null ? Bundle.EMPTY : new Bundle(this.mSessionInfo);
    }
}
