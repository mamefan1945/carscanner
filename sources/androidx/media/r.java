package androidx.media;

import defpackage.my1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r extends q {
    public final /* synthetic */ MediaBrowserServiceCompat g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public r(MediaBrowserServiceCompat mediaBrowserServiceCompat) {
        super(mediaBrowserServiceCompat);
        this.g = mediaBrowserServiceCompat;
    }

    @Override // androidx.media.m, androidx.media.i
    public final MediaSessionManager.RemoteUserInfo c() {
        MediaBrowserServiceCompat mediaBrowserServiceCompat = this.g;
        h hVar = mediaBrowserServiceCompat.f;
        if (hVar != null) {
            return hVar == mediaBrowserServiceCompat.c ? new MediaSessionManager.RemoteUserInfo(this.b.getCurrentBrowserInfo()) : hVar.browserInfo;
        }
        my1.k("This should be called inside of onGetRoot, onLoadChildren, onLoadItem, onSearch, or onCustomAction methods");
        return null;
    }
}
