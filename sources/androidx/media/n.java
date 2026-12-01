package androidx.media;

import android.os.Parcel;
import android.service.media.MediaBrowserService;
import android.support.v4.media.MediaBrowserCompat;
import defpackage.gv0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n extends MediaBrowserServiceCompat.Result {
    public final /* synthetic */ gv0 f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public n(String str, gv0 gv0Var) {
        super(str);
        this.f = gv0Var;
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void d(Object obj) {
        MediaBrowserCompat.MediaItem mediaItem = (MediaBrowserCompat.MediaItem) obj;
        gv0 gv0Var = this.f;
        if (mediaItem == null) {
            gv0Var.r(null);
            return;
        }
        Parcel parcelObtain = Parcel.obtain();
        mediaItem.writeToParcel(parcelObtain, 0);
        gv0Var.r(parcelObtain);
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void detach() {
        ((MediaBrowserService.Result) this.f.b).detach();
    }
}
