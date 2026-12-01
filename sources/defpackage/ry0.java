package defpackage;

import androidx.media.MediaSessionManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ry0 extends qy0 {
    @Override // android.support.v4.media.session.p, android.support.v4.media.session.n
    public final MediaSessionManager.RemoteUserInfo c() {
        return new MediaSessionManager.RemoteUserInfo(this.a.getCurrentControllerInfo());
    }

    @Override // android.support.v4.media.session.p, android.support.v4.media.session.n
    public final void b(MediaSessionManager.RemoteUserInfo remoteUserInfo) {
    }
}
