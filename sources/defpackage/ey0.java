package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.os.RemoteException;
import android.text.TextUtils;
import android.util.Log;
import androidx.media.MediaBrowserServiceCompat;
import androidx.media.h;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ey0 implements Runnable {
    public final /* synthetic */ hy0 a;
    public final /* synthetic */ int b;
    public final /* synthetic */ String c;
    public final /* synthetic */ int d;
    public final /* synthetic */ Bundle e;
    public final /* synthetic */ gv0 f;

    public ey0(int i, int i2, gv0 gv0Var, hy0 hy0Var, Bundle bundle, String str) {
        this.f = gv0Var;
        this.a = hy0Var;
        this.b = i;
        this.c = str;
        this.d = i2;
        this.e = bundle;
    }

    @Override // java.lang.Runnable
    public final void run() {
        h hVar;
        hy0 hy0Var = this.a;
        IBinder binder = hy0Var.a.getBinder();
        gv0 gv0Var = this.f;
        ((MediaBrowserServiceCompat) gv0Var.b).e.remove(binder);
        MediaBrowserServiceCompat mediaBrowserServiceCompat = (MediaBrowserServiceCompat) gv0Var.b;
        Iterator it = mediaBrowserServiceCompat.d.iterator();
        while (true) {
            hVar = null;
            if (!it.hasNext()) {
                break;
            }
            h hVar2 = (h) it.next();
            if (hVar2.uid == this.b) {
                hVar = (TextUtils.isEmpty(this.c) || this.d <= 0) ? new h(mediaBrowserServiceCompat, hVar2.pkg, hVar2.pid, hVar2.uid, this.e, hy0Var) : null;
                it.remove();
                break;
            }
        }
        if (hVar == null) {
            hVar = new h(mediaBrowserServiceCompat, this.c, this.d, this.b, this.e, hy0Var);
        }
        mediaBrowserServiceCompat.e.put(binder, hVar);
        try {
            binder.linkToDeath(hVar, 0);
        } catch (RemoteException unused) {
            Log.w("MBServiceCompat", "IBinder is already dead.");
        }
    }
}
