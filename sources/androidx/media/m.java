package androidx.media;

import android.os.Bundle;
import android.os.IBinder;
import android.os.Messenger;
import androidx.core.util.Pair;
import defpackage.by0;
import defpackage.my1;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class m implements i {
    public final ArrayList a = new ArrayList();
    public by0 b;
    public Messenger c;
    public final /* synthetic */ MediaBrowserServiceCompat d;

    public m(MediaBrowserServiceCompat mediaBrowserServiceCompat) {
        this.d = mediaBrowserServiceCompat;
    }

    @Override // androidx.media.i
    public Bundle b() {
        if (this.c != null) {
            MediaBrowserServiceCompat mediaBrowserServiceCompat = this.d;
            h hVar = mediaBrowserServiceCompat.f;
            if (hVar == null) {
                my1.k("This should be called inside of onGetRoot, onLoadChildren, onLoadItem, onSearch, or onCustomAction methods");
                return null;
            }
            if (hVar.rootHints != null) {
                return new Bundle(mediaBrowserServiceCompat.f.rootHints);
            }
        }
        return null;
    }

    @Override // androidx.media.i
    public MediaSessionManager.RemoteUserInfo c() {
        h hVar = this.d.f;
        if (hVar != null) {
            return hVar.browserInfo;
        }
        my1.k("This should be called inside of onGetRoot, onLoadChildren, onLoadItem, onSearch, or onCustomAction methods");
        return null;
    }

    public final void d(h hVar, String str, Bundle bundle) {
        List<Pair<IBinder, Bundle>> list = hVar.subscriptions.get(str);
        if (list != null) {
            for (Pair<IBinder, Bundle> pair : list) {
                if (MediaBrowserCompatUtils.hasDuplicatedItems(bundle, pair.second)) {
                    this.d.b(str, hVar, pair.second, bundle);
                }
            }
        }
    }

    public void e(Bundle bundle, String str) {
        this.b.notifyChildrenChanged(str);
    }
}
