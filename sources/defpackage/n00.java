package defpackage;

import android.graphics.drawable.Drawable;
import android.util.Property;
import java.util.WeakHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n00 extends Property {
    public static final Property<Drawable, Integer> DRAWABLE_ALPHA_COMPAT;

    static {
        n00 n00Var = new n00(Integer.class, "drawableAlphaCompat");
        new WeakHashMap();
        DRAWABLE_ALPHA_COMPAT = n00Var;
    }

    @Override // android.util.Property
    public final Object get(Object obj) {
        return Integer.valueOf(((Drawable) obj).getAlpha());
    }

    @Override // android.util.Property
    public final void set(Object obj, Object obj2) {
        ((Drawable) obj).setAlpha(((Integer) obj2).intValue());
    }
}
