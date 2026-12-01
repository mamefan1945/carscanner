package defpackage;

import android.app.Notification;
import android.window.BackEvent;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class vd {
    public static /* synthetic */ Notification.ProgressStyle c() {
        return new Notification.ProgressStyle();
    }

    public static /* synthetic */ BackEvent d(float f, float f2, float f3, int i, long j) {
        return new BackEvent(f, f2, f3, i, j);
    }

    public static /* bridge */ /* synthetic */ Class e() {
        return Notification.ProgressStyle.class;
    }
}
