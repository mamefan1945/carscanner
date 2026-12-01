package androidx.media;

import android.app.Service;
import android.content.Context;
import android.content.Intent;
import android.os.Build;
import android.os.Bundle;
import android.os.IBinder;
import android.support.v4.media.MediaBrowserCompat;
import android.support.v4.media.session.MediaSessionCompat;
import android.util.Log;
import defpackage.ae;
import defpackage.ay0;
import defpackage.gi0;
import defpackage.gv0;
import defpackage.ib;
import defpackage.jj1;
import defpackage.kq0;
import defpackage.my1;
import java.io.FileDescriptor;
import java.io.PrintWriter;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public abstract class MediaBrowserServiceCompat extends Service {
    public static final String KEY_MEDIA_ITEM = "media_item";
    public static final String KEY_SEARCH_RESULTS = "search_results";
    public static final int RESULT_ERROR = -1;
    public static final int RESULT_OK = 0;
    public static final int RESULT_PROGRESS_UPDATE = 1;
    public static final String SERVICE_INTERFACE = "android.media.browse.MediaBrowserService";
    public static final boolean i = Log.isLoggable("MBServiceCompat", 3);
    public o a;
    public final gv0 b = new gv0((Object) this, (byte) 28);
    public final h c = new h(this, MediaSessionManager.RemoteUserInfo.LEGACY_CONTROLLER, -1, -1, null, null);
    public final ArrayList d = new ArrayList();
    public final ib e = new ib(0);
    public h f;
    public final t g;
    public MediaSessionCompat.Token h;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static final class BrowserRoot {
        public static final String EXTRA_OFFLINE = "android.service.media.extra.OFFLINE";
        public static final String EXTRA_RECENT = "android.service.media.extra.RECENT";
        public static final String EXTRA_SUGGESTED = "android.service.media.extra.SUGGESTED";

        @Deprecated
        public static final String EXTRA_SUGGESTION_KEYWORDS = "android.service.media.extra.SUGGESTION_KEYWORDS";
        public final String a;
        public final Bundle b;

        public BrowserRoot(String str, Bundle bundle) {
            if (str == null) {
                jj1.h("The root id in BrowserRoot cannot be null. Use null for BrowserRoot instead");
                throw null;
            }
            this.a = str;
            this.b = bundle;
        }

        public Bundle getExtras() {
            return this.b;
        }

        public String getRootId() {
            return this.a;
        }
    }

    public MediaBrowserServiceCompat() {
        t tVar = new t();
        tVar.a = this;
        this.g = tVar;
    }

    public static List a(List list, Bundle bundle) {
        if (list == null) {
            return null;
        }
        int i2 = bundle.getInt(MediaBrowserCompat.EXTRA_PAGE, -1);
        int i3 = bundle.getInt(MediaBrowserCompat.EXTRA_PAGE_SIZE, -1);
        if (i2 == -1 && i3 == -1) {
            return list;
        }
        int i4 = i3 * i2;
        int size = i4 + i3;
        if (i2 < 0 || i3 < 1 || i4 >= list.size()) {
            return Collections.EMPTY_LIST;
        }
        if (size > list.size()) {
            size = list.size();
        }
        return list.subList(i4, size);
    }

    public void attachToBaseContext(Context context) {
        attachBaseContext(context);
    }

    public final void b(String str, h hVar, Bundle bundle, Bundle bundle2) {
        d dVar = new d(this, str, hVar, str, bundle, bundle2);
        this.f = hVar;
        if (bundle == null) {
            onLoadChildren(str, dVar);
        } else {
            onLoadChildren(str, dVar, bundle);
        }
        this.f = null;
        if (dVar.a()) {
            return;
        }
        kq0.q("onLoadChildren must call detach() or sendResult() before returning for package=", hVar.pkg, " id=", str);
    }

    public final Bundle getBrowserRootHints() {
        return this.a.b();
    }

    public final MediaSessionManager.RemoteUserInfo getCurrentBrowserInfo() {
        return this.a.c();
    }

    public MediaSessionCompat.Token getSessionToken() {
        return this.h;
    }

    public void notifyChildrenChanged(MediaSessionManager.RemoteUserInfo remoteUserInfo, String str, Bundle bundle) {
        if (remoteUserInfo == null) {
            jj1.h("remoteUserInfo cannot be null in notifyChildrenChanged");
            return;
        }
        if (str == null) {
            jj1.h("parentId cannot be null in notifyChildrenChanged");
        } else if (bundle == null) {
            jj1.h("options cannot be null in notifyChildrenChanged");
        } else {
            o oVar = this.a;
            oVar.d.g.post(new k(oVar, remoteUserInfo, str, bundle));
        }
    }

    @Override // android.app.Service
    public IBinder onBind(Intent intent) {
        return this.a.b.onBind(intent);
    }

    @Override // android.app.Service
    public final void onCreate() {
        o oVar;
        super.onCreate();
        int i2 = Build.VERSION.SDK_INT;
        if (i2 >= 28) {
            oVar = new r(this);
            this.a = oVar;
        } else if (i2 >= 26) {
            oVar = new q(this);
            this.a = oVar;
        } else {
            oVar = new o(this);
            this.a = oVar;
        }
        oVar.a();
    }

    public void onCustomAction(String str, Bundle bundle, Result<Bundle> result) {
        result.sendError(null);
    }

    @Override // android.app.Service
    public final void onDestroy() {
        this.g.a = null;
    }

    public abstract BrowserRoot onGetRoot(String str, int i2, Bundle bundle);

    public abstract void onLoadChildren(String str, Result<List<MediaBrowserCompat.MediaItem>> result);

    public void onLoadChildren(String str, Result<List<MediaBrowserCompat.MediaItem>> result, Bundle bundle) {
        result.e = (byte) 1;
        onLoadChildren(str, result);
    }

    public void onLoadItem(String str, Result<MediaBrowserCompat.MediaItem> result) {
        result.e = (byte) 2;
        result.sendResult(null);
    }

    public void onSearch(String str, Bundle bundle, Result<List<MediaBrowserCompat.MediaItem>> result) {
        result.e = (byte) 4;
        result.sendResult(null);
    }

    public void setSessionToken(MediaSessionCompat.Token token) {
        if (token == null) {
            jj1.h("Session token may not be null");
        } else {
            if (this.h != null) {
                my1.k("The session token has already been set");
                return;
            }
            this.h = token;
            o oVar = this.a;
            oVar.d.g.a(new ay0(oVar, token));
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static class Result<T> {
        public final Object a;
        public boolean b;
        public boolean c;
        public boolean d;
        public byte e;

        public Result(Object obj) {
            this.a = obj;
        }

        public final boolean a() {
            return this.b || this.c || this.d;
        }

        public void b(Bundle bundle) {
            throw new UnsupportedOperationException("It is not supported to send an error for " + this.a);
        }

        public void c(Bundle bundle) {
            throw new UnsupportedOperationException("It is not supported to send an interim update for " + this.a);
        }

        public void detach() {
            boolean z = this.b;
            Object obj = this.a;
            if (z) {
                gi0.g(obj, "detach() called when detach() had already been called for: ");
                return;
            }
            if (this.c) {
                gi0.g(obj, "detach() called when sendResult() had already been called for: ");
            } else if (this.d) {
                gi0.g(obj, "detach() called when sendError() had already been called for: ");
            } else {
                this.b = true;
            }
        }

        public void sendError(Bundle bundle) {
            if (this.c || this.d) {
                jj1.c(this.a, "sendError() called when either sendResult() or sendError() had already been called for: ");
            } else {
                this.d = true;
                b(bundle);
            }
        }

        public void sendProgressUpdate(Bundle bundle) {
            if (this.c || this.d) {
                jj1.c(this.a, "sendProgressUpdate() called when either sendResult() or sendError() had already been called for: ");
                return;
            }
            if (bundle != null && bundle.containsKey(MediaBrowserCompat.EXTRA_DOWNLOAD_PROGRESS)) {
                float f = bundle.getFloat(MediaBrowserCompat.EXTRA_DOWNLOAD_PROGRESS);
                if (f < -1.0E-5f || f > 1.00001f) {
                    jj1.h("The value of the EXTRA_DOWNLOAD_PROGRESS field must be a float number within [0.0, 1.0]");
                    return;
                }
            }
            c(bundle);
        }

        public void sendResult(T t) {
            if (this.c || this.d) {
                jj1.c(this.a, "sendResult() called when either sendResult() or sendError() had already been called for: ");
            } else {
                this.c = true;
                d(t);
            }
        }

        public void d(Object obj) {
        }
    }

    public void onUnsubscribe(String str) {
    }

    public void notifyChildrenChanged(String str, Bundle bundle) {
        if (str == null) {
            jj1.h("parentId cannot be null in notifyChildrenChanged");
        } else {
            if (bundle != null) {
                o oVar = this.a;
                oVar.e(bundle, str);
                oVar.d.g.post(new ae(oVar, str, bundle, (byte) 1));
                return;
            }
            jj1.h("options cannot be null in notifyChildrenChanged");
        }
    }

    public void notifyChildrenChanged(String str) {
        if (str != null) {
            o oVar = this.a;
            oVar.e(null, str);
            oVar.d.g.post(new ae(oVar, str, null, (byte) 1));
            return;
        }
        jj1.h("parentId cannot be null in notifyChildrenChanged");
    }

    public void onSubscribe(String str, Bundle bundle) {
    }

    @Override // android.app.Service
    public void dump(FileDescriptor fileDescriptor, PrintWriter printWriter, String[] strArr) {
    }
}
