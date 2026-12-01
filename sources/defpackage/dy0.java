package defpackage;

import android.os.IBinder;
import androidx.media.MediaBrowserServiceCompat;
import androidx.media.h;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dy0 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ hy0 b;
    public final /* synthetic */ gv0 c;

    public /* synthetic */ dy0(gv0 gv0Var, hy0 hy0Var, byte b) {
        this.a = b;
        this.c = gv0Var;
        this.b = hy0Var;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        gv0 gv0Var = this.c;
        hy0 hy0Var = this.b;
        switch (b) {
            case 0:
                h hVar = (h) ((MediaBrowserServiceCompat) gv0Var.b).e.remove(hy0Var.a.getBinder());
                if (hVar != null) {
                    ((hy0) hVar.callbacks).a.getBinder().unlinkToDeath(hVar, 0);
                }
                break;
            default:
                IBinder binder = hy0Var.a.getBinder();
                h hVar2 = (h) ((MediaBrowserServiceCompat) gv0Var.b).e.remove(binder);
                if (hVar2 != null) {
                    binder.unlinkToDeath(hVar2, 0);
                }
                break;
        }
    }
}
