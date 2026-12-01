package androidx.core.app;

import android.app.Notification;
import android.app.PendingIntent;
import androidx.core.graphics.drawable.IconCompat;
import defpackage.cs;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class j {
    public static NotificationCompat.BubbleMetadata a(Notification.BubbleMetadata bubbleMetadata) {
        int desiredHeightResId;
        if (bubbleMetadata == null || bubbleMetadata.getIntent() == null) {
            return null;
        }
        PendingIntent intent = bubbleMetadata.getIntent();
        IconCompat iconCompatCreateFromIcon = IconCompat.createFromIcon(bubbleMetadata.getIcon());
        if (intent == null) {
            cs.h("Bubble requires non-null pending intent");
            return null;
        }
        if (iconCompatCreateFromIcon == null) {
            cs.h("Bubbles require non-null icon");
            return null;
        }
        int i = 0;
        int i2 = bubbleMetadata.getAutoExpandBubble() ? 0 | 1 : (~1) & 0;
        PendingIntent deleteIntent = bubbleMetadata.getDeleteIntent();
        int i3 = bubbleMetadata.isNotificationSuppressed() ? i2 | 2 : i2 & (~2);
        int iMax = bubbleMetadata.getDesiredHeight() != 0 ? Math.max(bubbleMetadata.getDesiredHeight(), 0) : 0;
        if (bubbleMetadata.getDesiredHeightResId() != 0) {
            desiredHeightResId = bubbleMetadata.getDesiredHeightResId();
        } else {
            desiredHeightResId = 0;
            i = iMax;
        }
        NotificationCompat.BubbleMetadata bubbleMetadata2 = new NotificationCompat.BubbleMetadata();
        bubbleMetadata2.a = intent;
        bubbleMetadata2.c = iconCompatCreateFromIcon;
        bubbleMetadata2.d = i;
        bubbleMetadata2.e = desiredHeightResId;
        bubbleMetadata2.b = deleteIntent;
        bubbleMetadata2.f = i3;
        bubbleMetadata2.g = null;
        bubbleMetadata2.setFlags(i3);
        return bubbleMetadata2;
    }

    public static Notification.BubbleMetadata b(NotificationCompat.BubbleMetadata bubbleMetadata) {
        if (bubbleMetadata == null || bubbleMetadata.getIntent() == null) {
            return null;
        }
        Notification.BubbleMetadata.Builder suppressNotification = new Notification.BubbleMetadata.Builder().setIcon(bubbleMetadata.getIcon().toIcon()).setIntent(bubbleMetadata.getIntent()).setDeleteIntent(bubbleMetadata.getDeleteIntent()).setAutoExpandBubble(bubbleMetadata.getAutoExpandBubble()).setSuppressNotification(bubbleMetadata.isNotificationSuppressed());
        if (bubbleMetadata.getDesiredHeight() != 0) {
            suppressNotification.setDesiredHeight(bubbleMetadata.getDesiredHeight());
        }
        if (bubbleMetadata.getDesiredHeightResId() != 0) {
            suppressNotification.setDesiredHeightResId(bubbleMetadata.getDesiredHeightResId());
        }
        return suppressNotification.build();
    }
}
