package androidx.car.app;

import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HostInfo {
    public final String a;
    public final int b;

    public HostInfo(String str, int i) {
        Objects.requireNonNull(str);
        this.a = str;
        this.b = i;
    }

    public String getPackageName() {
        return this.a;
    }

    public int getUid() {
        return this.b;
    }

    public final String toString() {
        return this.a + ", uid: " + this.b;
    }
}
