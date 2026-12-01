package androidx.browser.auth;

import android.app.PendingIntent;
import android.content.ComponentName;
import android.support.customtabs.IAuthTabCallback;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AuthTabSession {
    public final IAuthTabCallback a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class PendingSession {
        public final PendingIntent a;
        public final Executor b;
        public final AuthTabCallback c;

        public PendingSession(PendingIntent pendingIntent, Executor executor, AuthTabCallback authTabCallback) {
            this.a = pendingIntent;
            this.b = executor;
            this.c = authTabCallback;
        }

        public AuthTabCallback getCallback() {
            return this.c;
        }

        public Executor getExecutor() {
            return this.b;
        }

        public PendingIntent getId() {
            return this.a;
        }
    }

    public AuthTabSession(IAuthTabCallback iAuthTabCallback, ComponentName componentName, PendingIntent pendingIntent) {
        this.a = iAuthTabCallback;
    }
}
