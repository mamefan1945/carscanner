package androidx.core.app;

import android.app.Notification;
import android.app.PendingIntent;
import android.text.TextUtils;
import androidx.core.graphics.drawable.IconCompat;
import defpackage.cs;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class k {
    public static NotificationCompat.BubbleMetadata a(Notification.BubbleMetadata bubbleMetadata) {
        l lVar;
        if (bubbleMetadata == null) {
            return null;
        }
        if (bubbleMetadata.getShortcutId() != null) {
            String shortcutId = bubbleMetadata.getShortcutId();
            lVar = new l();
            if (TextUtils.isEmpty(shortcutId)) {
                cs.h("Bubble requires a non-null shortcut id");
                return null;
            }
            lVar.g = shortcutId;
        } else {
            PendingIntent intent = bubbleMetadata.getIntent();
            IconCompat iconCompatCreateFromIcon = IconCompat.createFromIcon(bubbleMetadata.getIcon());
            lVar = new l();
            if (intent == null) {
                cs.h("Bubble requires non-null pending intent");
                return null;
            }
            if (iconCompatCreateFromIcon == null) {
                cs.h("Bubbles require non-null icon");
                return null;
            }
            lVar.a = intent;
            lVar.b = iconCompatCreateFromIcon;
        }
        lVar.a(1, bubbleMetadata.getAutoExpandBubble());
        lVar.f = bubbleMetadata.getDeleteIntent();
        lVar.a(2, bubbleMetadata.isNotificationSuppressed());
        if (bubbleMetadata.getDesiredHeight() != 0) {
            lVar.c = Math.max(bubbleMetadata.getDesiredHeight(), 0);
            lVar.d = 0;
        }
        if (bubbleMetadata.getDesiredHeightResId() != 0) {
            lVar.d = bubbleMetadata.getDesiredHeightResId();
            lVar.c = 0;
        }
        IconCompat iconCompat = lVar.b;
        PendingIntent pendingIntent = lVar.a;
        String str = lVar.g;
        if (str == null && pendingIntent == null) {
            cs.h("Must supply pending intent or shortcut to bubble");
            return null;
        }
        if (str == null && iconCompat == null) {
            cs.h("Must supply an icon or shortcut for the bubble");
            return null;
        }
        PendingIntent pendingIntent2 = lVar.f;
        int i = lVar.c;
        int i2 = lVar.d;
        int i3 = lVar.e;
        NotificationCompat.BubbleMetadata bubbleMetadata2 = new NotificationCompat.BubbleMetadata();
        bubbleMetadata2.a = pendingIntent;
        bubbleMetadata2.c = iconCompat;
        bubbleMetadata2.d = i;
        bubbleMetadata2.e = i2;
        bubbleMetadata2.b = pendingIntent2;
        bubbleMetadata2.f = i3;
        bubbleMetadata2.g = str;
        bubbleMetadata2.setFlags(i3);
        return bubbleMetadata2;
    }

    public static Notification.BubbleMetadata b(NotificationCompat.BubbleMetadata bubbleMetadata) {
        if (bubbleMetadata == null) {
            return null;
        }
        Notification.BubbleMetadata.Builder builder = bubbleMetadata.getShortcutId() != null ? new Notification.BubbleMetadata.Builder(bubbleMetadata.getShortcutId()) : new Notification.BubbleMetadata.Builder(bubbleMetadata.getIntent(), bubbleMetadata.getIcon().toIcon());
        builder.setDeleteIntent(bubbleMetadata.getDeleteIntent()).setAutoExpandBubble(bubbleMetadata.getAutoExpandBubble()).setSuppressNotification(bubbleMetadata.isNotificationSuppressed());
        if (bubbleMetadata.getDesiredHeight() != 0) {
            builder.setDesiredHeight(bubbleMetadata.getDesiredHeight());
        }
        if (bubbleMetadata.getDesiredHeightResId() != 0) {
            builder.setDesiredHeightResId(bubbleMetadata.getDesiredHeightResId());
        }
        return builder.build();
    }
}
