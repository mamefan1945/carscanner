package defpackage;

import android.media.session.MediaSession;
import android.os.Bundle;
import android.support.v4.media.session.IMediaSession;
import android.support.v4.media.session.MediaSessionCompat;
import androidx.media.MediaBrowserProtocol;
import androidx.media.m;
import androidx.media.o;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ay0 implements Runnable {
    public final /* synthetic */ MediaSessionCompat.Token a;
    public final /* synthetic */ m b;

    public ay0(o oVar, MediaSessionCompat.Token token) {
        this.b = oVar;
        this.a = token;
    }

    @Override // java.lang.Runnable
    public final void run() {
        m mVar = this.b;
        ArrayList arrayList = mVar.a;
        boolean zIsEmpty = arrayList.isEmpty();
        MediaSessionCompat.Token token = this.a;
        if (!zIsEmpty) {
            IMediaSession extraBinder = token.getExtraBinder();
            if (extraBinder != null) {
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj = arrayList.get(i);
                    i++;
                    ((Bundle) obj).putBinder(MediaBrowserProtocol.EXTRA_SESSION_BINDER, extraBinder.asBinder());
                }
            }
            arrayList.clear();
        }
        mVar.b.setSessionToken((MediaSession.Token) token.getToken());
    }
}
