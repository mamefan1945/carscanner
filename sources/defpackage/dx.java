package defpackage;

import android.app.Person;
import android.media.session.MediaSessionManager;
import android.os.Parcelable;
import android.text.PrecomputedText;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class dx {
    public static /* bridge */ /* synthetic */ Person d(Parcelable parcelable) {
        return (Person) parcelable;
    }

    public static /* bridge */ /* synthetic */ Person e(Object obj) {
        return (Person) obj;
    }

    public static /* bridge */ /* synthetic */ PrecomputedText j(Object obj) {
        return (PrecomputedText) obj;
    }

    public static /* synthetic */ void m(int i, int i2, String str) {
        new MediaSessionManager.RemoteUserInfo(str, i, i2);
    }

    public static /* bridge */ /* synthetic */ boolean u(Object obj) {
        return obj instanceof PrecomputedText;
    }
}
