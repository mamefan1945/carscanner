package androidx.lifecycle.viewmodel;

import defpackage.im0;
import java.util.LinkedHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class CreationExtras {
    public static final a Companion = new a();
    public final LinkedHashMap a = new LinkedHashMap();

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Key<T> {
    }

    public final boolean equals(Object obj) {
        if (obj instanceof CreationExtras) {
            return im0.c(this.a, ((CreationExtras) obj).a);
        }
        return false;
    }

    public abstract <T> T get(Key<T> key);

    public final int hashCode() {
        return this.a.hashCode();
    }

    public final String toString() {
        return "CreationExtras(extras=" + this.a + ")";
    }
}
