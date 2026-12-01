package android.support.v4.media.session;

import android.os.Handler;
import android.os.Looper;
import android.os.Message;
import androidx.media.MediaSessionManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l extends Handler {
    public final /* synthetic */ MediaSessionCompat.Callback a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public l(MediaSessionCompat.Callback callback, Looper looper) {
        super(looper);
        this.a = callback;
    }

    @Override // android.os.Handler
    public final void handleMessage(Message message) {
        n nVar;
        MediaSessionCompat.Callback callback;
        l lVar;
        if (message.what == 1) {
            synchronized (this.a.a) {
                nVar = (n) this.a.d.get();
                callback = this.a;
                lVar = callback.e;
            }
            if (nVar == null || callback != ((p) nVar).e() || lVar == null) {
                return;
            }
            nVar.b((MediaSessionManager.RemoteUserInfo) message.obj);
            this.a.a(nVar, lVar);
            nVar.b(null);
        }
    }
}
