package defpackage;

import android.app.Notification;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface k02 {
    void cancelNotification(int i);

    void notify(int i, Notification notification);

    void startForeground(int i, int i2, Notification notification);

    void stop(int i);
}
