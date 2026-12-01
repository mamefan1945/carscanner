package defpackage;

import android.content.Context;
import android.service.media.MediaBrowserService;
import androidx.media.MediaBrowserServiceCompat;
import androidx.media.l;
import androidx.media.n;
import androidx.media.o;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class by0 extends l {
    public final /* synthetic */ o b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public by0(o oVar, Context context) {
        super(oVar, context);
        this.b = oVar;
    }

    @Override // android.service.media.MediaBrowserService
    public final void onLoadItem(String str, MediaBrowserService.Result result) {
        n nVar = new n(str, new gv0((Object) result, (byte) 27));
        MediaBrowserServiceCompat mediaBrowserServiceCompat = this.b.e;
        mediaBrowserServiceCompat.f = mediaBrowserServiceCompat.c;
        mediaBrowserServiceCompat.onLoadItem(str, nVar);
        mediaBrowserServiceCompat.f = null;
    }
}
