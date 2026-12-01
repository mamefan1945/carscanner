package androidx.media;

import android.os.Bundle;
import android.os.Parcel;
import android.service.media.MediaBrowserService;
import android.support.v4.media.MediaBrowserCompat;
import defpackage.gv0;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p extends MediaBrowserServiceCompat.Result {
    public final /* synthetic */ gv0 f;
    public final /* synthetic */ Bundle g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public p(q qVar, String str, gv0 gv0Var, Bundle bundle) {
        super(str);
        this.f = gv0Var;
        this.g = bundle;
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void d(Object obj) {
        List<MediaBrowserCompat.MediaItem> listA = (List) obj;
        gv0 gv0Var = this.f;
        if (listA == null) {
            gv0Var.r(null);
            return;
        }
        if ((this.e & 1) != 0) {
            listA = MediaBrowserServiceCompat.a(listA, this.g);
        }
        ArrayList arrayList = new ArrayList(listA.size());
        for (MediaBrowserCompat.MediaItem mediaItem : listA) {
            Parcel parcelObtain = Parcel.obtain();
            mediaItem.writeToParcel(parcelObtain, 0);
            arrayList.add(parcelObtain);
        }
        gv0Var.r(arrayList);
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void detach() {
        ((MediaBrowserService.Result) this.f.b).detach();
    }
}
