package defpackage;

import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class pj1 {
    public static final uj1 a;
    public static final KClass[] b;

    static {
        uj1 uj1Var = null;
        try {
            uj1Var = (uj1) Class.forName("kotlin.reflect.jvm.internal.ReflectionFactoryImpl").newInstance();
        } catch (ClassCastException | ClassNotFoundException | IllegalAccessException | InstantiationException unused) {
        }
        if (uj1Var == null) {
            uj1Var = new uj1();
        }
        a = uj1Var;
        b = new KClass[0];
    }

    public static ln a(Class cls) {
        a.getClass();
        return new ln(cls);
    }
}
