package androidx.media;

import android.os.Bundle;
import defpackage.cy0;
import defpackage.my1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class q extends o {
    public final /* synthetic */ MediaBrowserServiceCompat f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public q(MediaBrowserServiceCompat mediaBrowserServiceCompat) {
        super(mediaBrowserServiceCompat);
        this.f = mediaBrowserServiceCompat;
    }

    @Override // androidx.media.o, androidx.media.i
    public final void a() {
        cy0 cy0Var = new cy0(this, this.f);
        this.b = cy0Var;
        cy0Var.onCreate();
    }

    @Override // androidx.media.m, androidx.media.i
    public final Bundle b() {
        MediaBrowserServiceCompat mediaBrowserServiceCompat = this.f;
        h hVar = mediaBrowserServiceCompat.f;
        if (hVar == null) {
            my1.k("This should be called inside of onGetRoot, onLoadChildren, onLoadItem, onSearch, or onCustomAction methods");
            return null;
        }
        if (hVar == mediaBrowserServiceCompat.c) {
            return this.b.getBrowserRootHints();
        }
        if (hVar.rootHints == null) {
            return null;
        }
        return new Bundle(mediaBrowserServiceCompat.f.rootHints);
    }

    @Override // androidx.media.m
    public final void e(Bundle bundle, String str) {
        if (bundle != null) {
            this.b.notifyChildrenChanged(str, bundle);
        } else {
            super.e(bundle, str);
        }
    }
}
