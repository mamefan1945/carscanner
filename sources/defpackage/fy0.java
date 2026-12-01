package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.util.Log;
import androidx.core.util.Pair;
import androidx.media.MediaBrowserCompatUtils;
import androidx.media.MediaBrowserServiceCompat;
import androidx.media.f;
import androidx.media.g;
import androidx.media.h;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fy0 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ hy0 b;
    public final /* synthetic */ String c;
    public final /* synthetic */ Bundle d;
    public final /* synthetic */ Object e;
    public final /* synthetic */ gv0 f;

    public fy0(gv0 gv0Var, hy0 hy0Var, String str, IBinder iBinder, Bundle bundle) {
        this.a = (byte) 2;
        this.f = gv0Var;
        this.b = hy0Var;
        this.c = str;
        this.e = iBinder;
        this.d = bundle;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        Bundle bundle = this.d;
        Object obj = this.e;
        gv0 gv0Var = this.f;
        hy0 hy0Var = this.b;
        String str = this.c;
        switch (b) {
            case 0:
                h hVar = (h) ((MediaBrowserServiceCompat) gv0Var.b).e.get(hy0Var.a.getBinder());
                if (hVar == null) {
                    Log.w("MBServiceCompat", "search for callback that isn't registered query=" + str);
                    break;
                } else {
                    MediaBrowserServiceCompat mediaBrowserServiceCompat = (MediaBrowserServiceCompat) gv0Var.b;
                    f fVar = new f(str, (vl1) obj);
                    mediaBrowserServiceCompat.f = hVar;
                    mediaBrowserServiceCompat.onSearch(str, bundle, fVar);
                    mediaBrowserServiceCompat.f = null;
                    if (!fVar.a()) {
                        my1.k(b2.p("onSearch must call detach() or sendResult() before returning for query=", str));
                        break;
                    }
                }
                break;
            case 1:
                h hVar2 = (h) ((MediaBrowserServiceCompat) gv0Var.b).e.get(hy0Var.a.getBinder());
                if (hVar2 == null) {
                    Log.w("MBServiceCompat", "sendCustomAction for callback that isn't registered action=" + str + ", extras=" + bundle);
                    break;
                } else {
                    MediaBrowserServiceCompat mediaBrowserServiceCompat2 = (MediaBrowserServiceCompat) gv0Var.b;
                    g gVar = new g(str, (vl1) obj);
                    mediaBrowserServiceCompat2.f = hVar2;
                    mediaBrowserServiceCompat2.onCustomAction(str, bundle, gVar);
                    mediaBrowserServiceCompat2.f = null;
                    if (!gVar.a()) {
                        jj1.i("onCustomAction must call detach() or sendResult() or sendError() before returning for action=", str, " extras=", bundle);
                        break;
                    }
                }
                break;
            default:
                h hVar3 = (h) ((MediaBrowserServiceCompat) gv0Var.b).e.get(hy0Var.a.getBinder());
                if (hVar3 == null) {
                    Log.w("MBServiceCompat", "addSubscription for callback that isn't registered id=" + str);
                } else {
                    MediaBrowserServiceCompat mediaBrowserServiceCompat3 = (MediaBrowserServiceCompat) gv0Var.b;
                    IBinder iBinder = (IBinder) obj;
                    List<Pair<IBinder, Bundle>> arrayList = hVar3.subscriptions.get(str);
                    if (arrayList == null) {
                        arrayList = new ArrayList<>();
                    }
                    for (Pair<IBinder, Bundle> pair : arrayList) {
                        if (iBinder == pair.first && MediaBrowserCompatUtils.areSameOptions(bundle, pair.second)) {
                            break;
                        }
                    }
                    arrayList.add(new Pair<>(iBinder, bundle));
                    hVar3.subscriptions.put(str, arrayList);
                    mediaBrowserServiceCompat3.b(str, hVar3, bundle, null);
                    mediaBrowserServiceCompat3.f = hVar3;
                    mediaBrowserServiceCompat3.onSubscribe(str, bundle);
                    mediaBrowserServiceCompat3.f = null;
                }
                break;
        }
    }

    public /* synthetic */ fy0(gv0 gv0Var, hy0 hy0Var, String str, Bundle bundle, vl1 vl1Var, byte b) {
        this.a = b;
        this.f = gv0Var;
        this.b = hy0Var;
        this.c = str;
        this.d = bundle;
        this.e = vl1Var;
    }
}
