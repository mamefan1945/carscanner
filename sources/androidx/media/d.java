package androidx.media;

import android.os.Bundle;
import android.os.RemoteException;
import android.util.Log;
import defpackage.b2;
import defpackage.hy0;
import defpackage.ib;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d extends MediaBrowserServiceCompat.Result {
    public final /* synthetic */ h f;
    public final /* synthetic */ String g;
    public final /* synthetic */ Bundle h;
    public final /* synthetic */ Bundle i;
    public final /* synthetic */ MediaBrowserServiceCompat j;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public d(MediaBrowserServiceCompat mediaBrowserServiceCompat, String str, h hVar, String str2, Bundle bundle, Bundle bundle2) {
        super(str);
        this.j = mediaBrowserServiceCompat;
        this.f = hVar;
        this.g = str2;
        this.h = bundle;
        this.i = bundle2;
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void d(Object obj) {
        List listA = (List) obj;
        ib ibVar = this.j.e;
        h hVar = this.f;
        Object obj2 = ibVar.get(((hy0) hVar.callbacks).a.getBinder());
        String str = this.g;
        if (obj2 != hVar) {
            if (MediaBrowserServiceCompat.i) {
                Log.d("MBServiceCompat", "Not sending onLoadChildren result for connection that has been disconnected. pkg=" + hVar.pkg + " id=" + str);
                return;
            }
            return;
        }
        int i = this.e & 1;
        Bundle bundle = this.h;
        if (i != 0) {
            listA = MediaBrowserServiceCompat.a(listA, bundle);
        }
        try {
            ((hy0) hVar.callbacks).a(str, listA, bundle, this.i);
        } catch (RemoteException unused) {
            StringBuilder sbV = b2.v("Calling onLoadChildren() failed for id=", str, " package=");
            sbV.append(hVar.pkg);
            Log.w("MBServiceCompat", sbV.toString());
        }
    }
}
