package defpackage;

import android.content.Context;
import android.os.Bundle;
import android.service.media.MediaBrowserService;
import android.support.v4.media.session.MediaSessionCompat;
import androidx.media.MediaBrowserServiceCompat;
import androidx.media.h;
import androidx.media.p;
import androidx.media.q;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cy0 extends by0 {
    public final /* synthetic */ q c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public cy0(q qVar, Context context) {
        super(qVar, context);
        this.c = qVar;
    }

    @Override // android.service.media.MediaBrowserService
    public final void onLoadChildren(String str, MediaBrowserService.Result result, Bundle bundle) {
        MediaSessionCompat.ensureClassLoader(bundle);
        q qVar = this.c;
        MediaBrowserServiceCompat mediaBrowserServiceCompat = qVar.f;
        h hVar = mediaBrowserServiceCompat.c;
        p pVar = new p(qVar, str, new gv0(result, (byte) 27), bundle);
        mediaBrowserServiceCompat.f = hVar;
        mediaBrowserServiceCompat.onLoadChildren(str, pVar, bundle);
        mediaBrowserServiceCompat.f = null;
        mediaBrowserServiceCompat.f = null;
    }
}
