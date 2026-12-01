package defpackage;

import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class vj3 extends cj3 {
    private static final Map zzb = new ConcurrentHashMap();
    protected gl3 zzc;
    private int zzd;

    public vj3() {
        this.zza = 0;
        this.zzd = -1;
        this.zzc = gl3.e;
    }

    public static vj3 h(Class cls) {
        Map map = zzb;
        vj3 vj3Var = (vj3) map.get(cls);
        if (vj3Var == null) {
            try {
                Class.forName(cls.getName(), true, cls.getClassLoader());
                vj3Var = (vj3) map.get(cls);
            } catch (ClassNotFoundException e) {
                v20.j("Class initialization cannot fail.", e);
                return null;
            }
        }
        if (vj3Var != null) {
            return vj3Var;
        }
        try {
            vj3 vj3Var2 = (vj3) ((vj3) il3.a.allocateInstance(cls)).f(6);
            if (vj3Var2 == null) {
                throw new IllegalStateException();
            }
            map.put(cls, vj3Var2);
            return vj3Var2;
        } catch (InstantiationException e2) {
            throw new IllegalStateException(e2);
        }
    }

    public static Object i(Method method, vj3 vj3Var, Object... objArr) {
        try {
            return method.invoke(vj3Var, objArr);
        } catch (IllegalAccessException e) {
            oc1.g("Couldn't use Java reflection to implement protocol message reflection.", e);
            return null;
        } catch (InvocationTargetException e2) {
            Throwable cause = e2.getCause();
            if (cause instanceof RuntimeException) {
                throw ((RuntimeException) cause);
            }
            if (cause instanceof Error) {
                throw ((Error) cause);
            }
            oc1.g("Unexpected exception thrown by generated accessor method.", cause);
            return null;
        }
    }

    public static void l(Class cls, vj3 vj3Var) {
        vj3Var.k();
        zzb.put(cls, vj3Var);
    }

    @Override // defpackage.cj3
    public final void a(ij3 ij3Var) {
        bl3 bl3VarA = sk3.c.a(getClass());
        qw2 qw2Var = ij3Var.a;
        if (qw2Var == null) {
            qw2Var = new qw2(ij3Var);
        }
        bl3VarA.h(this, qw2Var);
    }

    @Override // defpackage.cj3
    public final int b(bl3 bl3Var) {
        if (e()) {
            int iF = bl3Var.f(this);
            if (iF >= 0) {
                return iF;
            }
            my1.k(b2.j(iF, "serialized size must be non-negative, was "));
            return 0;
        }
        int i = this.zzd & Integer.MAX_VALUE;
        if (i != Integer.MAX_VALUE) {
            return i;
        }
        int iF2 = bl3Var.f(this);
        if (iF2 >= 0) {
            this.zzd = (this.zzd & Integer.MIN_VALUE) | iF2;
            return iF2;
        }
        my1.k(b2.j(iF2, "serialized size must be non-negative, was "));
        return 0;
    }

    @Override // defpackage.cj3
    public final int c() {
        if (e()) {
            int iF = sk3.c.a(getClass()).f(this);
            if (iF >= 0) {
                return iF;
            }
            my1.k(b2.j(iF, "serialized size must be non-negative, was "));
            return 0;
        }
        int i = this.zzd & Integer.MAX_VALUE;
        if (i != Integer.MAX_VALUE) {
            return i;
        }
        int iF2 = sk3.c.a(getClass()).f(this);
        if (iF2 >= 0) {
            this.zzd = (this.zzd & Integer.MIN_VALUE) | iF2;
            return iF2;
        }
        my1.k(b2.j(iF2, "serialized size must be non-negative, was "));
        return 0;
    }

    public final void d() {
        this.zzd = (this.zzd & Integer.MIN_VALUE) | Integer.MAX_VALUE;
    }

    public final boolean e() {
        return (this.zzd & Integer.MIN_VALUE) != 0;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || getClass() != obj.getClass()) {
            return false;
        }
        return sk3.c.a(getClass()).d(this, (vj3) obj);
    }

    public abstract Object f(int i);

    public final uj3 g() {
        return (uj3) f(5);
    }

    public final int hashCode() {
        if (e()) {
            return sk3.c.a(getClass()).g(this);
        }
        int i = this.zza;
        if (i != 0) {
            return i;
        }
        int iG = sk3.c.a(getClass()).g(this);
        this.zza = iG;
        return iG;
    }

    public final void j() {
        sk3.c.a(getClass()).a(this);
        k();
    }

    public final void k() {
        this.zzd &= Integer.MAX_VALUE;
    }

    public final String toString() {
        String string = super.toString();
        char[] cArr = ok3.a;
        StringBuilder sb = new StringBuilder();
        sb.append("# ");
        sb.append(string);
        ok3.c(this, sb, 0);
        return sb.toString();
    }
}
