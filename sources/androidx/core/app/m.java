package androidx.core.app;

import android.app.Notification;
import android.content.Context;
import android.widget.RemoteViews;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class m {
    public static RemoteViews a(Notification.Builder builder) {
        return builder.createHeadsUpContentView();
    }

    public static RemoteViews b(Notification.Builder builder) {
        return builder.createContentView();
    }

    public static RemoteViews c(Notification.Builder builder) {
        return builder.createHeadsUpContentView();
    }

    public static Notification.Builder d(Context context, Notification notification) {
        return Notification.Builder.recoverBuilder(context, notification);
    }
}
