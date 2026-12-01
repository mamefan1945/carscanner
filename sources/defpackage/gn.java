package defpackage;

import android.util.Property;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gn extends Property {
    public static final Property<in, Integer> CIRCULAR_REVEAL_SCRIM_COLOR = new gn(Integer.class, "circularRevealScrimColor");

    @Override // android.util.Property
    public final Object get(Object obj) {
        return Integer.valueOf(((in) obj).getCircularRevealScrimColor());
    }

    @Override // android.util.Property
    public final void set(Object obj, Object obj2) {
        ((in) obj).setCircularRevealScrimColor(((Integer) obj2).intValue());
    }
}
