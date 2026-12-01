package defpackage;

import android.net.NetworkRequest;
import androidx.work.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o61 {
    public static final n61 Companion = new n61();
    public static final String b;
    public final Object a;

    static {
        String strTagWithPrefix = Logger.tagWithPrefix("NetworkRequestCompat");
        strTagWithPrefix.getClass();
        b = strTagWithPrefix;
    }

    public o61(NetworkRequest networkRequest) {
        this.a = networkRequest;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        return (obj instanceof o61) && im0.c(this.a, ((o61) obj).a);
    }

    public final int hashCode() {
        Object obj = this.a;
        if (obj == null) {
            return 0;
        }
        return obj.hashCode();
    }

    public final String toString() {
        return "NetworkRequestCompat(wrapped=" + this.a + ')';
    }
}
