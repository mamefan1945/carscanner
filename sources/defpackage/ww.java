package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class ww {
    public static final ux a;

    /* JADX WARN: Multi-variable type inference failed */
    static {
        String property;
        ux uxVar;
        int i = o02.a;
        try {
            property = System.getProperty("kotlinx.coroutines.main.delay");
        } catch (SecurityException unused) {
            property = null;
        }
        if (property != null ? Boolean.parseBoolean(property) : false) {
            uz uzVar = uz.INSTANCE;
            zu0 zu0Var = av0.dispatcher;
            zu0Var.getImmediate();
            uxVar = !(zu0Var instanceof ux) ? vw.INSTANCE : (ux) zu0Var;
        } else {
            uxVar = vw.INSTANCE;
        }
        a = uxVar;
    }
}
