package android.support.v4.media;

import android.os.Bundle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i implements Runnable {
    public final /* synthetic */ MediaBrowserCompat.CustomActionCallback a;
    public final /* synthetic */ String b;
    public final /* synthetic */ Bundle c;

    public i(String str, Bundle bundle, MediaBrowserCompat.CustomActionCallback customActionCallback) {
        this.a = customActionCallback;
        this.b = str;
        this.c = bundle;
    }

    @Override // java.lang.Runnable
    public final void run() {
        this.a.onError(this.b, this.c, null);
    }
}
