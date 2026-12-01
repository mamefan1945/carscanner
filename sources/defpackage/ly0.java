package defpackage;

import android.net.Uri;
import android.os.Bundle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ly0 extends ky0 {
    @Override // android.support.v4.media.session.j, android.support.v4.media.session.MediaControllerCompat.TransportControls
    public final void prepare() {
        this.mControlsFwk.prepare();
    }

    @Override // android.support.v4.media.session.j, android.support.v4.media.session.MediaControllerCompat.TransportControls
    public final void prepareFromMediaId(String str, Bundle bundle) {
        this.mControlsFwk.prepareFromMediaId(str, bundle);
    }

    @Override // android.support.v4.media.session.j, android.support.v4.media.session.MediaControllerCompat.TransportControls
    public final void prepareFromSearch(String str, Bundle bundle) {
        this.mControlsFwk.prepareFromSearch(str, bundle);
    }

    @Override // android.support.v4.media.session.j, android.support.v4.media.session.MediaControllerCompat.TransportControls
    public final void prepareFromUri(Uri uri, Bundle bundle) {
        this.mControlsFwk.prepareFromUri(uri, bundle);
    }
}
