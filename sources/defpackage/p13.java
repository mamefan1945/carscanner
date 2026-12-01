package defpackage;

import java.util.logging.Level;
import java.util.logging.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class p13 implements t33 {
    public static final Object d = new Object();
    public static final n33 e = new n33(r43.class);
    public static final boolean f;
    public static final pw2 g;
    public volatile Object a;
    public volatile e13 b;
    public volatile m13 c;

    static {
        boolean z;
        pw2 k13Var;
        Throwable th;
        Throwable th2;
        try {
            z = Boolean.parseBoolean(System.getProperty("guava.concurrent.generate_cancellation_cause", "false"));
        } catch (SecurityException unused) {
            z = false;
        }
        f = z;
        String property = System.getProperty("java.runtime.name", "");
        Throwable th3 = null;
        if (property == null || property.contains("Android")) {
            try {
                k13Var = new l13();
            } catch (Error | Exception e2) {
                try {
                    k13Var = new j13();
                } catch (Error | Exception e3) {
                    th3 = e3;
                    k13Var = new k13();
                }
                th = th3;
                th2 = e2;
            }
        } else {
            try {
                k13Var = new j13();
            } catch (NoClassDefFoundError unused2) {
                k13Var = new k13();
            }
        }
        th = null;
        th2 = null;
        g = k13Var;
        if (th != null) {
            n33 n33Var = e;
            Logger loggerA = n33Var.a();
            Level level = Level.SEVERE;
            loggerA.logp(level, "com.google.common.util.concurrent.AbstractFutureState", "<clinit>", "UnsafeAtomicHelper is broken!", th2);
            n33Var.a().logp(level, "com.google.common.util.concurrent.AbstractFutureState", "<clinit>", "AtomicReferenceFieldUpdaterAtomicHelper is broken!", th);
        }
    }

    public final void b(m13 m13Var) {
        m13Var.a = null;
        while (true) {
            m13 m13Var2 = this.c;
            if (m13Var2 != m13.c) {
                m13 m13Var3 = null;
                while (m13Var2 != null) {
                    m13 m13Var4 = m13Var2.b;
                    if (m13Var2.a != null) {
                        m13Var3 = m13Var2;
                    } else if (m13Var3 != null) {
                        m13Var3.b = m13Var4;
                        if (m13Var3.a == null) {
                        }
                    } else if (!g.A(this, m13Var2, m13Var4)) {
                    }
                    m13Var2 = m13Var4;
                }
                return;
            }
            return;
        }
    }

    public abstract Throwable c();
}
