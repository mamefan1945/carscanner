package defpackage;

import android.util.Property;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fn extends Property {
    public static final Property<in, hn> CIRCULAR_REVEAL = new fn(hn.class, "circularReveal");

    @Override // android.util.Property
    public final Object get(Object obj) {
        return ((in) obj).getRevealInfo();
    }

    @Override // android.util.Property
    public final void set(Object obj, Object obj2) {
        ((in) obj).setRevealInfo((hn) obj2);
    }
}
