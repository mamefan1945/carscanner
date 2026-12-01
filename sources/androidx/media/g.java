package androidx.media;

import android.os.Bundle;
import defpackage.vl1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g extends MediaBrowserServiceCompat.Result {
    public final /* synthetic */ vl1 f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public g(Object obj, vl1 vl1Var) {
        super(obj);
        this.f = vl1Var;
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void b(Bundle bundle) {
        this.f.b(-1, bundle);
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void c(Bundle bundle) {
        this.f.b(1, bundle);
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void d(Object obj) {
        this.f.b(0, (Bundle) obj);
    }
}
