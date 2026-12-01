package androidx.media;

import android.os.Bundle;
import android.support.v4.media.MediaBrowserCompat;
import defpackage.vl1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e extends MediaBrowserServiceCompat.Result {
    public final /* synthetic */ vl1 f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public e(Object obj, vl1 vl1Var) {
        super(obj);
        this.f = vl1Var;
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void d(Object obj) {
        MediaBrowserCompat.MediaItem mediaItem = (MediaBrowserCompat.MediaItem) obj;
        int i = this.e & 2;
        vl1 vl1Var = this.f;
        if (i != 0) {
            vl1Var.b(-1, null);
            return;
        }
        Bundle bundle = new Bundle();
        bundle.putParcelable(MediaBrowserServiceCompat.KEY_MEDIA_ITEM, mediaItem);
        vl1Var.b(0, bundle);
    }
}
