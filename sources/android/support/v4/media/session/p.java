package android.support.v4.media.session;

import android.content.Context;
import android.media.session.MediaSession;
import android.os.Build;
import android.os.Bundle;
import android.os.Handler;
import android.os.RemoteCallbackList;
import android.support.v4.media.MediaMetadataCompat;
import android.util.Log;
import androidx.media.MediaSessionManager;
import defpackage.jj1;
import defpackage.va2;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class p implements n {
    public final MediaSession a;
    public final o b;
    public final MediaSessionCompat.Token c;
    public Bundle e;
    public PlaybackStateCompat g;
    public List h;
    public MediaMetadataCompat i;
    public int j;
    public boolean k;
    public int l;
    public int m;
    public MediaSessionCompat.Callback n;
    public r o;
    public MediaSessionManager.RemoteUserInfo p;
    public final Object d = new Object();
    public final RemoteCallbackList f = new RemoteCallbackList();

    public p(Object obj) {
        if (!(obj instanceof MediaSession)) {
            jj1.h("mediaSession is not a valid MediaSession object");
            throw null;
        }
        MediaSession mediaSession = (MediaSession) obj;
        this.a = mediaSession;
        o oVar = new o(this);
        this.b = oVar;
        this.c = new MediaSessionCompat.Token(mediaSession.getSessionToken(), oVar, null);
        this.e = null;
        mediaSession.setFlags(3);
    }

    @Override // android.support.v4.media.session.n
    public void a(int i) {
        this.j = i;
    }

    @Override // android.support.v4.media.session.n
    public void b(MediaSessionManager.RemoteUserInfo remoteUserInfo) {
        synchronized (this.d) {
            this.p = remoteUserInfo;
        }
    }

    @Override // android.support.v4.media.session.n
    public MediaSessionManager.RemoteUserInfo c() {
        MediaSessionManager.RemoteUserInfo remoteUserInfo;
        synchronized (this.d) {
            remoteUserInfo = this.p;
        }
        return remoteUserInfo;
    }

    public MediaSession d(Context context, String str, Bundle bundle) {
        return new MediaSession(context, str);
    }

    public final MediaSessionCompat.Callback e() {
        MediaSessionCompat.Callback callback;
        synchronized (this.d) {
            callback = this.n;
        }
        return callback;
    }

    public final String f() {
        MediaSession mediaSession = this.a;
        if (Build.VERSION.SDK_INT < 24) {
            return null;
        }
        try {
            return (String) mediaSession.getClass().getMethod("getCallingPackage", null).invoke(mediaSession, null);
        } catch (Exception e) {
            Log.e("MediaSessionCompat", "Cannot execute MediaSession.getCallingPackage()", e);
            return null;
        }
    }

    public final void g(MediaSessionCompat.Callback callback, Handler handler) {
        synchronized (this.d) {
            try {
                this.n = callback;
                this.a.setCallback(callback == null ? null : callback.b, handler);
                if (callback != null) {
                    callback.b(this, handler);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public p(Context context, String str, va2 va2Var, Bundle bundle) {
        MediaSession mediaSessionD = d(context, str, bundle);
        this.a = mediaSessionD;
        o oVar = new o(this);
        this.b = oVar;
        this.c = new MediaSessionCompat.Token(mediaSessionD.getSessionToken(), oVar, va2Var);
        this.e = bundle;
        mediaSessionD.setFlags(3);
    }
}
