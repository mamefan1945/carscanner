package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class kc3 implements sc3 {
    public final w53 a;
    public final wx2 b;

    public kc3(wx2 wx2Var, w53 w53Var) {
        wx2 wx2Var2 = v93.a;
        this.b = wx2Var;
        this.a = w53Var;
    }

    @Override // defpackage.sc3
    public final ra3 a() {
        w53 w53Var = this.a;
        if (w53Var instanceof ra3) {
            return ((ra3) w53Var).l();
        }
        ma3 ma3Var = (ma3) ((ra3) w53Var).h(5);
        boolean zF = ma3Var.zza.f();
        ra3 ra3Var = ma3Var.zza;
        if (!zF) {
            return ra3Var;
        }
        ra3Var.n();
        return ma3Var.zza;
    }

    @Override // defpackage.sc3
    public final void b(Object obj) {
        this.b.getClass();
        jd3 jd3Var = ((ra3) obj).zzc;
        if (jd3Var.e) {
            jd3Var.e = false;
        }
        wx2 wx2Var = v93.a;
        obj.getClass();
        throw new ClassCastException();
    }

    @Override // defpackage.sc3
    public final int c(ra3 ra3Var) {
        return ra3Var.zzc.hashCode();
    }

    @Override // defpackage.sc3
    public final void d(Object obj, qw2 qw2Var) {
        obj.getClass();
        throw new ClassCastException();
    }

    @Override // defpackage.sc3
    public final boolean e(Object obj) {
        obj.getClass();
        throw new ClassCastException();
    }

    @Override // defpackage.sc3
    public final int f(w53 w53Var) {
        jd3 jd3Var = ((ra3) w53Var).zzc;
        int i = jd3Var.d;
        if (i != -1) {
            return i;
        }
        int iA = 0;
        for (int i2 = 0; i2 < jd3Var.a; i2++) {
            int i3 = jd3Var.b[i2] >>> 3;
            f83 f83Var = (f83) jd3Var.c[i2];
            int iC = y83.c(8);
            int iC2 = y83.c(i3) + y83.c(16);
            int iC3 = y83.c(24);
            int iG = f83Var.g();
            iA += iC + iC + iC2 + kr2.a(iG, iG, iC3);
        }
        jd3Var.d = iA;
        return iA;
    }

    @Override // defpackage.sc3
    public final boolean g(ra3 ra3Var, ra3 ra3Var2) {
        return ra3Var.zzc.equals(ra3Var2.zzc);
    }

    @Override // defpackage.sc3
    public final void h(Object obj, byte[] bArr, int i, int i2, j63 j63Var) {
        ra3 ra3Var = (ra3) obj;
        if (ra3Var.zzc == jd3.f) {
            ra3Var.zzc = jd3.b();
        }
        obj.getClass();
        throw new ClassCastException();
    }

    @Override // defpackage.sc3
    public final void i(Object obj, Object obj2) {
        vc3.p(obj, obj2);
    }
}
