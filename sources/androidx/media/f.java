package androidx.media;

import android.os.Bundle;
import android.os.Parcelable;
import android.support.v4.media.MediaBrowserCompat;
import defpackage.vl1;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f extends MediaBrowserServiceCompat.Result {
    public final /* synthetic */ vl1 f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public f(Object obj, vl1 vl1Var) {
        super(obj);
        this.f = vl1Var;
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void d(Object obj) {
        List list = (List) obj;
        int i = this.e & 4;
        vl1 vl1Var = this.f;
        if (i != 0 || list == null) {
            vl1Var.b(-1, null);
            return;
        }
        Bundle bundle = new Bundle();
        bundle.putParcelableArray(MediaBrowserServiceCompat.KEY_SEARCH_RESULTS, (Parcelable[]) list.toArray(new MediaBrowserCompat.MediaItem[0]));
        vl1Var.b(0, bundle);
    }
}
