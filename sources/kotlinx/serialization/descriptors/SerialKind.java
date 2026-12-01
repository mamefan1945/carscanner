package kotlinx.serialization.descriptors;

import defpackage.pj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class SerialKind {
    public /* synthetic */ SerialKind(int i) {
        this();
    }

    public final int hashCode() {
        return toString().hashCode();
    }

    public final String toString() {
        String simpleName = pj1.a(getClass()).getSimpleName();
        simpleName.getClass();
        return simpleName;
    }

    private SerialKind() {
    }
}
