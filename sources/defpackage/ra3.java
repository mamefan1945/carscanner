package defpackage;

import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ra3 extends w53 {
    private static final Map zzb = new ConcurrentHashMap();
    protected jd3 zzc;
    private int zzd;

    public ra3() {
        this.zza = 0;
        this.zzd = -1;
        this.zzc = jd3.f;
    }

    public static final boolean g(ra3 ra3Var, boolean z) {
        byte bByteValue = ((Byte) ra3Var.h(1)).byteValue();
        if (bByteValue == 1) {
            return true;
        }
        if (bByteValue == 0) {
            return false;
        }
        boolean zE = nc3.c.a(ra3Var.getClass()).e(ra3Var);
        if (z) {
            ra3Var.h(2);
        }
        return zE;
    }

    public static ra3 k(Class cls) {
        Map map = zzb;
        ra3 ra3Var = (ra3) map.get(cls);
        if (ra3Var == null) {
            try {
                Class.forName(cls.getName(), true, cls.getClassLoader());
                ra3Var = (ra3) map.get(cls);
            } catch (ClassNotFoundException e) {
                v20.j("Class initialization cannot fail.", e);
                return null;
            }
        }
        if (ra3Var != null) {
            return ra3Var;
        }
        try {
            ra3 ra3Var2 = (ra3) ((ra3) pd3.a.allocateInstance(cls)).h(6);
            if (ra3Var2 == null) {
                throw new IllegalStateException();
            }
            map.put(cls, ra3Var2);
            return ra3Var2;
        } catch (InstantiationException e2) {
            throw new IllegalStateException(e2);
        }
    }

    public static Object m(Method method, ra3 ra3Var, Object... objArr) {
        try {
            return method.invoke(ra3Var, objArr);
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

    public static void p(Class cls, ra3 ra3Var) {
        ra3Var.o();
        zzb.put(cls, ra3Var);
    }

    @Override // defpackage.w53
    public final void a(s83 s83Var) {
        sc3 sc3VarA = nc3.c.a(getClass());
        qw2 qw2Var = s83Var.a;
        if (qw2Var == null) {
            qw2Var = new qw2(s83Var);
        }
        sc3VarA.d(this, qw2Var);
    }

    @Override // defpackage.w53
    public final int c(sc3 sc3Var) {
        if (f()) {
            int iF = sc3Var.f(this);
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
        int iF2 = sc3Var.f(this);
        if (iF2 >= 0) {
            this.zzd = (this.zzd & Integer.MIN_VALUE) | iF2;
            return iF2;
        }
        my1.k(b2.j(iF2, "serialized size must be non-negative, was "));
        return 0;
    }

    @Override // defpackage.w53
    public final int d() {
        if (f()) {
            int iF = nc3.c.a(getClass()).f(this);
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
        int iF2 = nc3.c.a(getClass()).f(this);
        if (iF2 >= 0) {
            this.zzd = (this.zzd & Integer.MIN_VALUE) | iF2;
            return iF2;
        }
        my1.k(b2.j(iF2, "serialized size must be non-negative, was "));
        return 0;
    }

    public final void e() {
        this.zzd = (this.zzd & Integer.MIN_VALUE) | Integer.MAX_VALUE;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || getClass() != obj.getClass()) {
            return false;
        }
        return nc3.c.a(getClass()).g(this, (ra3) obj);
    }

    public final boolean f() {
        return (this.zzd & Integer.MIN_VALUE) != 0;
    }

    public abstract Object h(int i);

    public final int hashCode() {
        if (f()) {
            return nc3.c.a(getClass()).c(this);
        }
        int i = this.zza;
        if (i != 0) {
            return i;
        }
        int iC = nc3.c.a(getClass()).c(this);
        this.zza = iC;
        return iC;
    }

    public final ma3 i() {
        return (ma3) h(5);
    }

    public final ma3 j() {
        ma3 ma3Var = (ma3) h(5);
        if (!ma3Var.a.equals(this)) {
            if (!ma3Var.zza.f()) {
                ra3 ra3VarL = ma3Var.a.l();
                nc3.c.a(ra3VarL.getClass()).i(ra3VarL, ma3Var.zza);
                ma3Var.zza = ra3VarL;
            }
            ra3 ra3Var = ma3Var.zza;
            nc3.c.a(ra3Var.getClass()).i(ra3Var, this);
        }
        return ma3Var;
    }

    public final ra3 l() {
        return (ra3) h(4);
    }

    public final void n() {
        nc3.c.a(getClass()).b(this);
        o();
    }

    public final void o() {
        this.zzd &= Integer.MAX_VALUE;
    }

    public final String toString() {
        String string = super.toString();
        char[] cArr = ic3.a;
        StringBuilder sb = new StringBuilder();
        sb.append("# ");
        sb.append(string);
        ic3.c(this, sb, 0);
        return sb.toString();
    }
}
