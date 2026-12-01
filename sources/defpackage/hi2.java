package defpackage;

import android.content.Context;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hi2 {
    public static final hi2 b;
    public x91 a;

    static {
        hi2 hi2Var = new hi2();
        hi2Var.a = null;
        b = hi2Var;
    }

    public static x91 a(Context context) {
        x91 x91Var;
        hi2 hi2Var = b;
        synchronized (hi2Var) {
            try {
                x91Var = hi2Var.a;
                if (x91Var == null) {
                    if (context.getApplicationContext() != null) {
                        context = context.getApplicationContext();
                    }
                    x91Var = new x91(context);
                    hi2Var.a = x91Var;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return x91Var;
    }
}
