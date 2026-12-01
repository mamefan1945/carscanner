package defpackage;

import java.lang.reflect.AccessibleObject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class sj1 {
    public static final sj1 INSTANCE;

    static {
        sj1 qj1Var;
        if (cn0.a >= 9) {
            try {
                qj1Var = new qj1(AccessibleObject.class.getDeclaredMethod("canAccess", Object.class));
            } catch (NoSuchMethodException unused) {
                qj1Var = null;
            }
        } else {
            qj1Var = null;
        }
        if (qj1Var == null) {
            qj1Var = new rj1();
        }
        INSTANCE = qj1Var;
    }

    public boolean a(Object obj, AccessibleObject accessibleObject) {
        return true;
    }
}
