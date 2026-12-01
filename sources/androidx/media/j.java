package androidx.media;

import android.os.Build;
import android.os.Parcel;
import android.service.media.MediaBrowserService;
import android.support.v4.media.MediaBrowserCompat;
import defpackage.gv0;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j extends MediaBrowserServiceCompat.Result {
    public final /* synthetic */ gv0 f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public j(String str, gv0 gv0Var) {
        super(str);
        this.f = gv0Var;
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void d(Object obj) {
        List list;
        List<MediaBrowserCompat.MediaItem> list2 = (List) obj;
        if (list2 == null) {
            list = Build.VERSION.SDK_INT >= 24 ? null : Collections.EMPTY_LIST;
        } else {
            ArrayList arrayList = new ArrayList(list2.size());
            for (MediaBrowserCompat.MediaItem mediaItem : list2) {
                Parcel parcelObtain = Parcel.obtain();
                mediaItem.writeToParcel(parcelObtain, 0);
                arrayList.add(parcelObtain);
            }
            list = arrayList;
        }
        this.f.r(list);
    }

    @Override // androidx.media.MediaBrowserServiceCompat.Result
    public final void detach() {
        ((MediaBrowserService.Result) this.f.b).detach();
    }
}
