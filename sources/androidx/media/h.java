package androidx.media;

import android.os.Bundle;
import android.os.IBinder;
import androidx.core.util.Pair;
import defpackage.gy0;
import defpackage.h2;
import defpackage.hy0;
import java.util.HashMap;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h implements IBinder.DeathRecipient {
    public final /* synthetic */ MediaBrowserServiceCompat a;
    public final MediaSessionManager.RemoteUserInfo browserInfo;
    public final gy0 callbacks;
    public final int pid;
    public final String pkg;
    public MediaBrowserServiceCompat.BrowserRoot root;
    public final Bundle rootHints;
    public final HashMap<String, List<Pair<IBinder, Bundle>>> subscriptions = new HashMap<>();
    public final int uid;

    public h(MediaBrowserServiceCompat mediaBrowserServiceCompat, String str, int i, int i2, Bundle bundle, hy0 hy0Var) {
        this.a = mediaBrowserServiceCompat;
        this.pkg = str;
        this.pid = i;
        this.uid = i2;
        this.browserInfo = new MediaSessionManager.RemoteUserInfo(str, i, i2);
        this.rootHints = bundle;
        this.callbacks = hy0Var;
    }

    @Override // android.os.IBinder.DeathRecipient
    public final void binderDied() {
        this.a.g.post(new h2(this, (byte) 12));
    }
}
