package defpackage;

import android.content.Context;
import android.graphics.PorterDuff;
import android.graphics.PorterDuffColorFilter;
import android.graphics.drawable.Drawable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z8 {
    public static final PorterDuff.Mode b = PorterDuff.Mode.SRC_IN;
    public static z8 c;
    public hl1 a;

    public static synchronized z8 a() {
        try {
            if (c == null) {
                d();
            }
        } catch (Throwable th) {
            throw th;
        }
        return c;
    }

    public static synchronized PorterDuffColorFilter c(int i, PorterDuff.Mode mode) {
        return hl1.h(i, mode);
    }

    public static synchronized void d() {
        if (c == null) {
            z8 z8Var = new z8();
            c = z8Var;
            z8Var.a = hl1.d();
            c.a.m(new xq2());
        }
    }

    public final synchronized Drawable b(Context context, int i) {
        return this.a.f(context, i);
    }
}
