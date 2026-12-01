package androidx.media;

import android.os.Bundle;
import defpackage.ib;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k implements Runnable {
    public final /* synthetic */ MediaSessionManager.RemoteUserInfo a;
    public final /* synthetic */ String b;
    public final /* synthetic */ Bundle c;
    public final /* synthetic */ m d;

    public k(o oVar, MediaSessionManager.RemoteUserInfo remoteUserInfo, String str, Bundle bundle) {
        this.d = oVar;
        this.a = remoteUserInfo;
        this.b = str;
        this.c = bundle;
    }

    @Override // java.lang.Runnable
    public final void run() {
        int i = 0;
        while (true) {
            m mVar = this.d;
            ib ibVar = mVar.d.e;
            if (i >= ibVar.c) {
                return;
            }
            h hVar = (h) ibVar.h(i);
            if (hVar.browserInfo.equals(this.a)) {
                mVar.d(hVar, this.b, this.c);
            }
            i++;
        }
    }
}
