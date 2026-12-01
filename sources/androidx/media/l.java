package androidx.media;

import android.content.Context;
import android.os.Bundle;
import android.os.Messenger;
import android.service.media.MediaBrowserService;
import android.support.v4.media.session.IMediaSession;
import android.support.v4.media.session.MediaSessionCompat;
import defpackage.gv0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class l extends MediaBrowserService {
    public final /* synthetic */ o a;

    public l(o oVar, Context context) {
        this.a = oVar;
        attachBaseContext(context);
    }

    @Override // android.service.media.MediaBrowserService
    public final MediaBrowserService.BrowserRoot onGetRoot(String str, int i, Bundle bundle) {
        int i2;
        Bundle extras;
        MediaBrowserServiceCompat.BrowserRoot browserRoot;
        MediaSessionCompat.ensureClassLoader(bundle);
        o oVar = this.a;
        MediaBrowserServiceCompat mediaBrowserServiceCompat = oVar.d;
        Bundle bundle2 = bundle == null ? null : new Bundle(bundle);
        if (bundle2 == null || bundle2.getInt(MediaBrowserProtocol.EXTRA_CLIENT_VERSION, 0) == 0) {
            i2 = -1;
            extras = null;
        } else {
            bundle2.remove(MediaBrowserProtocol.EXTRA_CLIENT_VERSION);
            oVar.c = new Messenger(mediaBrowserServiceCompat.g);
            Bundle bundle3 = new Bundle();
            bundle3.putInt(MediaBrowserProtocol.EXTRA_SERVICE_VERSION, 2);
            bundle3.putBinder(MediaBrowserProtocol.EXTRA_MESSENGER_BINDER, oVar.c.getBinder());
            MediaSessionCompat.Token token = mediaBrowserServiceCompat.h;
            if (token != null) {
                IMediaSession extraBinder = token.getExtraBinder();
                bundle3.putBinder(MediaBrowserProtocol.EXTRA_SESSION_BINDER, extraBinder == null ? null : extraBinder.asBinder());
            } else {
                oVar.a.add(bundle3);
            }
            int i3 = bundle2.getInt(MediaBrowserProtocol.EXTRA_CALLING_PID, -1);
            bundle2.remove(MediaBrowserProtocol.EXTRA_CALLING_PID);
            i2 = i3;
            extras = bundle3;
        }
        h hVar = new h(mediaBrowserServiceCompat, str, i2, i, bundle2, null);
        mediaBrowserServiceCompat.f = hVar;
        MediaBrowserServiceCompat.BrowserRoot browserRootOnGetRoot = mediaBrowserServiceCompat.onGetRoot(str, i, bundle2);
        mediaBrowserServiceCompat.f = null;
        if (browserRootOnGetRoot == null) {
            browserRoot = null;
        } else {
            if (oVar.c != null) {
                mediaBrowserServiceCompat.d.add(hVar);
            }
            if (extras == null) {
                extras = browserRootOnGetRoot.getExtras();
            } else if (browserRootOnGetRoot.getExtras() != null) {
                extras.putAll(browserRootOnGetRoot.getExtras());
            }
            browserRoot = new MediaBrowserServiceCompat.BrowserRoot(browserRootOnGetRoot.getRootId(), extras);
        }
        if (browserRoot == null) {
            return null;
        }
        return new MediaBrowserService.BrowserRoot(browserRoot.a, browserRoot.b);
    }

    @Override // android.service.media.MediaBrowserService
    public final void onLoadChildren(String str, MediaBrowserService.Result result) {
        j jVar = new j(str, new gv0((Object) result, (byte) 27));
        MediaBrowserServiceCompat mediaBrowserServiceCompat = this.a.d;
        mediaBrowserServiceCompat.f = mediaBrowserServiceCompat.c;
        mediaBrowserServiceCompat.onLoadChildren(str, jVar);
        mediaBrowserServiceCompat.f = null;
    }
}
