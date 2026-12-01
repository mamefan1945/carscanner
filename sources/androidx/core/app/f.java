package androidx.core.app;

import android.app.Notification;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class f {
    public static int a(Notification.Action action) {
        return action.getEmphasisHint();
    }

    public static int b(Notification.Action action) {
        return action.getStyleHint();
    }
}
