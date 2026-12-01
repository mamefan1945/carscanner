package android.support.v4.media.session;

import android.os.Handler;
import android.os.Looper;
import android.os.Message;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r extends Handler {
    public final MediaSessionCompat.RegistrationCallback a;

    public r(Looper looper, MediaSessionCompat.RegistrationCallback registrationCallback) {
        super(looper);
        this.a = registrationCallback;
    }

    @Override // android.os.Handler
    public final void handleMessage(Message message) {
        super.handleMessage(message);
        int i = message.what;
        MediaSessionCompat.RegistrationCallback registrationCallback = this.a;
        if (i == 1001) {
            registrationCallback.b();
        } else {
            if (i != 1002) {
                return;
            }
            registrationCallback.a();
        }
    }
}
